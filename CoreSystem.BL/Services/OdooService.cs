using CoreSystem.BL.Interfaces;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.DTOs.Odoo;
using CoreSystem.Shared.enums;
using CoreSystem.Shared.Extensions;
using CoreSystem.Shared.MarketplacesDtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using JsonIgnoreAttribute = System.Text.Json.Serialization.JsonIgnoreAttribute;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace CoreSystem.BL.Services
{
    /**
     * <summary>
     * Response model for Odoo login endpoint.
     * Contains session information for authenticated requests.
     * </summary>
     */
    //public class OdooLoginResponse
    //{
    //    /// <summary>
    //    /// The session ID for authenticated requests.
    //    /// </summary>
    //    [JsonPropertyName("session_id")]
    //    public string SessionId { get; set; }

    //    /// <summary>
    //    /// The user ID of the authenticated user.
    //    /// </summary>
    //    [JsonPropertyName("uid")]
    //    public string Uid { get; set; } = string.Empty;
    //}

    public class OdooLoginResult
    {
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; }
    }

    public class OdooLoginResponse
    {
        [JsonPropertyName("result")]
        public OdooLoginResult Result { get; set; }
    }


    /// <summary>
    /// Service for interacting with Odoo ERP API.
    /// Handles authentication and data retrieval for products, customers, and orders.
    /// </summary>
    public class OdooService : IOdooService, IDisposable
    {
        private readonly OdooJsonRpcConnector _connector;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OdooService> _logger;

        private readonly SemaphoreSlim _sessionLock = new(1, 1);
        private string? _sessionCookie;
        private DateTime _sessionExpiry = DateTime.MinValue;
        private bool _disposed = false;
        private readonly MarketplaceTypeService _marketplaceTypeService;
        private readonly ProductService _productService;
        private readonly CustomerService _CustomerServices;
        private readonly CategoryService _categories;
        private readonly SupplierServices _supplierServices;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        private readonly AppDbContext _Context;
        private int _requestId = 1;
        private string? _sessionId;
        private const string JsonRpcVersion = "2.0";
        private int _rpcId = 0;   // JSON‑RPC incremental id
        private readonly string _rpcUrl;

        public string _odooDb;
        public string _odooUsername;
        public string _odooPassword;
        public string _url;
        public int Uid { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OdooService"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client for making requests to Odoo API.</param>
        /// <param name="configuration">Application configuration containing Odoo credentials.</param>
        /// <param name="logger">The logger for logging operations and errors.</param>
        public OdooService(HttpClient httpClient, IConfiguration configuration, ILogger<OdooService> logger, CustomerService CustomerServices, MarketplaceTypeService marketplaceTypeService, OdooJsonRpcConnector connector, CategoryService categories, AppDbContext Context, ProductService productService, SupplierServices supplierServices)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _marketplaceTypeService = marketplaceTypeService;
            _connector = connector;
            _connector.EnsureConfiguredAsync().GetAwaiter().GetResult();
            //_Odoourl = connector.Url.TrimEnd('/');
            if (connector.Url != null)
                _rpcUrl = connector.Url.TrimEnd('/') + "/jsonrpc";
            //_httpClient.BaseAddress = new Uri(_url); // ← FIX THIS

            _categories = categories;
            _Context = Context;
            _productService = productService;
            _supplierServices = supplierServices;
            _CustomerServices = CustomerServices;
            //_httpClient.BaseAddress = new Uri(_configuration["Odoo:BaseUrl"] ?? throw new InvalidOperationException("Odoo:BaseUrl configuration is required"));
        }

        public async Task EnsureConfiguredAsync()
        {
            var marketplace = await _marketplaceTypeService.GetByName(nameof(MarketplaceType.Odoo));

            if (marketplace == null)
                throw new InvalidOperationException("❌ Odoo marketplace type not found.");

            var settingsObj = await _marketplaceTypeService.GetAccountsByMarketplaceTypeIdAsync(marketplace.kMarketplaceType);
            var odooAccounts = settingsObj as List<OdooAccounts>;

            if (odooAccounts == null || odooAccounts.Count == 0)
                return;

            var settings = odooAccounts.First();

            if (string.IsNullOrWhiteSpace(settings.URL))
                return;

            _url = settings.URL.TrimEnd('/');

            _httpClient.BaseAddress = new Uri(_url); // ✅ Now it's safe

            _odooDb = settings.DataBaseName;
            _odooUsername = settings.UserName;
            _odooPassword = settings.Password;
        }


        /// <summary>
        /// Disposes the resources used by the OdooService.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes the resources used by the OdooService.
        /// </summary>
        /// <param name="disposing">True if called from Dispose(), false if called from the finalizer.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Dispose managed resources
                    _sessionLock?.Dispose();
                }

                // Free unmanaged resources and set large fields to null
                _disposed = true;
            }
        }

        /// <summary>
        /// Finalizer for the OdooService class.
        /// </summary>
        ~OdooService()
        {
            Dispose(false);
        }

        /// <summary>
        /// Retrieves or creates a session cookie for authenticated requests to Odoo API.
        /// Uses session caching with expiration to minimize login requests.
        /// </summary>
        /// <returns>The session cookie string.</returns>
        /// <exception cref="InvalidOperationException">Thrown when authentication fails or the response is invalid.</exception>
        //private async Task<string> GetSessionCookie()
        //{
        //    // Return cached session if still valid
        //    if (_sessionCookie != null && DateTime.UtcNow < _sessionExpiry)
        //    {
        //        return _sessionCookie;
        //    }

        //    await _sessionLock.WaitAsync();
        //    try
        //    {
        //        // Double-check after acquiring the lock
        //        if (_sessionCookie != null && DateTime.UtcNow < _sessionExpiry)
        //        {
        //            return _sessionCookie;
        //        }

        //        try
        //        {
        //            var loginData = new
        //            {
        //                jsonrpc = OdooConstants.Api.JsonRpcVersion,
        //                method = OdooConstants.Api.MethodCall,
        //                parameters = new
        //                {
        //                    db = _odooDb,
        //                    login = _odooUsername,
        //                    password = _odooPassword
        //                }
        //            };

        //            using var response = await _httpClient.PostAsJsonAsync(
        //                "/web/session/authenticate",
        //                loginData,
        //                cancellationToken: default);

        //            response.EnsureSuccessStatusCode();

        //            var result = await response.Content.ReadFromJsonAsync<OdooLoginResponse>()
        //                ?? throw new InvalidOperationException("Failed to parse login response");

        //            _sessionCookie = result.Result?.SessionId
        //                ?? throw new InvalidOperationException("Failed to get session ID from login response");


        //            // Set expiry to 1 hour from now (standard Odoo session timeout)
        //            _sessionExpiry = DateTime.UtcNow.AddHours(1);

        //            _logger.LogInformation("Successfully authenticated with Odoo, session expires at {Expiry}", _sessionExpiry);
        //            return _sessionCookie;
        //        }
        //        catch (Exception ex) when (ex is not InvalidOperationException)
        //        {
        //            _logger.LogError(ex, "Error getting Odoo session");
        //            throw new InvalidOperationException("Failed to authenticate with Odoo", ex);
        //        }
        //    }
        //    finally
        //    {
        //        _sessionLock.Release();
        //    }
        //}

        private async Task<string> GetSessionCookie()
        {
            if (_sessionCookie != null && DateTime.UtcNow < _sessionExpiry)
                return _sessionCookie;

            await _sessionLock.WaitAsync();
            try
            {
                if (_sessionCookie != null && DateTime.UtcNow < _sessionExpiry)
                    return _sessionCookie;

                var loginData = new
                {
                    jsonrpc = "2.0",
                    method = "call",
                    @params = new
                    {
                        db = _odooDb,
                        login = _odooUsername,
                        password = _odooPassword
                    }
                };

                using var response = await _httpClient.PostAsJsonAsync("/web/session/authenticate", loginData);

                response.EnsureSuccessStatusCode();

                // ✅ Extract session_id from Set-Cookie header
                if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
                {
                    var sessionCookie = cookies
                        .FirstOrDefault(c => c.StartsWith("session_id=", StringComparison.OrdinalIgnoreCase));

                    if (!string.IsNullOrEmpty(sessionCookie))
                    {
                        var sessionId = sessionCookie.Split(';')[0].Split('=')[1];
                        _sessionCookie = sessionId;
                        _sessionExpiry = DateTime.UtcNow.AddHours(1);

                        _logger.LogInformation("✅ Session ID extracted from cookie: {SessionId}, expires at {Expiry}", sessionId, _sessionExpiry);
                        return _sessionCookie;
                    }
                }

                throw new InvalidOperationException("❌ Failed to extract session_id from response cookies.");
            }
            catch (Exception ex) when (ex is not InvalidOperationException)
            {
                _logger.LogError(ex, "❌ Error getting Odoo session");
                throw new InvalidOperationException("Failed to authenticate with Odoo", ex);
            }
            finally
            {
                _sessionLock.Release();
            }
        }



        /// <summary>
        /// Executes a generic HTTP request to the Odoo API with the provided data and returns the deserialized response.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the response into.</typeparam>
        /// <param name="endpoint">The API endpoint to call.</param>
        /// <param name="data">The data to send with the request (optional).</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The deserialized response of type T.</returns>
        /// <exception cref="HttpRequestException">Thrown when the API request fails.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the response cannot be deserialized.</exception>
        private async Task<T> ExecuteOdooRequest<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var sessionCookie = await GetSessionCookie();

                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Add("Cookie", $"session_id={sessionCookie}");

                if (data != null)
                {
                    var jsonContent = JsonSerializer.Serialize(data, _jsonOptions);
                    request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                }

                _logger.LogDebug("Sending request to {Endpoint}", endpoint);
                using var response = await _httpClient.SendAsync(request, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Odoo API request failed with status {StatusCode}: {Error}",
                        response.StatusCode, errorContent);

                    throw new HttpRequestException(
                        $"Odoo API request failed with status code {response.StatusCode}: {errorContent}",
                        null,
                        response.StatusCode);
                }

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogDebug("Received response from {Endpoint}: {Response}", endpoint, responseContent);

                var result = JsonSerializer.Deserialize<T>(responseContent, _jsonOptions);

                if (result == null)
                {
                    _logger.LogError("Failed to deserialize Odoo API response: {Response}", responseContent);
                    throw new InvalidOperationException("Failed to deserialize Odoo API response");
                }

                return result;
            }
            catch (Exception ex) when (ex is not HttpRequestException)
            {
                _logger.LogError(ex, "Error executing Odoo request to {Endpoint}", endpoint);
                throw new HttpRequestException($"Error executing Odoo request: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves products from Odoo that need to be synchronized to Amazon.
        /// </summary>
        /// <param name="lastSyncTime">The last synchronization time.</param>
        /// <returns>A list of Odoo products marked for Amazon synchronization.</returns>
        public async Task<List<OdooProduct>> GetProductsToSync(DateTime? lastSyncTime = null)
        {
            var searchData = new
            {
                model = OdooConstants.Models.Product,
                method = OdooConstants.Api.MethodSearchRead,
                domain = lastSyncTime.HasValue
                    ? new object[] { new object[] { OdooConstants.Fields.WriteDate, OdooConstants.Api.DomainGreaterEqual,
                    lastSyncTime.Value.ToString(OdooConstants.DateTimeFormats.OdooDateTimeFormat) } }
                    : new object[] { new object[] { "active", OdooConstants.Api.DomainEqual, true } },
                fields = new string[]
                {
                OdooConstants.Fields.Id,
                OdooConstants.Fields.Name,
                "description",
                OdooConstants.Fields.ListPrice,
                OdooConstants.Fields.QtyAvailable,
                OdooConstants.Fields.DefaultCode,
                OdooConstants.Fields.Barcode,
                "brand_id",
                "categ_id",
                "image_1920",
                "condition",
                OdooConstants.Fields.WriteDate
                },
                limit = OdooConstants.Defaults.DefaultLimit
            };

            var result = await ExecuteOdooRequest<OdooSearchResult<OdooProduct>>("jsonrpc", searchData);
            return result.Records;
        }

        /// <summary>
        /// Creates a new sales order in Odoo with the provided order details.
        /// </summary>
        /// <param name="order">The order details to create in Odoo.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The created Odoo order with the assigned ID.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the order parameter is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the order is missing required information.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the order creation fails in Odoo.</exception>
        public async Task<OdooOrder> CreateOrderAsync(OdooOrder order, CancellationToken cancellationToken = default)
        {
            try
            {
                if (order == null)
                    throw new ArgumentNullException(nameof(order));

                // First, ensure we have valid partner IDs
                if (order.PartnerId <= 0 && order.PartnerInvoiceId != null)
                {
                    var partner = await FindOrCreatePartnerAsync(order.PartnerInvoiceId, cancellationToken);
                    order.PartnerId = partner.Id ?? 0;
                }
                else if (order.PartnerId <= 0)
                {
                    throw new ArgumentException("Order must have either PartnerId or PartnerInvoiceId set");
                }

                // Handle shipping partner
                int shippingPartnerId = order.PartnerId;
                if (order.PartnerShippingId != null)
                {
                    var shippingPartner = await FindOrCreatePartnerAsync(order.PartnerShippingId, cancellationToken);
                    shippingPartnerId = shippingPartner.Id ?? 0;
                }

                // Create order lines data
                var orderLines = new List<object[]>();
                foreach (var line in order.OrderLine)
                {
                    if (line.ProductId <= 0)
                    {
                        _logger.LogWarning("Skipping order line with invalid ProductId");
                        continue;
                    }

                    var lineData = new Dictionary<string, object>
                {
                    { "product_id", line.ProductId },
                    { "name", line.Name ?? $"Product {line.ProductId}" },
                };

                    // Add optional fields if they have values
                    if (line.TaxIds != null && line.TaxIds.Any())
                    {
                        lineData.Add(OdooConstants.Fields.TaxId, new[] { line.TaxIds });
                    }

                    if (!string.IsNullOrEmpty(line.AmazonOrderItemId))
                    {
                        lineData.Add(OdooConstants.Fields.AmazonOrderItemId, line.AmazonOrderItemId);
                    }

                    orderLines.Add(new object[] { 0, 0, lineData });
                }

                if (!orderLines.Any())
                {
                    throw new InvalidOperationException("Cannot create order with no valid order lines");
                }

                // Prepare order data for Odoo
                var orderData = new Dictionary<string, object>
            {
                { OdooConstants.Fields.PartnerId, order.PartnerId },
                { OdooConstants.Fields.PartnerInvoiceId, order.PartnerInvoiceId?.Id ?? order.PartnerId },
                { OdooConstants.Fields.PartnerShippingId, shippingPartnerId },
                { OdooConstants.Fields.DateOrder, order.DateOrder ??
                    DateTime.UtcNow.ToString(OdooConstants.DateTimeFormats.OdooDateTimeFormat) },
                { OdooConstants.Fields.ValidityDate, order.ValidityDate ??
                    DateTime.UtcNow.AddDays(OdooConstants.Defaults.DefaultValidityDays).ToString(OdooConstants.DateTimeFormats.OdooDateFormat) },
                { OdooConstants.Fields.State, order.State ?? OdooConstants.OrderStatus.Draft },
                { OdooConstants.Fields.OrderLine, orderLines.ToArray() }
            };

                // Add optional fields if they have values
                if (!string.IsNullOrEmpty(order.Note))
                    orderData.Add(OdooConstants.Fields.Note, order.Note);

                if (!string.IsNullOrEmpty(order.Origin))
                    orderData.Add(OdooConstants.Fields.Origin, order.Origin);

                var createData = new
                {
                    model = OdooConstants.Models.SaleOrder,
                    method = OdooConstants.Api.MethodCreate,
                    args = new object[] { orderData },
                    kwargs = new { }
                };

                var result = await ExecuteOdooRequest<OdooCreateResult>("jsonrpc", createData, cancellationToken);

                //if (result?.Result is int orderId && orderId > 0)
                //{
                //    order.Id = orderId;
                //    return order;
                //}

                throw new InvalidOperationException("Failed to create order in Odoo");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order in Odoo");
                throw new InvalidOperationException("Failed to create order in Odoo. See inner exception for details.", ex);
            }
        }

        /// <summary>
        /// Finds an existing partner by email or name, or creates a new one if not found.
        /// </summary>
        /// <param name="partner">The partner details to find or create.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The found or created partner with the assigned ID, or null if creation failed.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the partner parameter is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the partner is missing both email and name.</exception>
        public async Task<OdooPartner?> FindOrCreatePartnerAsync(OdooPartner partner, CancellationToken cancellationToken = default)
        {
            if (partner == null)
                throw new ArgumentNullException(nameof(partner));

            if (string.IsNullOrEmpty(partner.Email) && string.IsNullOrEmpty(partner.Name))
            {
                throw new ArgumentException("Partner must have either an email or name");
            }

            try
            {
                // Try to find existing partner by email or name
                var domain = new List<object[]>();

                if (!string.IsNullOrEmpty(partner.Email))
                {
                    domain.Add(new object[] { OdooConstants.Fields.Email, OdooConstants.Api.DomainEqual, partner.Email });
                }

                if (!string.IsNullOrEmpty(partner.Name))
                {
                    if (domain.Any())
                    {
                        domain.Insert(0, new[] { OdooConstants.Api.DomainOr });
                    }
                    domain.Add(new object[] { OdooConstants.Fields.Name.ToLower(), OdooConstants.Api.DomainEqual, partner.Name.ToLower() });
                }

                _logger.LogDebug("Searching for partner with email '{Email}' or name '{Name}'",
                    partner.Email ?? "[not provided]", partner.Name ?? "[not provided]");

                var searchData = new
                {
                    model = OdooConstants.Models.Partner,
                    method = OdooConstants.Api.MethodSearchRead,
                    args = new object[] { domain.ToArray() },
                    fields = new[]
                    {
                    OdooConstants.Fields.Id,
                    OdooConstants.Fields.Name,
                    OdooConstants.Fields.Email,
                    OdooConstants.Fields.Phone,
                    OdooConstants.Fields.Street,
                    OdooConstants.Fields.Street2,
                    OdooConstants.Fields.City,
                    OdooConstants.Fields.StateId,
                    OdooConstants.Fields.Zip,
                    OdooConstants.Fields.CountryId
                },
                    limit = 1
                };

                var searchResult = await ExecuteOdooRequest<OdooSearchResult<OdooPartner>>("jsonrpc", searchData, cancellationToken);
                var existingPartner = searchResult.Records.FirstOrDefault();

                if (existingPartner != null)
                {
                    _logger.LogInformation("Found existing partner with ID {PartnerId}", existingPartner.Id);
                    return existingPartner;
                }

                // Create new partner if not found
                var partnerData = new Dictionary<string, object>
            {
                { OdooConstants.Fields.Name, partner.Name ?? OdooConstants.Defaults.UnknownPartnerName },
                { OdooConstants.Fields.Email, partner.Email ?? string.Empty },
                { OdooConstants.Fields.Phone, partner.Phone ?? string.Empty },
                { OdooConstants.Fields.Street, partner.Street ?? string.Empty },
                { OdooConstants.Fields.Street2, partner.Street2 ?? string.Empty },
                { OdooConstants.Fields.City, partner.City ?? string.Empty },
                { OdooConstants.Fields.Zip, partner.Zip ?? string.Empty },
                { OdooConstants.Fields.CustomerRank, OdooConstants.Defaults.DefaultPartnerRank }, // Mark as customer by default
                { OdooConstants.Fields.AddressType, partner.Type ?? string.Empty },
                 {OdooConstants.Fields.parentId , partner.ParentId > 0 ? partner.ParentId : null } // Add parent ID if provided
            };

                // Only add these if they have values
                if (partner.StateId > 0)
                    partnerData[OdooConstants.Fields.StateId] = partner.StateId;

                if (partner.CountryId > 0)
                    partnerData[OdooConstants.Fields.CountryId] = partner.CountryId;

                _logger.LogInformation("Creating new partner with name '{Name}'", partner.Name ?? "Unknown");

                var createPayload = new
                {
                    jsonrpc = "2.0",
                    method = "call",
                    @params = new
                    {
                        model = "res.partner",
                        method = "create",
                        args = new object[]
                        {
                    new Dictionary<string, object>
                    {
                        { "name", partner.Name ?? "" },
                        { "email", partner.Email ?? "" },
                        { "phone", partner.Phone ?? "" },
                        { "street", partner.Street ?? "" },
                        { "street2", partner.Street2 ?? "" },
                        { "city", partner.City ?? "" },
                        { "zip", partner.Zip ?? "" },
                        { "customer_rank", partner.CustomerRank },
                        { "supplier_rank", partner.SupplierRank },
                        { "state_id", partner.StateId > 0 ? partner.StateId : null },
                        { "country_id", partner.CountryId > 0 ? partner.CountryId : null },
                         { "type", partner.Type ?? "" }, // ✅ now added
                { "parent_id", partner.ParentId > 0 ? partner.ParentId : null } // ✅ now added
                    }
                        },
                        kwargs = new { }
                    }
                };

                var createResult = await ExecuteOdooRequest<OdooCreateResult>("/web/dataset/call_kw", createPayload, cancellationToken);

                if (createResult?.Result > 0)
                {
                    partner.Id = createResult.Result;
                    return partner;
                }


                _logger.LogWarning("⚠️ Failed to create partner in Odoo. Response: {Response}", JsonSerializer.Serialize(createResult));
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding or creating partner with email '{Email}'", partner.Email ?? "[not provided]");
                throw new InvalidOperationException($"Failed to find or create partner in Odoo: {ex.Message}", ex);
            }
        }

        public async Task<List<OdooCustomer>> GetCustomersToSync(DateTime? lastSyncTime = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var domain = new List<object[]>
            {
                new object[] { OdooConstants.Fields.CustomerRank, OdooConstants.Api.DomainGreaterThan, 0 } // Only customers with customer rank > 0
            };

                // Only get customers that are marked for Amazon sync
                domain.Add(new object[] {
                OdooConstants.Fields.AmazonSync,
                OdooConstants.Api.DomainEqual,
                OdooConstants.Defaults.TrueValue
            });

                // Filter by last update time if provided
                if (lastSyncTime.HasValue)
                {
                    domain.Add(new object[] {
                    OdooConstants.Fields.WriteDate,
                    OdooConstants.Api.DomainGreaterEqual,
                    lastSyncTime.Value.ToString(OdooConstants.DateTimeFormats.OdooDateTimeFormat)
                });
                }

                var query = new
                {
                    model = OdooConstants.Models.Partner,
                    method = OdooConstants.Api.MethodSearchRead,
                    args = new object[] { domain.ToArray() },
                    fields = new[]
                    {
                    OdooConstants.Fields.Id,
                    OdooConstants.Fields.Name,
                    OdooConstants.Fields.Email,
                    OdooConstants.Fields.Phone,
                    OdooConstants.Fields.Street,
                    OdooConstants.Fields.Street2,
                    OdooConstants.Fields.City,
                    OdooConstants.Fields.StateId,
                    OdooConstants.Fields.Zip,
                    OdooConstants.Fields.CountryId,
                    OdooConstants.Fields.WriteDate
                },
                    limit = OdooConstants.Defaults.DefaultLimit // Limit the number of records to prevent timeouts
                };

                var result = await ExecuteOdooRequest<OdooSearchResult<OdooCustomer>>(OdooConstants.Api.JsonRpcEndpoint, query, cancellationToken);
                return result?.Records ?? new List<OdooCustomer>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customers to sync from Odoo");
                throw new InvalidOperationException("Failed to retrieve customers from Odoo", ex);
            }
        }

        /// <summary>
        /// Updates the status of an existing order in Odoo based on its Amazon Order ID.
        /// </summary>
        /// <param name="amazonOrderId">The Amazon Order ID of the order to update.</param>
        /// <param name="status">The new status to set for the order.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The updated Odoo order with the new status.</returns>
        /// <exception cref="ArgumentException">Thrown when amazonOrderId or status is null or empty, or when the status cannot be mapped to an Odoo status.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no order with the specified Amazon Order ID is found.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the order status update fails.</exception>
        public async Task<OdooOrder> UpdateOrderStatusAsync(string amazonOrderId, string status, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(amazonOrderId))
                throw new ArgumentException("Amazon Order ID cannot be empty", nameof(amazonOrderId));

            if (string.IsNullOrEmpty(status))
                throw new ArgumentException("Status cannot be empty", nameof(status));

            try
            {
                // First, find the order in Odoo by its Amazon order ID
                var searchData = new
                {
                    model = OdooConstants.Models.SaleOrder,
                    method = OdooConstants.Api.MethodSearchRead,
                    args = new object[] { new object[] { OdooConstants.Fields.ClientOrderRef, OdooConstants.Api.DomainEqual, amazonOrderId } },
                    fields = new[]
                    {
                    OdooConstants.Fields.Id,
                    OdooConstants.Fields.Name,
                    OdooConstants.Fields.State,
                    OdooConstants.Fields.DateOrder,
                    OdooConstants.Fields.AmountTotal,
                    OdooConstants.Fields.PartnerId,
                    OdooConstants.Fields.ClientOrderRef
                },
                    limit = 1
                };

                var searchResult = await ExecuteOdooRequest<OdooSearchResult<Dictionary<string, object>>>(OdooConstants.Api.JsonRpcEndpoint, searchData, cancellationToken);
                var orderData = searchResult?.Records?.FirstOrDefault();

                if (orderData == null || !orderData.TryGetValue(OdooConstants.Fields.Id, out var orderIdObj) || orderIdObj == null)
                {
                    _logger.LogWarning("Order with Amazon Order ID {AmazonOrderId} not found in Odoo", amazonOrderId);
                    throw new KeyNotFoundException($"Order with Amazon Order ID {amazonOrderId} not found in Odoo");
                }

                var orderId = Convert.ToInt32(orderIdObj);

                // Map the status to Odoo's status
                var statusMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [OdooConstants.OrderStatus.Pending] = OdooConstants.OrderStatus.Draft,
                    [OdooConstants.OrderStatus.Unshipped] = OdooConstants.OrderStatus.Sale,
                    [OdooConstants.OrderStatus.PartiallyShipped] = OdooConstants.OrderStatus.Sale,
                    [OdooConstants.OrderStatus.Shipped] = OdooConstants.OrderStatus.Done,
                    [OdooConstants.OrderStatus.Delivered] = OdooConstants.OrderStatus.Done,
                    [OdooConstants.OrderStatus.Canceled] = OdooConstants.OrderStatus.Cancel,
                    [OdooConstants.OrderStatus.Unfulfillable] = OdooConstants.OrderStatus.Cancel
                };

                if (!statusMapping.TryGetValue(status, out var odooStatus))
                {
                    _logger.LogWarning("Status '{Status}' cannot be mapped to an Odoo order status", status);
                    throw new ArgumentException($"Status '{status}' cannot be mapped to an Odoo order status", nameof(status));
                }

                // Check if the status is already set to the desired value
                if (orderData.TryGetValue(OdooConstants.Fields.State, out var currentStatus) &&
                    string.Equals(currentStatus?.ToString(), odooStatus, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("Order {AmazonOrderId} already has status {Status}", amazonOrderId, odooStatus);
                    return MapToOdooOrder(orderData);
                }

                // Update the order status
                var updateData = new
                {
                    model = OdooConstants.Models.SaleOrder,
                    method = OdooConstants.Api.MethodWrite,
                    args = new object[]
                    {
                    new[] { orderId },
                    new Dictionary<string, object>
                    {
                        { OdooConstants.Fields.State, odooStatus },
                        { OdooConstants.Fields.WriteDate, DateTime.UtcNow.ToString(OdooConstants.DateTimeFormats.OdooDateTimeFormat) }
                    }
                    },
                    kwargs = new { }
                };

                var result = await ExecuteOdooRequest<Dictionary<string, object>>(OdooConstants.Api.JsonRpcEndpoint, updateData, cancellationToken);

                if (result != null && result.TryGetValue(OdooConstants.Api.Result, out var resultValue) && resultValue is bool success && success)
                {
                    _logger.LogInformation("Successfully updated order {AmazonOrderId} status to {Status}", amazonOrderId, odooStatus);

                    // Return the updated order
                    var updatedOrder = await GetOrderByIdAsync(orderId, cancellationToken);
                    if (updatedOrder != null)
                    {
                        return updatedOrder;
                    }

                    _logger.LogWarning("Failed to retrieve updated order {AmazonOrderId} after status update", amazonOrderId);
                    throw new InvalidOperationException($"Failed to retrieve updated order {amazonOrderId} after status update");
                }

                _logger.LogWarning("Failed to update order {AmazonOrderId} status to {Status}", amazonOrderId, odooStatus);
                throw new InvalidOperationException($"Failed to update order {amazonOrderId} status to {odooStatus}");
            }
            catch (Exception ex) when (ex is not ArgumentException && ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "Error updating order status for Amazon Order ID {AmazonOrderId}", amazonOrderId);
                throw new InvalidOperationException($"Failed to update order status for Amazon Order ID {amazonOrderId}", ex);
            }
        }

        /// <summary>
        /// Retrieves an order from Odoo by its internal ID.
        /// </summary>
        /// <param name="orderId">The internal Odoo order ID.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The order if found, or null if no order exists with the specified ID.</returns>
        /// <exception cref="InvalidOperationException">Thrown when there is an error retrieving the order.</exception>
        private async Task<OdooOrder?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            try
            {
                var searchData = new
                {
                    model = OdooConstants.Models.SaleOrder,
                    method = OdooConstants.Api.MethodSearchRead,
                    args = new object[]
                    {
                    new object[] { OdooConstants.Fields.Id, OdooConstants.Api.DomainEqual, orderId }
                    },
                    fields = new string[]
                    {
                    OdooConstants.Fields.Id,
                    OdooConstants.Fields.Name,
                    OdooConstants.Fields.State,
                    OdooConstants.Fields.DateOrder,
                    OdooConstants.Fields.AmountTotal,
                    OdooConstants.Fields.PartnerId,
                    OdooConstants.Fields.ClientOrderRef
                    },
                    limit = 1
                };

                var result = await ExecuteOdooRequest<OdooSearchResult<Dictionary<string, object>>>(OdooConstants.Api.JsonRpcEndpoint, searchData, cancellationToken);
                var orderData = result?.Records?.FirstOrDefault();

                if (orderData == null)
                    return null;

                var order = new OdooOrder
                {
                    Id = orderData.TryGetValue(OdooConstants.Fields.Id, out var id) && id != null ? Convert.ToInt32(id) : 0,
                    Name = orderData.TryGetValue(OdooConstants.Fields.Name, out var name) ? name?.ToString() : null,
                    State = orderData.TryGetValue(OdooConstants.Fields.State, out var state) ? state?.ToString() : null,
                    DateOrder = orderData.TryGetValue(OdooConstants.Fields.DateOrder, out var dateOrder) ? dateOrder?.ToString() : string.Empty,
                    AmountTotal = orderData.TryGetValue(OdooConstants.Fields.AmountTotal, out var amountTotal) ?
                                Convert.ToDecimal(amountTotal) : 0m,
                    AmazonOrderId = orderData.TryGetValue(OdooConstants.Fields.ClientOrderRef, out var clientOrderRef) ?
                                  clientOrderRef?.ToString() : null,
                    ClientOrderRef = orderData.TryGetValue(OdooConstants.Fields.ClientOrderRef, out var clientRef) ?
                                   clientRef?.ToString() : null
                };

                if (orderData.TryGetValue(OdooConstants.Fields.PartnerId, out var partnerIdObj))
                {
                    if (partnerIdObj is object[] partnerIdArray && partnerIdArray.Length >= 2)
                    {
                        order.PartnerId = Convert.ToInt32(partnerIdArray[0]);
                    }
                    else if (partnerIdObj is int partnerId)
                    {
                        order.PartnerId = partnerId;
                    }
                }

                return order;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order by ID {OrderId}", orderId);
                throw new InvalidOperationException($"Failed to retrieve order with ID {orderId}", ex);
            }
        }

        public async Task<List<OdooProduct>> GetProductsToSync(DateTime? lastSyncTime = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var domain = new List<object[]>();

                if (lastSyncTime.HasValue)
                {
                    domain.Add(new object[] { "write_date", ">=", lastSyncTime.Value.ToString("yyyy-MM-dd HH:mm:ss") });
                }

                var fields = new List<string>
            {
                "id", "name", "default_code", "barcode", "list_price", "standard_price",
                "categ_id", "uom_id", "active", "type", "description", "description_purchase",
                "description_sale", "weight", "volume", "tracking", "sale_ok", "purchase_ok",
                "pos_categ_id", "image_1920", "image_1024", "image_512"
            };

                var result = await ((IOdooService)this).SearchReadAsync<Dictionary<string, object>>(
                    "product.product",
                    domain,
                    fields,
                    OdooConstants.Defaults.DefaultLimit,
                    0,
                    "id ASC",
                    cancellationToken);

                if (result?.Records == null || !result.Records.Any())
                {
                    return new List<OdooProduct>();
                }

                var products = new List<OdooProduct>();

                foreach (var productData in result.Records)
                {
                    var product = new OdooProduct
                    {
                        Id = Convert.ToInt32(productData.GetValueOrDefault("id")),
                        Name = productData.GetValueOrDefault("name")?.ToString() ?? string.Empty,
                        DefaultCode = productData.GetValueOrDefault("default_code")?.ToString() ?? string.Empty,
                        Barcode = productData.GetValueOrDefault("barcode")?.ToString() ?? string.Empty,
                        ListPrice = Convert.ToDecimal(productData.GetValueOrDefault("list_price") ?? 0m),
                        StandardPrice = Convert.ToDecimal(productData.GetValueOrDefault("standard_price") ?? 0m),
                        Active = Convert.ToBoolean(productData.GetValueOrDefault("active") ?? true),
                        Type = productData.GetValueOrDefault("type")?.ToString() ?? "product",
                        Description = productData.GetValueOrDefault("description")?.ToString() ?? string.Empty,
                        DescriptionPurchase = productData.GetValueOrDefault("description_purchase")?.ToString() ?? string.Empty,
                        DescriptionSale = productData.GetValueOrDefault("description_sale")?.ToString() ?? string.Empty,
                        Weight = productData.GetValueOrDefault("weight") as double?,
                        Volume = productData.GetValueOrDefault("volume") as double?,
                        Tracking = productData.GetValueOrDefault("tracking")?.ToString() ?? "none",
                        SaleOk = productData.GetValueOrDefault("sale_ok") as bool? ?? true,
                        PurchaseOk = productData.GetValueOrDefault("purchase_ok") as bool? ?? true,
                        ImageSmall = productData.GetValueOrDefault("image_512")?.ToString() ?? string.Empty,
                        ImageMedium = productData.GetValueOrDefault("image_1024")?.ToString() ?? string.Empty,
                        ImageLarge = productData.GetValueOrDefault("image_1920")?.ToString() ?? string.Empty
                    };

                    // Handle category
                    if (productData.GetValueOrDefault("categ_id") is object[] categArray && categArray.Length > 1)
                    {
                        product.CategId = Convert.ToInt32(categArray[0]);
                        product.CategName = categArray[1]?.ToString() ?? string.Empty;
                    }

                    // Handle UoM
                    if (productData.GetValueOrDefault("uom_id") is object[] uomArray && uomArray.Length > 1)
                    {
                        product.UomId = Convert.ToInt32(uomArray[0]);
                        product.UomName = uomArray[1]?.ToString() ?? string.Empty;
                    }

                    // Handle POS category
                    if (productData.GetValueOrDefault("pos_categ_id") is object[] posCategArray && posCategArray.Length > 1)
                    {
                        product.PosCategId = Convert.ToInt32(posCategArray[0]);
                        product.PosCategName = posCategArray[1]?.ToString() ?? string.Empty;
                    }

                    products.Add(product);
                }

                _logger.LogInformation("Retrieved {Count} products from Odoo", products.Count);
                return products;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products from Odoo");
                throw new InvalidOperationException("Failed to retrieve products from Odoo", ex);
            }
        }

        public async Task<OdooProduct> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            try
            {
                var domain = new List<object[]> { new object[] { "id", "=", productId } };
                var fields = new List<string> { "id", "name", "default_code", "barcode", "list_price", "standard_price" };

                var result = await ((IOdooService)this).SearchReadAsync<Dictionary<string, object>>("product.product", domain, fields, 1, 0, null, cancellationToken);

                if (result?.Records == null || !result.Records.Any())
                {
                    throw new KeyNotFoundException($"Product with ID {productId} not found");
                }

                var productData = result.Records.First();

                return new OdooProduct
                {
                    Id = Convert.ToInt32(productData.GetValueOrDefault("id")),
                    Name = productData.GetValueOrDefault("name")?.ToString() ?? string.Empty,
                    DefaultCode = productData.GetValueOrDefault("default_code")?.ToString() ?? string.Empty,
                    Barcode = productData.GetValueOrDefault("barcode")?.ToString() ?? string.Empty,
                    ListPrice = Convert.ToDecimal(productData.GetValueOrDefault("list_price") ?? 0m),
                    StandardPrice = Convert.ToDecimal(productData.GetValueOrDefault("standard_price") ?? 0m)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {ProductId}", productId);
                throw;
            }
        }

        public async Task<OdooSearchResult<T>> SearchReadAsync<T>(string model, List<object[]>? domain = null, List<string>? fields = null, int limit = 100, int offset = 0, string? order = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var sessionCookie = await GetSessionCookie();
                var url = "/web/dataset/call_kw";

                var request = new
                {
                    jsonrpc = "2.0",
                    method = "call",
                    @params = new
                    {
                        model,
                        method = "search_read",
                        args = new object[] { domain ?? new List<object[]>() },
                        kwargs = new
                        {
                            fields = fields?.ToArray() ?? Array.Empty<string>(),
                            offset,
                            limit,
                            order = order ?? string.Empty
                        }
                    }
                };

                using var content = new StringContent(JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");

                using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
                requestMessage.Headers.Add("Cookie", sessionCookie);
                requestMessage.Content = content;

                using var response = await _httpClient.SendAsync(requestMessage, cancellationToken);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<OdooSearchResult<T>>(responseContent, _jsonOptions);

                if (result == null)
                {
                    throw new InvalidOperationException("Failed to deserialize Odoo search result");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SearchReadAsync for model: {Model}", model);
                throw;
            }
        }

        public async Task<bool> AuthenticateAsync()
        {
            var isAuthenticated = await _connector.AuthenticateAsync();
            if (isAuthenticated)
            {
                Uid = _connector.Uid;
            }
            return isAuthenticated;
        }

        public async Task<JsonElement?> CallMethodAsync(string model, string method, object[] args)
        {
            var payload = new
            {
                jsonrpc = JsonRpcVersion,
                method = "call",
                @params = new
                {
                    service = "object",
                    method = "execute_kw",
                    args = new object[] { _odooDb, Uid, _odooPassword, model, method, args }
                },
                id = _requestId++
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_url + "/jsonrpc", content);
            var responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Response: " + responseString);

            var jsonDoc = JsonDocument.Parse(responseString);
            if (jsonDoc.RootElement.TryGetProperty("result", out var result))
            {
                return result;
            }

            if (jsonDoc.RootElement.TryGetProperty("error", out var error))
            {
                string errorMessage = error.GetProperty("message").GetString();
                var debug = error.GetProperty("data").GetProperty("debug").GetString();
                Console.WriteLine("Error: " + errorMessage);
            }

            return null;
        }

        public async Task<JsonElement?> CallMethodAsync(string model, string method, object[] args, object? kwargs = null)
        {
            if (Uid == 0)
                await AuthenticateAsync();

            var payload = new
            {
                jsonrpc = JsonRpcVersion,
                method = "call",
                @params = new
                {
                    service = "object",
                    method = "execute_kw",
                    args = kwargs != null
                        ? new object[] { _odooDb, Uid, _odooPassword, model, method, args, kwargs }
                        : new object[] { _odooDb, Uid, _odooPassword, model, method, args }
                },
                id = _requestId++
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_url + "/jsonrpc", content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.Content.Headers.ContentType?.MediaType?.Contains("application/json") ?? true)
            {
                throw new Exception($"Expected JSON, got {response.Content.Headers.ContentType}. Response: {responseString}");
            }

            var jsonDoc = JsonDocument.Parse(responseString);
            if (jsonDoc.RootElement.TryGetProperty("result", out var result))
            {
                return result;
            }

            if (jsonDoc.RootElement.TryGetProperty("error", out var error))
            {
                string errorMessage = error.GetProperty("message").GetString();
                Console.WriteLine("Error: " + errorMessage);
                throw new Exception($"Odoo error: {errorMessage}");
            }

            return null;
        }

        public async Task<int> SearchFirstIdAsync(string model,
                                           object domain,
                                           string order = "id")
        {
            /* search(domain, offset, limit, order) ------------------------- */
            var idsResult = await CallMethodAsync(
                model,
                "search",
                new object[]
                {
            domain,        // ← required domain
            0,             // offset
            1,             // limit
            order          // order
                });

            /* Odoo returns e.g. [23]. Extract first element or 0. ---------- */
            if (idsResult is JsonElement elem &&
                elem.ValueKind == JsonValueKind.Array &&
                elem.GetArrayLength() > 0)
            {
                return elem[0].GetInt32();
            }
            return 0;
        }



        public async Task<int> GetOrCreateIdAsync(
            string model,
            object[] searchDomain,
            object createValues)
        {
            // 1. search
            var searchIds = await CallAsync<int[]>(Kw(
                model,
                "search",
                new object[] { searchDomain },
                new { limit = 1 }));

            if (searchIds.Length > 0)
                return searchIds[0];

            // 2. create
            int newId = await CallAsync<int>(Kw(
                model,
                "create",
                new object[] { createValues }));

            return newId;
        }


        // Put this inside OdooMiddlewareService
        private object Kw(string model, string method, object[] posArgs, object? kwargs = null) =>
            new
            {
                service = "object",
                method = "execute_kw",
                args = new object[]
                {
                    _odooDb,          // database
                    Uid,          // uid from AuthenticateAsync
                    _odooPassword,    // user pwd (or api key)
                    model,        // model name
                    method,       // e.g. "search"
                    posArgs,      // positional arguments for that method
                    kwargs ?? new { }   // keyword args
                }
            };


        public async Task<T> CallAsync<T>(object odooKw, bool retry = true)
        {
            var rpcRequest = new
            {
                jsonrpc = "2.0",
                id = Interlocked.Increment(ref _rpcId),
                method = "call",
                @params = odooKw
            };

            using var msg = new HttpRequestMessage(HttpMethod.Post, _rpcUrl)
            {
                Content = new StringContent(JsonSerializer.Serialize(rpcRequest, _jsonOptions),
                                            Encoding.UTF8,
                                            "application/json")
            };

            if (!string.IsNullOrWhiteSpace(_sessionId))
                msg.Headers.Add("Cookie", $"session_id={_sessionId}");

            using var resp = await _httpClient.SendAsync(msg);
            resp.EnsureSuccessStatusCode();

            // Odoo sends JSON; anything else means we lost the session
            if (!resp.Content.Headers.ContentType?.MediaType?.Contains("application/json") ?? true)
            {
                if (retry && await AuthenticateAsync())               // ← re‑login once
                    return await CallAsync<T>(odooKw, false);

                string html = await resp.Content.ReadAsStringAsync();
                throw new InvalidOperationException("Non‑JSON response from Odoo:\n" + html[..Math.Min(512, html.Length)]);
            }

            var rpcResponse = await JsonSerializer.DeserializeAsync<JsonRpcResponse<T>>
                                               (await resp.Content.ReadAsStreamAsync(), _jsonOptions)
                             ?? throw new InvalidOperationException("Empty RPC body");

            if (rpcResponse.Error is not null)
                throw new InvalidOperationException(
                    $"Odoo RPC error {rpcResponse.Error.Code}: {rpcResponse.Error.Message}");

            // cache session cookie
            if (_sessionId is null &&
                resp.Headers.TryGetValues("Set-Cookie", out var set))
            {
                _sessionId = set.Select(v => v.Split(';')[0])
                                .FirstOrDefault(v => v.StartsWith("session_id="))?
                                .Split('=')[1];
            }

            return rpcResponse.Result!;
        }

        private sealed record JsonRpcResponse<T>
        (
            string Jsonrpc,
            int Id,
            T? Result,
            RpcError? Error
        );

        public async Task<int> TryGetIdAsync(string model, object[] domain)
        {
            var ids = await CallAsync<int[]>(new
            {
                model,
                method = "search",
                args = new object[] { domain },
                kwargs = new { limit = 1 }
            });

            return ids[0];
        }


        /* ------------ build search domain ---------------------------------- */
        public object[] Dom(params (string field, string op, object val)[] conds)
                => conds.Select(c => new object[] { c.field, c.op, c.val }).ToArray();

        /* ------------ quick “exists” check ---------------------------------- */
        public async Task<bool> ExistsAsync(string model, object[] domain)
        {
            var ids = await CallAsync<int[]>(Kw(
                model,
                "search",
                new object[] { domain },
                new { limit = 1 }));

            return ids.Length > 0;
        }

        /* ------------ get first matching id --------------------------------- */
        // Helper that returns the first ID matching the domain or 0 when none found
        public async Task<int> GetIdAsync(string model, object[] domain)
        {
            var ids = await CallAsync<int[]>(Kw(            // ← Kw builds execute_kw
                model,
                "search",
                new object[] { domain },
                new { limit = 1 }));

            return ids.Length > 0 ? ids[0] : 0;
        }

        public async Task<int> PushTemplateToOdooAsync(ProductDTO tpl)
        {


            /* 1. product.template ---------------------------------------------- */
            int tmplId = await GetOrCreateIdAsync(
                "product.template",
                Dom(("name", "=", tpl.Name)),
                new
                {
                    name = tpl.Name,
                    default_code = tpl.Sku,
                    categ_id = 1,   // single int
                    type = "product",
                    detailed_type = "product",
                    sale_ok = true,
                    purchase_ok = true,
                    tracking = "none",
                    list_price = tpl.NetPrice,
                    qty_available = tpl.Quantity,
                    standard_price = tpl.NetPrice, // cost price

                    /* Units of measure (1 = “Units” in demo data) */
                    uom_id = 1,
                    uom_po_id = 1,

                    /* warn the user on sale / purchase lines */
                    sale_line_warn = "warning",
                    sale_line_warn_msg = "Check stock before sale",
                    purchase_line_warn = "warning",
                    purchase_line_warn_msg = "Request quality certificate",

                    /* DO NOT send product_variant_ids here */
                });

            /* 2. collect attributes/values ------------------------------------- */
            var attrValueIds = new Dictionary<string, List<int>>();

            foreach (var v in tpl.Variants)
            {
                foreach (KeyValuePair<string, string> kv in v.Attributes)   // 👈 no deconstruct
                {
                    string attr = kv.Key;
                    string val = kv.Value;

                    int attrId = await GetOrCreateIdAsync(
                        "product.attribute",
                        Dom(("name", "=", attr)),
                        new { name = attr });

                    int valId = await GetOrCreateIdAsync(
                        "product.attribute.value",
                        Dom(("name", "=", val), ("attribute_id", "=", attrId)),
                        new { name = val, attribute_id = attrId });

                    if (!attrValueIds.TryGetValue(attr, out var list))
                        attrValueIds[attr] = list = new();
                    if (!list.Contains(valId)) list.Add(valId);
                }
            }

            /* 3. attribute lines on template ----------------------------------- */
            foreach (var (attr, valIds) in attrValueIds)
            {
                int attrId = await GetOrCreateIdAsync("product.attribute",
                                                            Dom(("name", "=", attr)),
                                                            new { name = attr });

                int lineId = await GetOrCreateIdAsync(
                    "product.template.attribute.line",
                    Dom(("product_tmpl_id", "=", tmplId), ("attribute_id", "=", attrId)),
                    new
                    {
                        product_tmpl_id = tmplId,
                        attribute_id = attrId,
                        value_ids = new object[] { new object[] { 6, 0, valIds.ToArray() } }
                    });

                foreach (int valId in valIds)
                {
                    decimal extra = LookupPriceExtra(attr, valId, tpl); // your own rule

                    int ptavId = await GetOrCreateIdAsync(
                        "product.template.attribute.value",
                        Dom(("attribute_line_id", "=", lineId),
                                  ("product_attribute_value_id", "=", valId)),
                        new
                        {
                            attribute_line_id = lineId,
                            product_tmpl_id = tmplId,
                            product_attribute_value_id = valId,
                            price_extra = extra
                        });

                    await UpdateRecordAsync("product.template.attribute.value",
                                                  ptavId,
                                                  new { price_extra = extra });
                }
            }
            var category = await _categories.GetByIdAsync(tpl.CategoryId ?? 0);
            var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;
            /* 4. create / update variants -------------------------------------- */
            foreach (var v in tpl.Variants)
            {
                var valueIds = new List<int>();
                foreach (KeyValuePair<string, string> kv in v.Attributes)
                {
                    int valId = await GetIdAsync("product.attribute.value",
                                                       Dom(("name", "=", kv.Value)));
                    valueIds.Add(valId);
                }

                if (valueIds == null || valueIds.Count == 0)
                {
                    Console.WriteLine($"⚠️ No attribute values found for variant SKU. Skipping...", v.Sku);
                    continue;
                }



            }

            var result = await CallMethodAsync(
                "product.product",
                "search_read",
                new object[]                      // positional args array
                {
                    new object[]                  // 1️⃣  domain
                    {
                        new object[] { "product_tmpl_id", "=", tmplId },
                        new object[] { "active", "in", new object[] { true, false } }
                    },
                    new[]                         // 2️⃣  list of fields to read
                    {
                        "id", "default_code", "barcode", "product_template_variant_value_ids"
                    }

                });


            var productIds = new List<int>();
            if (result is JsonElement elem && elem.ValueKind == JsonValueKind.Array)
            {
                foreach (var rec in elem.EnumerateArray())
                {
                    if (rec.TryGetProperty("id", out var idProp) &&
                        idProp.ValueKind == JsonValueKind.Number)
                    {
                        productIds.Add(idProp.GetInt32());
                    }
                }
            }

            var variants = tpl.Variants.ToList();
            var productsIds = productIds;

            int count = Math.Min(variants.Count, productsIds.Count);

            for (int i = 0; i < count; i++)
            {
                var v = variants[i];
                int prodId = productsIds[i];

                var odooFields = new
                {
                    name = tpl.Name,
                    default_code = v.Sku,
                    barcode = v.Barcode,
                    list_price = v.NetPrice,
                    categ_id = 1,
                    qty_available = v.Quantity
                };

                await UpdateRecordAsync("product.product", prodId, odooFields);
                await AdjustQuantityUsingWizardAsync(prodId, tmplId, v.Quantity);

                var localVariant = await _Context.tProductVariants
                   .FirstOrDefaultAsync(x => x.SKU == v.Sku);

                if (localVariant != null)
                {
                    localVariant.OdooId = prodId;
                    _Context.tProductVariants.Update(localVariant);
                }
            }




            return tmplId;
        }


        private async Task<int> GetDefaultInternalLocationIdAsync()
        {
            // 1. Try WH/Stock (English) or WH/Bestand (German)
            int locId = await SearchFirstIdAsync(
                "stock.location",
                Dom(
                    ("usage", "=", "internal"),
                    ("complete_name", "ilike", "WH/Stock")));

            if (locId != 0) return locId;

            locId = await SearchFirstIdAsync(
                "stock.location",
                Dom(
                    ("usage", "=", "internal"),
                    ("complete_name", "ilike", "WH/Bestand")));

            if (locId != 0) return locId;

            // 2. Fallback: *any* internal location of the current company
            locId = await SearchFirstIdAsync(
                "stock.location",
                Dom(("usage", "=", "internal")));

            return locId;   // may be 0 => caller will throw
        }

        private async Task AdjustQuantityUsingWizardAsync(int productId, int productTempId, decimal qty)
        {
            int locationId = await GetDefaultInternalLocationIdAsync();
            if (locationId == 0)
                throw new InvalidOperationException("No internal stock location found in Odoo.");

            /* 1. create the transient wizard record ------------------------- */
            int? wizId = await CreateRecordAsync("stock.change.product.qty", new
            {
                product_id = productId,
                //location_id = locationId,
                new_quantity = qty,
                product_tmpl_id = productTempId
            });

            /* 2. run the wizard -------------------------------------------- */
            await CallMethodAsync(
                "stock.change.product.qty",
                "change_product_qty",
                new object[] { wizId });
        }

        private decimal LookupPriceExtra(string attr, int valId, ProductDTO tpl)
        {

            // quick/dirty: inspect the value name via cache/read
            string valueName = CallMethodAsync("product.attribute.value", "read",
                                                     new object[] { new[] { valId } },
                                                     new { fields = new[] { "name" } })
                                   .Result?[0].GetProperty("name").GetString() ?? "";

            foreach (var v in tpl.Variants)
            {
                if (v.Attributes is IDictionary<string, string> dict &&
                    dict.TryGetValue(attr, out var attrValue) &&
                    attrValue == valueName)
                {
                    return v.NetPrice;
                }

            }

            return 0;
        }



        public async Task<bool> LoginAsync()
        {
            var loginData = new
            {
                jsonrpc = "2.0",
                method = "call",
                params_ = new
                {
                    service = "common",
                    method = "login",
                    args = new object[] { _odooDb, _odooUsername, _odooPassword }
                },
                id = 1
            };

            // Fix: rename params_ back to "params" in JSON
            var json = JsonConvert.SerializeObject(loginData).Replace("params_", "params");
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_rpcUrl}", content);
            var resultJson = await response.Content.ReadAsStringAsync();
            var result = JObject.Parse(resultJson);

            if (result["result"] != null && result["result"].Type != JTokenType.Null)
            {
                Uid = result["result"].Value<int>();
                Console.WriteLine("✓ Successfully logged in");

                // Create HTTP session for report
                var sessionData = new
                {
                    jsonrpc = "2.0",
                    method = "call",
                    @params = new
                    {
                        db = _odooDb,
                        login = _odooUsername,
                        password = _odooPassword
                    },
                    id = 2
                };

                var sessionContent = new StringContent(JsonConvert.SerializeObject(sessionData), Encoding.UTF8, "application/json");
                await _httpClient.PostAsync($"{_url}/web/session/authenticate", sessionContent);

                return true;
            }
            else
            {
                Console.WriteLine("✗ Login failed!");
                return false;
            }
        }

        public async Task<string> GenerateInvoicePdfAsync(int invoiceId, string filename = null)
        {
            await LoginAsync();
            if (Uid <= 0)
            {
                Console.WriteLine("You need to log in first!");
                return null;
            }

            filename ??= $"invoice_{invoiceId}.pdf";

            Console.WriteLine($"Generating invoice report for invoice ID {invoiceId}...");

            string reportUrl = $"{_url}/report/pdf/account.report_invoice_with_payments/{invoiceId}";

            try
            {
                var response = await _httpClient.GetAsync(reportUrl);
                var bytes = await response.Content.ReadAsByteArrayAsync();

                if (response.IsSuccessStatusCode && bytes.Length > 4 && bytes[0] == 0x25 && bytes[1] == 0x50) // %PDF
                {
                    string base64Pdf = Convert.ToBase64String(bytes);
                    Console.WriteLine("✓ PDF converted to Base64 successfully.");
                    return base64Pdf;
                }
                else
                {
                    Console.WriteLine($"✗ Failed to generate the report - Status: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ An error occurred: {ex.Message}");
                return null;
            }
        }

        public async Task MarkInvoiceAsPaid(int orderId, int customerId, List<InvoiceLineDto> orderLines, string PaymentMethod)
        {


            int invoiceId;

            // Step 1: Try to find invoice
            var invoiceSearch = await CallMethodAsync(
                "account.move",
                "search_read",
                new object[]
                {
            new object[] { new object[] { "invoice_origin", "=", orderId.ToString() } }
                },
                new { fields = new[] { "id", "state", "partner_id", "amount_total", "payment_state" }, limit = 1 }
            );

            string state;
            int partnerId;
            decimal amountTotal;
            string PaymentState;
            if (!invoiceSearch.HasValue || invoiceSearch.Value.GetArrayLength() == 0)
            {
                // Invoice doesn't exist, create it
                Console.WriteLine($"ℹ️ No invoice found for order {orderId}, creating one...");

                invoiceId = await CreateAndPostInvoiceForOrderAsync(orderId, customerId, orderLines) ?? 0;
                if (invoiceId == 0)
                {
                    Console.WriteLine($"❌ Failed to create invoice for order {orderId}");
                    return;
                }

                // Fetch it again to get amount/partner/state
                invoiceSearch = await CallMethodAsync(
                    "account.move",
                    "read",
                    new object[] { new[] { invoiceId } },
                    new { fields = new[] { "state", "partner_id", "amount_total", "payment_state" } }
                );

                if (!invoiceSearch.HasValue || invoiceSearch.Value.GetArrayLength() == 0)
                {
                    Console.WriteLine("❌ Could not read newly created invoice.");
                    return;
                }

                var invoice = invoiceSearch.Value[0];
                state = invoice.GetProperty("state").GetString();
                PaymentState = invoice.GetProperty("payment_state").GetString();
                partnerId = invoice.GetProperty("partner_id")[0].GetInt32();
                amountTotal = invoice.GetProperty("amount_total").GetDecimal();
            }
            else
            {
                var invoice = invoiceSearch.Value[0];
                invoiceId = invoice.GetProperty("id").GetInt32();
                state = invoice.GetProperty("state").GetString();
                PaymentState = invoice.GetProperty("payment_state").GetString();
                partnerId = invoice.GetProperty("partner_id")[0].GetInt32();
                amountTotal = invoice.GetProperty("amount_total").GetDecimal();
            }

            // Step 2: Post if still draft
            if (PaymentState == "draft")
            {
                await CallMethodAsync("account.move", "action_post", new object[] { new[] { invoiceId } });
                Console.WriteLine($"📤 Invoice {invoiceId} posted.");
            }

            // Step 3: Skip if already paid
            if (PaymentState == "paid")
            {
                Console.WriteLine($"ℹ️ Invoice {invoiceId} already marked as paid.");
                return;
            }


            var methodSearchResult = await CallMethodAsync(
                "account.payment.method",
                "search_read",
                new object[]
                {
                    new object[]
                    {
                        new object[] { "name", "=", "Manual" },
                    }
                },
                new { fields = new[] { "id", "name" }, limit = 1 }
            );

            int paymentMethodId;

            if (!methodSearchResult.HasValue || methodSearchResult.Value.GetArrayLength() == 0)
            {
                Console.WriteLine($"⚠️ Payment method '{PaymentMethod}' not found. Creating it...");

                var createMethodResult = await CreateRecordAsync("account.payment.method", new Dictionary<string, object>
                {
                    ["code"] = PaymentMethod.ToLower().Replace(" ", "_"),
                    ["name"] = PaymentMethod,
                    ["payment_type"] = "inbound"
                });

                if (createMethodResult == null || createMethodResult == 0)
                {
                    Console.WriteLine($"❌ Failed to create payment method '{PaymentMethod}'.");
                    return;
                }

                paymentMethodId = createMethodResult.Value;
            }
            else
            {
                paymentMethodId = methodSearchResult.Value[0].GetProperty("id").GetInt32();
            }


            // Step: Search for payment method line (account.payment.method.line)
            var methodLineSearch = await CallMethodAsync(
                "account.payment.method.line",
                "search_read",
                new object[]
                {
                    new object[]
                    {
                        new object[] { "payment_method_id", "=", paymentMethodId },
                        new object[] { "journal_id", "=", 6 }  // Replace 1 with your actual journal ID
                    }
                },
                new { fields = new[] { "id", "name" }, limit = 1 }
            );

            if (!methodLineSearch.HasValue || methodLineSearch.Value.GetArrayLength() == 0)
            {
                Console.WriteLine("❌ Could not find a valid payment method line (account.payment.method.line) for the journal.");
                return;
            }

            int paymentMethodLineId = methodLineSearch.Value[0].GetProperty("id").GetInt32();


            // ✅ Use the found or created payment method
            var paymentFields = new Dictionary<string, object>
            {
                ["partner_id"] = partnerId,
                ["amount"] = amountTotal,
                ["payment_type"] = "inbound",
                ["partner_type"] = "customer",
                ["payment_method_line_id"] = paymentMethodLineId,
                ["journal_id"] = 6,
                ["ref"] = $"Payment for Order {orderId}",

            };


            int? paymentId = await CreateRecordAsync("account.payment", paymentFields);
            if (paymentId == null || paymentId == 0)
            {
                Console.WriteLine("❌ Failed to create payment.");
                return;
            }

            await CallMethodAsync("account.payment", "action_post", new object[] { new[] { paymentId } });
            Console.WriteLine($"✅ Invoice {invoiceId} marked as paid via payment {paymentId}.");

            var registerPaymentId = await CreateRecordAsync("account.payment.register", new Dictionary<string, object>
            {
                ["payment_date"] = DateTime.Today.ToString("yyyy-MM-dd"),
                ["amount"] = amountTotal, // Amount to pay (Invoice amount or the custom amount)
                ["journal_id"] = 6,  // Your Journal (e.g., Bank)
                ["payment_method_line_id"] = paymentMethodLineId, // Correct field for the payment method line
                ["payment_type"] = "inbound",  // "inbound" for customer payments or "outbound" for vendor payments
                ["partner_type"] = "customer", // Customer type, use "vendor" for vendor payments
                ["communication"] = $"Payment for INV/{invoiceId}",
                ["currency_id"] = 1, // Currency ID, optional (e.g., USD)
                ["line_ids"] = new object[]
                {
                    new object[]
                    {
                        0, 0, new Dictionary<string, object> { { "move_id", invoiceId } }
                    }
                }
            });

            await CallMethodAsync("account.payment.register", "action_create_payments", new object[] { new[] { registerPaymentId } });


            var invoiceStatusCheck = await CallMethodAsync("account.move", "read", new object[] { new[] { invoiceId } }, new { fields = new[] { "payment_state" } });
            string invoiceState = invoiceStatusCheck.Value[0].GetProperty("payment_state").GetString();

            if (invoiceState != "paid")
            {
                // If the state is still not "paid", mark it as paid manually
                //await CallMethodAsync("account.move", "action_invoice_paid", new object[] { new[] { invoiceId } });
                var Fields = new Dictionary<string, object>
                {
                    ["payment_state"] = "paid",
                };
                await UpdateRecordAsync("account.move", invoiceId, Fields);
                Console.WriteLine($"✅ Invoice {invoiceId} marked as paid manually.");
            }


        }


        public async Task<List<OdooOrderData>> GetOdooOrdersWithInvoicesAsync(List<int> odooIds)
        {
            //using var scope = _scopeFactory.CreateScope();
            //var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
            //var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
            //var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();

            //// Initialize and authenticate Odoo
            //await _odoo.InitializeAsync();
            //if (!await _odoo.AuthenticateAsync())
            //    return null;

            // List to store the results
            var orderList = new List<OdooOrderData>();

            // Loop through Odoo IDs and fetch orders and invoices
            foreach (var odooId in odooIds)
            {
                try
                {
                    // 1. Search for the order in Odoo using the sale.order model
                    var searchResult = await CallMethodAsync(
                        "sale.order",
                        "search_read",
                        new object[] { new object[] { new object[] { "id", "=", odooId } } },
                        new { fields = new[] { "id", "name", "state", "invoice_count", "partner_id", "order_line" } }
                    );

                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        var orderRecord = searchResult.Value[0];
                        var orderStatus = orderRecord.GetProperty("state").GetString();
                        var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();
                        var orderName = orderRecord.GetProperty("name").GetString();

                        // Fetch customer data (optional, as you already have partner_id)

                        // Initialize the OdooOrderData object to store the order and invoice details
                        var odooOrderData = new OdooOrderData
                        {
                            OdooId = odooId,
                            OrderName = orderName,
                            OrderStatus = orderStatus,
                            InvoiceCreated = invoiceCount > 0,
                            Invoices = new List<OdooInvoiceData>()
                        };

                        // 2. Check if the order has invoices (invoice_count > 0)
                        if (invoiceCount > 0)
                        {
                            // Prepare the request to fetch invoice data

                            // Step 1: Try to find invoice
                            var invoicesResponse = await CallMethodAsync(
                                "account.move",
                                "search_read",
                                new object[]
                                {
            new object[] { new object[] { "invoice_origin", "=", odooOrderData.OrderName.ToString() } }
                                },
                                new { fields = new[] { "id", "state", "partner_id", "amount_total", "payment_state" }, limit = 1 }
                            );

                            // Check if the response has data and is of type JsonArray
                            if (invoicesResponse.HasValue)
                            {
                                // The response is valid and is an array, so iterate through the array
                                foreach (var invoice in invoicesResponse.Value.EnumerateArray()) // .Value is the actual JsonElement here
                                {
                                    var invoiceData = new OdooInvoiceData();

                                    // Use TryGetProperty to safely access properties
                                    if (invoice.TryGetProperty("id", out var idProperty))
                                    {
                                        invoiceData.InvoiceId = idProperty.GetInt32();
                                    }

                                    if (invoice.TryGetProperty("state", out var stateProperty))
                                    {
                                        invoiceData.InvoiceStatus = stateProperty.GetString();
                                    }

                                    if (invoice.TryGetProperty("amount_total", out var amountProperty))
                                    {
                                        invoiceData.AmountTotal = amountProperty.GetDecimal();
                                    }

                                    if (invoice.TryGetProperty("invoice_date", out var dateProperty))
                                    {
                                        invoiceData.InvoiceDate = dateProperty.GetDateTime();
                                    }

                                    // Add the invoice to the Invoices list  
                                    odooOrderData.Invoices.Add(invoiceData);


                                }
                            }
                            else
                            {
                                // Handle the case when the response is null or not an array
                                Console.WriteLine("No invoices found or an error occurred.");
                            }


                        }

                        // Add the order data to the result list
                        orderList.Add(odooOrderData);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order data for Odoo ID {odooId}");
                    continue;  // Skip this order if there's an error
                }
            }

            return orderList;
        }

        public async Task<List<OdooOrderData>> GetConfirmedOrdersAsync(List<int> odooIds)
        {
            return await GetOrdersByStatusAsync(odooIds, "sale.order", "sale");
        }

        public async Task<List<OdooOrderData>> GetOrdersWithInvoicesAsync(List<int> odooIds)
        {
            return await GetOrdersWithInvoicesByStatusAsync(odooIds, "sale.order", "invoice_count");
        }

        public async Task<List<OdooOrderData>> GetCancelledOrdersAsync(List<int> odooIds)
        {
            return await GetOrdersByStatusAsync(odooIds, "sale.order", "cancelled");
        }

        public async Task<List<Tuple<int, string>>> GetOrderStatesAsync(List<int> odooIds)
        {
            var orderStates = new List<Tuple<int, string>>(); // List to store the results

            foreach (var odooId in odooIds)
            {
                try
                {
                    // Fetch the order details from Odoo
                    var searchResult = await CallMethodAsync(
                        "sale.order",
                        "search_read",
                        new object[] { new object[] { new object[] { "id", "=", odooId } } },
                        new { fields = new[] { "id", "state", "invoice_count", "name" } }
                    );

                    // If the result contains a valid order
                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        // Extract order status
                        var orderRecord = searchResult.Value[0];
                        var orderState = orderRecord.GetProperty("state").GetString();
                        var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();

                        // Skip orders that are in 'quotation' state
                        if (orderState == "draft" || orderState == "quotation")
                        {
                            continue; // Skip this iteration if state is 'quotation'
                        }

                        // Determine the state based on the conditions
                        string state = "unknown"; // Default state
                        if (orderState == "sale")
                        {
                            state = "sale"; // Confirmed sale order
                        }
                        else if (orderState == "cancelled")
                        {
                            state = "cancelled"; // Cancelled order
                        }
                        else if (invoiceCount > 0)
                        {
                            state = "invoiced"; // Order has invoices
                        }

                        // Add the result as a tuple (OdooId, State)
                        orderStates.Add(new Tuple<int, string>(odooId, state));
                    }
                    else
                    {
                        // In case no order data is found, mark as unknown
                        orderStates.Add(new Tuple<int, string>(odooId, "unknown"));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order state for Odoo ID {odooId}");
                    orderStates.Add(new Tuple<int, string>(odooId, "error")); // Handle error case
                }
            }

            return orderStates; // Return the list of tuples
        }


        //public async Task<List<Tuple<string, string>>> GetOrderStatesByOrderNamesAsync(List<string> orderNames)
        //{
        //    var orderStates = new List<Tuple<string, string>>(); // List to store the results

        //    foreach (var orderName in orderNames)
        //    {
        //        try
        //        {
        //            // Fetch the order details from Odoo based on orderName (order reference)
        //            var searchResult = await CallMethodAsync(
        //                "sale.order",
        //                "search_read",
        //                new object[] { new object[] { new object[] { "name", "=", orderName } } },
        //                new { fields = new[] { "id", "state", "invoice_count", "name" } }
        //            );

        //            // If the result contains a valid order
        //            if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
        //            {
        //                // Extract order status
        //                var orderRecord = searchResult.Value[0];
        //                var orderState = orderRecord.GetProperty("state").GetString();
        //                var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();

        //                // Skip orders that are in 'quotation' state
        //                if (orderState == "draft" || orderState == "quotation")
        //                {
        //                    continue; // Skip this iteration if state is 'quotation'
        //                }

        //                // Determine the state based on the conditions
        //                string state = "unknown"; // Default state
        //                if (orderState == "sale")
        //                {
        //                    state = "sale"; // Confirmed sale order
        //                }
        //                else if (orderState == "cancel")
        //                {
        //                    state = "cancelled"; // Cancelled order
        //                }
        //                if (invoiceCount > 0)
        //                {
        //                    state = "invoiced"; // Order has invoices
        //                }

        //                // Add the result as a tuple (orderName, State)
        //                orderStates.Add(new Tuple<string, string>(orderName, state));
        //            }
        //            else
        //            {
        //                // In case no order data is found, mark as unknown
        //                orderStates.Add(new Tuple<string, string>(orderName, "unknown"));
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, $"Error fetching order state for order name {orderName}");
        //            orderStates.Add(new Tuple<string, string>(orderName, "error")); // Handle error case
        //        }
        //    }

        //    return orderStates; // Return the list of tuples
        //}


        public async Task<List<MPOrderDTO>> GetOrdersByNumberAsync(List<string> orderNumbers)
        {
            var result = new List<MPOrderDTO>();

            // Guard: sanitize input
            var wantedNumbers = (orderNumbers ?? new List<string>())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .ToList();

            if (wantedNumbers.Count == 0)
                return result;

            // 1) Search orders by name IN list
            var orderIds = await CallMethodAsync<List<int>>(
                "sale.order",
                "search",
                new object[]
                {
                    new object[]
                    {
                        new object[] { "name", "in", wantedNumbers }
                    }
                }
            );

            if (orderIds == null || orderIds.Count == 0)
                return result;

            // 2) Read orders
            var fields = new[]
            {
                  "name", "state", "create_date", "commitment_date",
                  "partner_id", "partner_shipping_id", "order_line",
                  "note"
            };

            var ordersData = await CallMethodAsync<List<object>>(
                "sale.order",
                "read",
                new object[] { orderIds, fields }
            ).ConfigureAwait(false);

            if (ordersData == null || ordersData.Count == 0)
                return result;

            foreach (var raw in ordersData)
            {
                // Odoo returns dicts; cast to JObject for safe access
                var orderObj = raw as JObject;
                if (orderObj == null) continue;

                // Basic scalars
                var name = orderObj.TryGetString("name");
                var state = orderObj.TryGetString("state");
                if (state == "draft")
                    continue;
                var note = orderObj.TryGetString("note") ?? string.Empty;
                var createDateStr = orderObj.TryGetString("create_date");
                var commitDateStr = orderObj.TryGetString("commitment_date");

                var creationTime = TryParseOdooDateTime(createDateStr);
                var commitmentTime = TryParseOdooDateTime(commitDateStr);

                // partner_id: [id, display_name]
                var partnerArr = orderObj["partner_id"] as JArray;
                var partnerId = partnerArr != null && partnerArr.Count > 0 ? (int?)partnerArr[0] : null;
                var partnerName = partnerArr != null && partnerArr.Count > 1 ? (string)partnerArr[1] : string.Empty;

                // partner_shipping_id: [id, display_name]
                var shipArr = orderObj["partner_shipping_id"] as JArray;
                var shippingId = shipArr != null && shipArr.Count > 0 ? (int?)shipArr[0] : null;

                // order_line: [ids...]
                var lineIds = (orderObj["order_line"] as JArray)?
                    .Select(t => (int)t)
                    .ToList() ?? new List<int>();


                var dbOrder = _Context.tOrders
                    .Include(o => o.tOrderPositions)
                    .FirstOrDefault(o => o.sOrderNumber == name);

                var dto = new MPOrderDTO
                {
                    OrderNumber = name,
                    OdooOrderStatus = (OdooOrderStatus)Enum.Parse(typeof(OdooOrderStatus), state),

                    CustomerHint = partnerName,
                    InternalHint = note,
                    CreationTime = creationTime ?? DateTime.UtcNow, // fallback if your DTO requires non-null
                                                                    // ShippingTime = commitmentTime, // uncomment if your DTO has nullable DateTime?
                    Customer = partnerId.HasValue ? await GetCustomerFromOdooAsync(partnerId.Value).ConfigureAwait(false) : null,
                    Address = shippingId.HasValue ? await GetAddressFromOdooAsync(shippingId.Value).ConfigureAwait(false) : null,
                    Positions = lineIds.Count > 0 ? await GetOrderLinesFromOdooAsync(lineIds, dbOrder).ConfigureAwait(false) : new List<MPOrderPositionDTO>(),
                    EDIOrdersMessage = dbOrder?.OrdersEdiMessage, // if you have a field for EDI messages
                };

                // 3) Invoices by order number (Odoo's invoice_origin often stores the SO name)
                dto.Invoices = !string.IsNullOrEmpty(name)
                    ? await GetInvoicesByOrderIdAsync(name)
                    : new List<InvoiceDTO>();

                // 4) Shipments by order number
                dto.Shipments = !string.IsNullOrEmpty(name)
                    ? await GetShipmentsByOrderIdAsync(name)
                    : new List<ShipmentDTO>();



                result.Add(dto);
            }

            return result;
        }

        /* ---------- helpers ---------- */

        private static DateTime? TryParseOdooDateTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            // Odoo typically sends UTC-like strings: "2025-08-10 12:34:56"
            if (DateTime.TryParse(value, out var dt)) return dt;

            // Add more parsing strategies here if needed
            return null;
        }



        private async Task<MPCustomerDTO> GetCustomerFromOdooAsync(int customerId)
        {
            // Step 1: Read customer record with more fields
            var custData = await CallMethodAsync<List<dynamic>>(
                "res.partner",
                "read",
                new object[]
                {
            new int[] { customerId },
            new string[]
            {
                "name", "email", "phone", "mobile", "company_name", "vat",
                "street", "street2", "city", "zip", "country_id",
                "company_type", "lang", "website", "create_date"
            }
                }
            );

            if (custData.Count == 0)
                return null;

            var c = custData[0];
            var customerDto = new MPCustomerDTO
            {
                Name = c.name,
                Email = c.email,
                Phone = c.phone,
                Mobile = c.ContainsKey("mobile") ? c.mobile : null,
                CompanyName = c.ContainsKey("company_name") ? c.company_name : null,
                VatNumber = c.ContainsKey("vat") ? c.vat : null,
                Street = c.street,
                Street2 = c.ContainsKey("street2") ? c.street2 : null,
                City = c.city,
                ZipCode = c.zip,
                CompanyType = c.company_type,
                Language = c.lang,
                Website = c.ContainsKey("website") ? c.website : null,
            };

            // Step 2: If there's a country, fetch full details
            if (c.country_id != null && c.country_id is not bool) // exclude `false`
            {
                var countryArray = c.country_id as object[];
                if (countryArray != null && countryArray.Length > 0 && int.TryParse(countryArray[0]?.ToString(), out int countryId))
                {
                    var countryData = await CallMethodAsync<List<dynamic>>(
                        "res.country",
                        "read",
                        new object[]
                        {
                new int[] { countryId },
                new string[] { "name", "code", "currency_id" }
                        }
                    );

                    if (countryData != null && countryData.Count > 0)
                    {
                        var country = countryData[0];
                        customerDto.CountryName = country.name;
                        customerDto.CountryCode = country.code;

                        if (country.currency_id is object[] currencyArray && currencyArray.Length > 1)
                            customerDto.CurrencyName = currencyArray[1]?.ToString();
                    }
                }
            }


            return customerDto;
        }


        private async Task<MPCustomerAddressDto?> GetAddressFromOdooAsync(int? addressId)
        {
            if (!addressId.HasValue) return null;

            // Step 1: Get the address record
            var addrData = await CallMethodAsync<List<dynamic>>(
                "res.partner", "read",
                new object[] {
            new int[] { addressId.Value },
            new string[] { "street", "city", "zip", "country_id", "phone", "email" }
                }
            );

            if (addrData.Count == 0) return null;

            var a = addrData[0];
            var addressDto = new MPCustomerAddressDto
            {
                StreetAndHousenumber = a.street,
                City = a.city,
                ZipCode = a.zip,
                PhoneNumber = a.ContainsKey("phone") ? a.phone : null,
                EmailAddress = a.ContainsKey("email") ? a.email : null
            };

            // Step 2: If there's a country, fetch full details

            if (a.country_id is JArray countryArray && countryArray.Count >= 1)
            {
                int countryId = countryArray[0].Value<int>();

                var countryData = await CallMethodAsync<List<dynamic>>(
                    "res.country", "read",
                    new object[] { new int[] { countryId }, new string[] { "name", "code", "currency_id" } }
                );

                if (countryData != null && countryData.Count > 0)
                {
                    var c = countryData[0];
                    addressDto.Country = c.name;
                    addressDto.ZipCode = c.code;


                }
            }



            return addressDto;
        }


        private async Task<List<MPOrderPositionDTO>> GetOrderLinesFromOdooAsync(IEnumerable<int> lineIds, tOrder dbOrder)
        {
            var linesData = await CallMethodAsync<List<dynamic>>(
                "sale.order.line", "read",
                new object[]
                {
                    lineIds.ToArray(),
                    new string[] { "product_id", "name", "product_uom_qty", "price_unit", "tax_id", "sequence" }
                }
            );

            var positions = new List<MPOrderPositionDTO>();

            foreach (var l in linesData)
            {
                // Extract product name properly
                string productName = l.name;
                if (l.product_id is JArray productArray && productArray.Count > 1)
                    productName = productArray[1]?.ToString();

                // Safely get quantity
                double qty = 0;
                double parsedQty = 0;
                if (l.product_uom_qty != null && double.TryParse(l.product_uom_qty.ToString(), out parsedQty))
                    qty = parsedQty;

                // Price
                double priceWithTax = 0;
                double parsedPrice = 0;
                if (l.price_total != null && double.TryParse(l.price_total.ToString(), out parsedPrice))
                    priceWithTax = parsedPrice;

                double priceWithoutTax = 0;
                if (l.price_subtotal != null && double.TryParse(l.price_subtotal.ToString(), out parsedPrice))
                    priceWithoutTax = parsedPrice;

                double unitPrice = 0;
                if (l.price_unit != null && double.TryParse(l.price_unit.ToString(), out parsedPrice))
                    unitPrice = parsedPrice;

                // Tax amount
                double taxAmount = 0;
                if (l.price_tax != null && double.TryParse(l.price_tax.ToString(), out parsedPrice))
                    taxAmount = parsedPrice;

                // sequence
                int sequence = 0;
                int parsedSequence = 0;
                if (l.sequence != null && int.TryParse(l.sequence.ToString(), out parsedSequence))
                    sequence = parsedSequence;


                // Get VAT (Tax) information
                double vatRate = 0;
                // Make sure tax_id is valid
                if (l.tax_id != null)
                {
                    // Case 1: If tax_id is an array (it can be multiple tax entries)
                    if (l.tax_id is JArray taxArray && taxArray.Count > 0)
                    {
                        // Get the first tax ID from the taxArray
                        var taxId = taxArray[0];
                        if (taxId != null)
                        {
                            // Fetch the tax rate from the tax record
                            var taxData = await CallMethodAsync<List<dynamic>>(
                                "account.tax", "read",
                                new object[] { new object[] { taxId }, new string[] { "amount" } }
                            );

                            if (taxData.Count > 0)
                            {
                                vatRate = taxData[0].amount != null ? (double)taxData[0].amount : 0;
                            }
                        }
                    }
                    // Case 2: If tax_id is a single record (not an array)
                    else if (l.tax_id is JObject taxObject)
                    {
                        // Fetch the tax rate directly from the tax record (single tax record)
                        var taxId = taxObject["id"]?.ToString();
                        if (taxId != null)
                        {
                            var taxData = await CallMethodAsync<List<dynamic>>(
                                "account.tax", "read",
                                new object[] { new object[] { taxId }, new string[] { "amount" } }
                            );

                            if (taxData.Count > 0)
                            {
                                vatRate = taxData[0].amount != null ? (double)taxData[0].amount : 0;
                            }
                        }
                    }
                }
                

                var ediItemSection = dbOrder?.tOrderPositions
                    .FirstOrDefault(p => p.LineItemNumber == sequence.ToString())?.EdiItemSection;

                positions.Add(new MPOrderPositionDTO
                {
                    Name = productName,
                    Quantity = (int)qty,  // Convert double → int if DTO expects int
                    UnitPrice = unitPrice,
                    PriceWithTax = priceWithTax,
                    PriceWithoutTax = priceWithoutTax,
                    LineItemNumber = sequence.ToString(), // Convert sequence to string
                    EdiItemSection = ediItemSection,
                    TaxAmount = taxAmount,

                    MPTax = new MPTaxDto { Rate = vatRate } // Include VAT rate
                });
            }

            return positions;
        }

        public async Task<Dictionary<int, string>> GetInvoicesBase64Async(IEnumerable<int> invoiceIds)
        {
            // Ensure that there are invoice IDs to process
            var ids = invoiceIds?.Distinct().ToArray() ?? Array.Empty<int>();
            if (ids.Length == 0)
                throw new ArgumentException("No invoice IDs provided.");


            var args = new object[] { "account.account_invoices", 1 };
            var result = await CallMethodAsync(
                model: "ir.actions.report",
                method: "_render_qweb_pdf",
                args: args
            );


            //var resultBase64 = result?.ToString();
            //var pdfBytes = Convert.FromBase64String(resultBase64);
            //File.WriteAllBytes("invoice.pdf", pdfBytes); // Save to file


            // Log the raw result for debugging purposes
            Console.WriteLine($"Raw result: {result}");

            // Ensure result is not null and contains the expected format (array)
            if (result?.ValueKind == JsonValueKind.Array && result.HasValue)
            {
                var resultArray = result.Value.EnumerateArray().ToArray();
                if (resultArray.Length > 0)
                {
                    var first = resultArray[0];
                    if (first.ValueKind == JsonValueKind.String)
                    {
                        // Base64 string (common response format)
                        string base64Pdf = first.GetString();
                        return ids.ToDictionary(i => i, _ => base64Pdf);
                    }
                    else if (first.ValueKind == JsonValueKind.Array)
                    {
                        // Convert byte array to base64 if result is an array of bytes
                        var pdfBytes = first.EnumerateArray().Select(x => (byte)x.GetInt32()).ToArray();
                        string base64Pdf = Convert.ToBase64String(pdfBytes);
                        return ids.ToDictionary(i => i, _ => base64Pdf);
                    }
                }
            }

            // Throw an exception if the response is not in the expected format
            throw new InvalidOperationException("Unexpected response format while fetching invoices in base64.");
        }

        public async Task<string> GetOdooInvoiceNumberByOdooInvioceIdAsync(long invoiceId)
        {
            if (invoiceId <= 0)
                throw new ArgumentException("Invoice ID must be greater than zero.", nameof(invoiceId));

            // We only want the 'name' field (invoice number/name in Odoo)
            var fields = new[] { "name" };

            var records = await CallMethodAsync<List<Dictionary<string, object>>>(
                "account.move",
                "read",
                new object[] { new object[] { invoiceId }, fields }
            );

            if (records != null && records.Count > 0 && records[0].ContainsKey("name"))
            {
                return records[0]["name"]?.ToString();
            }

            return null; // No invoice found
        }





        private async Task<JsonDocument> CallJsonRpcAsync(object rpcPayload)
        {
            // Serialize the payload into a JSON string
            var json = JsonSerializer.Serialize(rpcPayload);

            // Create a new HTTP request for the Odoo JSON-RPC endpoint
            using var req = new HttpRequestMessage(HttpMethod.Post, _rpcUrl)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            // Attach session cookie if available
            if (!string.IsNullOrEmpty(_sessionCookie))
                req.Headers.Add("Cookie", _sessionCookie);

            try
            {
                // Send the request to Odoo
                var response = await _httpClient.SendAsync(req);

                // Ensure we get a successful status code
                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Odoo JSON-RPC error: {response.StatusCode}. Response: {errorResponse}");
                    throw new InvalidOperationException($"Odoo JSON-RPC error: {response.StatusCode}. Response: {errorResponse}");
                }

                // Read the response content as a string
                var responseBody = await response.Content.ReadAsStringAsync();

                // Log the full response for debugging purposes
                _logger.LogDebug($"Odoo Response: {responseBody}");

                // Parse the response body into a JsonDocument for easier access
                var jsonDoc = JsonDocument.Parse(responseBody);

                // Check if the response contains an error field
                if (jsonDoc.RootElement.TryGetProperty("error", out var error))
                {
                    // Log the error message from Odoo
                    var errorMessage = error.GetProperty("message").GetString();
                    var errorDetails = error.GetProperty("data").ToString();  // Capture additional error details if available

                    // Log the full error details for further analysis
                    _logger.LogError($"Odoo JSON-RPC error: {errorMessage}. Details: {errorDetails}");

                    // Check if the error is related to access denied (common issue with Odoo security)
                    if (errorMessage.Contains("Access Denied"))
                    {
                        _logger.LogError($"Access Denied: Ensure that the user has the correct permissions.");
                        // Provide a clear recommendation
                        throw new InvalidOperationException($"Access Denied: Ensure that the user has the correct permissions to access the requested resource. Error Details: {errorDetails}");
                    }

                    // Handle other types of errors
                    throw new InvalidOperationException($"Odoo JSON-RPC error: {errorMessage}. Details: {errorDetails}");
                }

                // Return the parsed JSON response
                return jsonDoc;
            }
            catch (HttpRequestException httpEx)
            {
                // Handle network-related errors
                _logger.LogError(httpEx, "❌ HttpRequestException occurred while communicating with Odoo.");
                throw new InvalidOperationException("HttpRequestException occurred while communicating with Odoo.", httpEx);
            }
            catch (Exception ex) when (ex is not InvalidOperationException)
            {
                // Handle other unexpected errors
                _logger.LogError(ex, "❌ An unexpected error occurred while calling Odoo JSON-RPC.");
                throw new InvalidOperationException("An unexpected error occurred while calling Odoo JSON-RPC.", ex);
            }
        }










        // Invoices
        public async Task<List<InvoiceDTO>> GetInvoicesByOrderIdAsync(string orderName)
        {
            var result = new List<InvoiceDTO>();
            if (string.IsNullOrWhiteSpace(orderName)) return result;

            var invoiceIds = await CallMethodAsync<List<int>>(
                "account.move", "search",
                new object[] { new object[] { new object[] { "invoice_origin", "=", orderName } } }
            );

            if (invoiceIds == null || invoiceIds.Count == 0) return result;

            var rows = await CallMethodAsync<List<object>>(
                "account.move", "read",
                new object[] { invoiceIds, new[]
                {
                    "name",
                    "invoice_date",
                    "invoice_date_due",
                    "state",
                    "currency_id",
                    "amount_untaxed_signed",
                    "amount_tax_signed",
                    "amount_total_signed"
                }
                }
            );

            if (rows == null) return result;

            foreach (var row in rows)
            {
                if (row is not JObject o) continue;

                // currency_id: [id, name]
                var currencyArr = o["currency_id"] as JArray;
                var currencyName = currencyArr != null && currencyArr.Count > 1 ? (string)currencyArr[1] : null;
                var invoiceStatus = MapInvoiceStatus(o.Value<string>("state"));

                result.Add(new InvoiceDTO
                {
                    InvoiceNumber = o.Value<string>("name"),
                    InvoiceDate = ParseOdooDateNonNull(o.Value<string>("invoice_date")),
                    DueDate = ParseOdooDateNonNull(o.Value<string>("invoice_date_due")),
                    Status = invoiceStatus,
                    TotalAmountWithTax = ToDecimal(o["amount_total_signed"]),
                    TotalAmountWithoutTax = ToDecimal(o["amount_untaxed_signed"]),
                    TaxAmount = ToDecimal(o["amount_tax_signed"]),
                    Currency = currencyName,
                });
            }

            return result;
        }

        // Shipments
        public async Task<List<ShipmentDTO>> GetShipmentsByOrderIdAsync(string orderName)
        {
            var result = new List<ShipmentDTO>();
            if (string.IsNullOrWhiteSpace(orderName)) return result;


            var pickingIds = await CallMethodAsync<List<int>>(
                "stock.picking", "search",
                new object[] { new object[] { new object[] { "origin", "=", orderName } } }
            );

            if (pickingIds == null || pickingIds.Count == 0) return result;

            // 2) Read shipment details, including tracking reference and other necessary fields
            var rows = await CallMethodAsync<List<object>>(
                "stock.picking", "read",
                new object[] { pickingIds, new[] { "name", "scheduled_date", "state", "partner_id", "carrier_tracking_ref", "carrier_id" } }
            );

            if (rows == null) return result;

            // 3) Loop through the rows and map them to ShipmentDTO
            foreach (var row in rows)
            {
                if (row is not JObject o) continue;

                string deliveryAddress = null;

                // partner_id: [id, name] -> Extract delivery address info
                var partnerArr = o["partner_id"] as JArray;
                if (partnerArr != null && partnerArr.Count > 0)
                {
                    int partnerId = partnerArr[0]?.Value<int>() ?? 0;
                    if (partnerId > 0)
                    {
                        // Read full address details from res.partner
                        var partnerData = await CallMethodAsync<List<dynamic>>(
                            "res.partner", "read",
                            new object[] { new int[] { partnerId }, new string[] { "street", "street2", "city", "zip", "country_id", } }
                        );

                        if (partnerData != null && partnerData.Count > 0)
                        {
                            var p = partnerData[0];

                            string countryName = null;
                            if (p.country_id is JArray countryArray && countryArray.Count > 1)
                                countryName = countryArray[1]?.ToString();

                            // Combine address parts
                            deliveryAddress = string.Join(", ", new[] {
                        p.street?.ToString(),
                        p.street2?.ToString(),
                        p.city?.ToString(),
                        p.zip?.ToString(),
                        countryName
                    }.Where(s => !string.IsNullOrWhiteSpace(s)));
                        }
                    }
                }

                var carrierArr = o["carrier_id"] as JArray;
                var carrierId = carrierArr != null && carrierArr.Count > 0 ? (int?)carrierArr[0] : null;
                var carrierName = carrierArr != null && carrierArr.Count > 1 ? (string)carrierArr[1] : null;

                // 4) Map shipment status to ShipmentStatus enum
                var shipmentStatus = MapShipmentStatus(o.Value<string>("state"));

                // 5) Extract the tracking reference (carrier_tracking_ref)
                string trackingReference = o.Value<string>("carrier_tracking_ref");

                // 6) Create the ShipmentDTO and add it to the result list
                result.Add(new ShipmentDTO
                {
                    ShipmentNumber = o.Value<string>("name"),
                    ScheduledDate = ParseOdooDateNonNull(o.Value<string>("scheduled_date")),
                    Status = shipmentStatus,
                    DeliveryAddress = deliveryAddress,       // Delivery address field
                    TrackingReference = trackingReference,     // Add tracking reference
                    NVE_SSCC = trackingReference, // Assuming NVE_SSCC is the same as tracking reference
                    Carrier = new CarrierDto
                    {
                        Name = carrierName
                    }

                });
            }

            return result;
        }




        private ShipmentStatus MapShipmentStatus(string state)
        {
            return state switch
            {
                "draft" => ShipmentStatus.Draft,
                "waiting" => ShipmentStatus.Waiting,
                "assigned" => ShipmentStatus.Assigned,
                "done" => ShipmentStatus.Done,
                "cancel" => ShipmentStatus.Canceled,
                _ => throw new ArgumentOutOfRangeException($"Unknown shipment state: {state}")
            };
        }


        private InvoiceStatus MapInvoiceStatus(string state)
        {
            return state switch
            {
                "draft" => InvoiceStatus.Draft,
                "open" => InvoiceStatus.Open,
                "paid" => InvoiceStatus.Paid,
                "cancel" => InvoiceStatus.Canceled,
                "posted" => InvoiceStatus.Posted,
                "unposted" => InvoiceStatus.Unposted,
                _ => throw new ArgumentOutOfRangeException($"Unknown invoice state: {state}")
            };
        }






        /* -------- helpers -------- */

        // Your DTOs use non-nullable DateTime; choose a sensible fallback.
        // If you prefer nullables, change DTO fields to DateTime? and use TryParseOdooDate.
        private static DateTime ParseOdooDateNonNull(string value)
        {
            // Odoo: "YYYY-MM-DD" or "YYYY-MM-DD HH:mm:ss"
            if (!string.IsNullOrWhiteSpace(value) && DateTime.TryParse(value, out var dt))
                return dt;

            // Fallback to DateTime.MinValue (or DateTime.UtcNow if you prefer)
            return DateTime.MinValue;
        }

        private static decimal ToDecimal(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined) return 0m;

            // Numeric tokens
            if (token.Type == JTokenType.Integer) return Convert.ToDecimal((long)token);
            if (token.Type == JTokenType.Float) return Convert.ToDecimal((double)token);

            // Strings
            var s = token.ToString();
            return decimal.TryParse(s, out var d) ? d : 0m;
        }

        private int ConvertOdooStateToInt(string state)
        {
            // Map Odoo order states to your enum int values
            return state switch
            {
                "sale" => 1,
                "done" => 2,
                "cancel" => 3,
                _ => 0
            };
        }


        public async Task<List<OrderStateDto>> GetOrderStatesByOrderNamesAsync(List<string> orderNames)
        {
            var orderStates = new List<OrderStateDto>(); // List to store the results

            foreach (var orderName in orderNames)
            {
                try
                {
                    // Fetch the order details from Odoo based on orderName (order reference)
                    var searchResult = await CallMethodAsync(
                        "sale.order",
                        "search_read",
                        new object[] { new object[] { new object[] { "name", "=", orderName } } },
                        new { fields = new[] { "id", "state", "invoice_count", "name" } }
                    );

                    // If the result contains a valid order
                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        // Extract order status
                        var orderRecord = searchResult.Value[0];
                        var orderState = orderRecord.GetProperty("state").GetString();
                        var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();

                        // Skip orders that are in 'quotation' state
                        if (orderState == "draft" || orderState == "quotation")
                        {
                            continue; // Skip this iteration if state is 'quotation'
                        }

                        // Determine the state based on the conditions
                        string state = "unknown"; // Default state
                        if (orderState == "sale")
                        {
                            state = "sale"; // Confirmed sale order
                        }
                        else if (orderState == "cancel")
                        {
                            state = "cancelled"; // Cancelled order
                        }
                        if (invoiceCount > 0)
                        {
                            state = "invoiced"; // Order has invoices
                        }

                        // Add the result as a DTO (OrderName, State)
                        orderStates.Add(new OrderStateDto { OrderNumber = orderName, State = state });
                    }
                    else
                    {
                        // In case no order data is found, mark as unknown
                        orderStates.Add(new OrderStateDto { OrderNumber = orderName, State = "unknown" });
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order state for order name {orderName}");
                    orderStates.Add(new OrderStateDto { OrderNumber = orderName, State = "error" }); // Handle error case
                }
            }

            return orderStates; // Return the list of OrderStateDto
        }


        private async Task<List<OdooOrderData>> GetOrdersByStatusAsync(List<int> odooIds, string modelName, string status)
        {
            var orderList = new List<OdooOrderData>();

            foreach (var odooId in odooIds)
            {
                try
                {
                    var searchResult = await CallMethodAsync(
                        modelName,
                        "search_read",
                        new object[] { new object[] { new object[] { "id", "=", odooId } } },
                        new { fields = new[] { "id", "name", "state", "invoice_count", "partner_id", "order_line" } }
                    );

                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        var orderRecord = searchResult.Value[0];
                        var orderStatus = orderRecord.GetProperty("state").GetString();
                        if (orderStatus == status)
                        {
                            var orderName = orderRecord.GetProperty("name").GetString();

                            var odooOrderData = new OdooOrderData
                            {
                                OdooId = odooId,
                                OrderName = orderName,
                                OrderStatus = orderStatus,
                                InvoiceCreated = false, // Set initially, will be updated later for orders with invoices
                                Invoices = new List<OdooInvoiceData>()
                            };

                            // Add the order data to the result list
                            orderList.Add(odooOrderData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order data for Odoo ID {odooId}");
                    continue;
                }
            }

            return orderList;
        }

        private async Task<List<OdooOrderData>> GetOrdersWithInvoicesByStatusAsync(List<int> odooIds, string modelName, string statusField)
        {
            var orderList = new List<OdooOrderData>();

            foreach (var odooId in odooIds)
            {
                try
                {
                    var searchResult = await CallMethodAsync(
                        modelName,
                        "search_read",
                        new object[] { new object[] { new object[] { "id", "=", odooId } } },
                        new { fields = new[] { "id", "name", "state", "invoice_count", "partner_id", "order_line" } }
                    );

                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        var orderRecord = searchResult.Value[0];
                        var orderStatus = orderRecord.GetProperty("state").GetString();
                        var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();
                        var orderName = orderRecord.GetProperty("name").GetString();

                        var odooOrderData = new OdooOrderData
                        {
                            OdooId = odooId,
                            OrderName = orderName,
                            OrderStatus = orderStatus,
                            InvoiceCreated = invoiceCount > 0,  // Set based on invoice count
                            Invoices = new List<OdooInvoiceData>()
                        };

                        // If invoices exist, fetch them
                        if (invoiceCount > 0)
                        {
                            var invoicesResponse = await CallMethodAsync(
                                "account.move",
                                "search_read",
                                new object[] { new object[] { new object[] { "invoice_origin", "=", odooOrderData.OrderName } } },
                                new { fields = new[] { "id", "state", "partner_id", "amount_total", "payment_state" }, limit = 1 }
                            );

                            if (invoicesResponse.HasValue)
                            {
                                foreach (var invoice in invoicesResponse.Value.EnumerateArray())
                                {
                                    var invoiceData = new OdooInvoiceData();

                                    if (invoice.TryGetProperty("id", out var idProperty))
                                    {
                                        invoiceData.InvoiceId = idProperty.GetInt32();
                                    }

                                    if (invoice.TryGetProperty("state", out var stateProperty))
                                    {
                                        invoiceData.InvoiceStatus = stateProperty.GetString();
                                    }

                                    if (invoice.TryGetProperty("amount_total", out var amountProperty))
                                    {
                                        invoiceData.AmountTotal = amountProperty.GetDecimal();
                                    }

                                    if (invoice.TryGetProperty("invoice_date", out var dateProperty))
                                    {
                                        invoiceData.InvoiceDate = dateProperty.GetDateTime();
                                    }

                                    odooOrderData.Invoices.Add(invoiceData);
                                }
                            }
                        }

                        // Add the order data to the result list
                        orderList.Add(odooOrderData);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order data for Odoo ID {odooId}");
                    continue;
                }
            }

            return orderList;
        }

        public async Task<List<OrderInvoiceDto>> GetOrderAndInvoiceDataByOrderNumberAsync(List<string> orderNumbers)
        {
            var orderInvoiceDtos = new List<OrderInvoiceDto>(); // List to store the results

            foreach (var orderNumber in orderNumbers)
            {
                try
                {
                    // Fetch the order details from Odoo based on order number (name)
                    var searchResult = await CallMethodAsync(
                        "sale.order",
                        "search_read",
                        new object[] { new object[] { new object[] { "name", "=", orderNumber } } },
                        new { fields = new[] { "id", "state", "invoice_count", "name" } }
                    );

                    // Check if the search result is valid
                    if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array && searchResult.Value.GetArrayLength() > 0)
                    {
                        var orderRecord = searchResult.Value[0];
                        var orderState = orderRecord.GetProperty("state").GetString();
                        var invoiceCount = orderRecord.GetProperty("invoice_count").GetInt32();
                        var orderName = orderRecord.GetProperty("name").GetString();

                        // Create OrderInvoiceDto for this order
                        var orderInvoiceDto = new OrderInvoiceDto(orderName, orderState, invoiceCount);

                        // Fetch invoices related to this order
                        var invoicesResponse = await CallMethodAsync(
                            "account.move",
                            "search_read",
                            new object[] { new object[] { new object[] { "invoice_origin", "=", orderName } } },
                            new { fields = new[] { "id", "state", "name", "amount_total", "invoice_date" } } // Added "name" (invoice number)
                        );

                        // Ensure invoicesResponse is not null and contains valid data
                        if (invoicesResponse.HasValue && invoicesResponse.Value.ValueKind == JsonValueKind.Array && invoicesResponse.Value.GetArrayLength() > 0)
                        {
                            foreach (var invoice in invoicesResponse.Value.EnumerateArray())
                            {
                                // Safe extraction of properties
                                var invoiceId = invoice.TryGetProperty("id", out var invoiceIdProperty) ? invoiceIdProperty.GetInt32() : 0;
                                var invoiceStatus = invoice.TryGetProperty("state", out var invoiceStatusProperty) ? invoiceStatusProperty.GetString() : "unknown";
                                var invoiceNumber = invoice.TryGetProperty("name", out var invoiceNumberProperty) ? invoiceNumberProperty.GetString() : "unknown";
                                var amountTotal = invoice.TryGetProperty("amount_total", out var amountTotalProperty) ? amountTotalProperty.GetDecimal() : 0;
                                var invoiceDate = invoice.TryGetProperty("invoice_date", out var invoiceDateProperty) ? invoiceDateProperty.GetDateTime() : DateTime.MinValue;

                                // Add invoice to the orderInvoiceDto
                                var invoiceDto = new InvoiceDto(invoiceId, invoiceStatus, invoiceNumber, amountTotal, invoiceDate);
                                orderInvoiceDto.Invoices.Add(invoiceDto);
                            }
                        }

                        // Add the orderInvoiceDto to the result list
                        orderInvoiceDtos.Add(orderInvoiceDto);
                    }
                    else
                    {
                        // If no order is found, mark as unknown
                        orderInvoiceDtos.Add(new OrderInvoiceDto(orderNumber, "unknown", 0));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error fetching order and invoice data for order number {orderNumber}");
                    orderInvoiceDtos.Add(new OrderInvoiceDto(orderNumber, "error", 0)); // Handle error case
                }
            }

            return orderInvoiceDtos; // Return the list of DTOs
        }



        // Odoo Order Data object (customizable based on your needs)
        public class OdooOrderData
        {
            public int OdooId { get; set; }
            public string OrderName { get; set; }  // The order's name (e.g., order number)
            public string OrderStatus { get; set; }  // The order's status (e.g., 'draft', 'sale', 'done')
            public bool InvoiceCreated { get; set; }  // Whether an invoice has been created for the order
            public string CustomerName { get; set; }  // The customer's name
            public List<OdooInvoiceData> Invoices { get; set; }  // List of invoices associated with the order
        }

        // Odoo Invoice Data object (customizable based on your needs)
        public class OdooInvoiceData
        {
            public int InvoiceId { get; set; }
            public string InvoiceStatus { get; set; }  // The invoice's status (e.g., 'draft', 'posted', etc.)
            public decimal AmountTotal { get; set; }  // The total amount of the invoice
            public DateTime InvoiceDate { get; set; }  // The invoice creation date
        }



        public async Task SyncProductsFromOdooAsync(CancellationToken stoppingToken)
        {
            var odooAccount = new OdooAccounts
            {
                DataBaseName = _odooDb,
                URL = _url,
                UserName = _odooUsername,
                Password = _odooPassword
            };

            try
            {

                //bool authenticated = await AuthenticateAsync();
                //if (!authenticated)
                //{
                //    _logger.LogWarning("Odoo authentication failed.");
                //    return;
                //}

                //if (odooAccount.SyncProducts != true)
                //    return;

                _logger.LogInformation("🔄 Starting Odoo product sync...");

                // ✅ CATEGORY SYNC
                var odooCategories = await CallMethodAsync("product.category", "search_read", new object[]
                {
                            new object[] { },
                            new string[] { "id", "name", "parent_id" }
                });

                var existingCategoryOdooIds = await _categories.GetAllOdooCategoryIdsAsync();
                var newCategories = new List<CategoryDto>();

                if (odooCategories.HasValue)
                {
                    foreach (var item in odooCategories.Value.EnumerateArray())
                    {
                        int odooId = item.GetProperty("id").GetInt32();
                        if (!existingCategoryOdooIds.Contains(odooId))
                        {
                            var category = new CategoryDto
                            {
                                OdooId = odooId,
                                Name = item.GetProperty("name").GetString() ?? "",
                                UpperCategoryId = item.TryGetProperty("parent_id", out var parent)
                                                && parent.ValueKind == JsonValueKind.Array
                                                && parent.GetArrayLength() > 0
                                                    ? (await _categories.GetCategoryIdByOdooReferenceAsync(parent[0].GetInt32()) ?? null)
                                                    : null
                            };
                            newCategories.Add(category);
                        }
                    }
                }

                foreach (var category in newCategories)
                    await _categories.CreateCategoryAsync(category);

                // ✅ PRODUCT SYNC in BATCHES
                const int batchSize = 100;
                int offset = 0;

                while (true)
                {
                    if (stoppingToken.IsCancellationRequested)
                        break;

                    var templateResult = await CallMethodAsync("product.template", "search_read", new object[]
                    {
                        new object[] {},  // domain filter (empty array means no filter)
                        new Dictionary<string, object>
                        {
                            { "fields", new string[] { "id", "name", "default_code", "barcode", "list_price", "standard_price", "product_variant_ids" } },
                            { "offset", offset },
                            { "limit", batchSize }
                        }
                    });


                    if (!templateResult.HasValue || !templateResult.Value.EnumerateArray().Any())
                        break;

                    var templateBatch = templateResult.Value.EnumerateArray().ToList();
                    offset += batchSize;

                    offset += batchSize;

                    var allVariantIds = new List<int>();
                    var templateMap = new Dictionary<int, JsonElement>();

                    foreach (var template in templateBatch)
                    {
                        int id = template.GetProperty("id").GetInt32();
                        templateMap[id] = template;

                        if (template.TryGetProperty("product_variant_ids", out var variantIds))
                        {
                            foreach (var idElem in variantIds.EnumerateArray())
                                allVariantIds.Add(idElem.GetInt32());
                        }
                    }

                    // 🔄 Fetch variants
                    var variantList = new List<JsonElement>();
                    if (allVariantIds.Any())
                    {
                        var variantResult = await CallMethodAsync("product.product", "read", new object[]
                        {
                    allVariantIds.ToArray(),
                    new string[] { "id", "name", "default_code", "barcode", "product_template_attribute_value_ids", "product_tmpl_id", "lst_price", "qty_available" }
                        });

                        if (variantResult.HasValue)
                            variantList = variantResult.Value.EnumerateArray().ToList();
                    }

                    // 🔄 Collect attribute value IDs
                    var attributeValueIds = new HashSet<int>();
                    foreach (var variant in variantList)
                    {
                        if (variant.TryGetProperty("product_template_attribute_value_ids", out var attrs))
                        {
                            foreach (var attr in attrs.EnumerateArray())
                            {
                                if (attr.ValueKind == JsonValueKind.Number)
                                    attributeValueIds.Add(attr.GetInt32());
                            }
                        }
                    }

                    // 🔄 Fetch attribute values
                    var attributeMap = new Dictionary<int, (string Attribute, string Value)>();
                    if (attributeValueIds.Any())
                    {
                        var attrResult = await CallMethodAsync("product.template.attribute.value", "read", new object[]
                        {
                    attributeValueIds.ToArray(),
                    new string[] { "id", "name", "attribute_id" }
                        });

                        if (attrResult.HasValue)
                        {
                            foreach (var attr in attrResult.Value.EnumerateArray())
                            {
                                var id = attr.GetProperty("id").GetInt32();
                                var value = attr.GetProperty("name").GetString() ?? "";
                                var attributeName = attr.TryGetProperty("attribute_id", out var attrId)
                                    && attrId.ValueKind == JsonValueKind.Array && attrId.GetArrayLength() == 2
                                        ? attrId[1].GetString() ?? ""
                                        : "";

                                attributeMap[id] = (attributeName, value);
                            }
                        }
                    }

                    // ✅ Build and Save Products
                    foreach (var template in templateMap.Values)
                    {
                        int templateId = template.GetProperty("id").GetInt32();
                        string name = template.GetProperty("name").GetString() ?? "";
                        string sku = template.TryGetProperty("default_code", out var skuProp)
                                        && skuProp.ValueKind == JsonValueKind.String
                                        ? skuProp.GetString()
                                        : "";
                        string barcode = template.TryGetProperty("barcode", out var barcodeProp)
                                        && barcodeProp.ValueKind == JsonValueKind.String
                                        ? barcodeProp.GetString()
                                        : "";
                        double price = template.TryGetProperty("list_price", out var priceProp) && priceProp.ValueKind == JsonValueKind.Number
                                        ? priceProp.GetDouble()
                                        : 0;

                        var product = new ProductDTO
                        {
                            OdooId = templateId,
                            Name = name,
                            Sku = sku,
                            GTIN = barcode,
                            NetPrice = price,
                            Variants = new List<VariantDto>()
                        };

                        foreach (var variant in variantList)
                        {
                            if (variant.GetProperty("product_tmpl_id")[0].GetInt32() != templateId)
                                continue;

                            var attrDict = new Dictionary<string, string>();
                            var attrItems = new ObservableCollection<AttributeItem>();

                            if (variant.TryGetProperty("product_template_attribute_value_ids", out var attrArray))
                            {
                                foreach (var attrVal in attrArray.EnumerateArray())
                                {
                                    if (attrVal.ValueKind == JsonValueKind.Number)
                                    {
                                        var attrId = attrVal.GetInt32();
                                        if (attributeMap.TryGetValue(attrId, out var attr))
                                        {
                                            attrDict[attr.Attribute] = attr.Value;
                                            attrItems.Add(new AttributeItem { Key = attr.Attribute, Value = attr.Value });
                                        }
                                    }
                                }
                            }

                            var variantDto = new VariantDto
                            {
                                Name = variant.GetProperty("name").GetString() ?? "",
                                Sku = variant.TryGetProperty("default_code", out var vsku)
                                    && vsku.ValueKind == JsonValueKind.String
                                        ? vsku.GetString()
                                        : "",
                                Barcode = variant.TryGetProperty("barcode", out var vbc)
                                    && vbc.ValueKind == JsonValueKind.String
                                        ? vbc.GetString()
                                        : "",
                                NetPrice = variant.TryGetProperty("lst_price", out var vprice) && vprice.ValueKind == JsonValueKind.Number
                                    ? (decimal)vprice.GetDouble()
                                    : 0,
                                Quantity = variant.TryGetProperty("qty_available", out var qty) && qty.ValueKind == JsonValueKind.Number
                                    ? (int)qty.GetDouble()
                                    : 0,
                                Attributes = attrDict,
                                VariantsAttributes = attrItems
                            };

                            product.Variants.Add(variantDto);
                        }

                        // ✅ Save to local DB if not exists
                        if (!await _productService.ProductExistsBySKUAsync(product.Sku))
                        {
                            if (product.SupplierId == 0 || product.SupplierId == null)
                                product.SupplierId = await GetOrCreateSupplierAsync("OdooSupplier");

                            if (product.CategoryId == 0 || product.CategoryId == null)
                                product.CategoryId = await GetOrCreateCategoryAsync("OdooCategory");

                            await _productService.CreateProductwithoutOdooAsync(product);
                        }
                    }

                    _logger.LogInformation("✅ Synced batch: {offset}-{end}", offset - batchSize, offset - 1);
                }

                _logger.LogInformation("🎉 Odoo product sync completed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during Odoo product sync.");
            }
        }

        // ✅ Get or create Supplier
        private async Task<int> GetOrCreateSupplierAsync(string supplierName)
        {

            var existingSupplier = await _supplierServices.GetByNameAsync(supplierName);
            if (existingSupplier != null)
            {
                _logger.LogInformation("✅ Supplier {Name} exists, ID: {Id}", supplierName, existingSupplier.Id);
                return existingSupplier.Id;
            }

            var supplier = new SupplierDTO { Name = supplierName };
            //var request = new StringContent(JsonSerializer.Serialize(supplier), Encoding.UTF8, "application/json");
            //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooSupplier/create", request);
            var response = await _supplierServices.CreateAsync(supplier); // Use the service to create supplier
            if (response > 0)
            {
                //var json = await response.Content.ReadAsStringAsync();
                //var created = JsonSerializer.Deserialize<SupplierDTO>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation("✅ Supplier {Name} created with ID: {Id}", supplierName, response);
                return response;
            }
            else
            {
                //var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("❌ Failed to create supplier {Name}. Error: {Error}", supplierName, "");
                return 0; // fallback: you may handle it differently
            }
        }

        // ✅ Get or create Category 
        private async Task<int> GetOrCreateCategoryAsync(string categoryName)
        {

            var existingCategory = await _categories.GetByNameAsync(categoryName);
            if (existingCategory != null)
            {
                _logger.LogInformation("✅ Category {Name} exists, ID: {Id}", categoryName, existingCategory.ProductCategoryId);
                return existingCategory.ProductCategoryId;
            }

            var category = new CategoryDto { Name = categoryName };
            //var request = new StringContent(JsonSerializer.Serialize(category), Encoding.UTF8, "application/json");
            //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooCategory/create", request);
            var response = await _categories.CreateCategoryAsync(category); // Use the service to create category
            if (response > 0)
            {
                //var json = await response.Content.ReadAsStringAsync();
                //var created = JsonSerializer.Deserialize<CategoryDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation("✅ Category {Name} created with ID: {Id}", categoryName, response);
                return response;
            }
            else
            {
                //var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("❌ Failed to create category {Name}. Error: {Error}", categoryName, "");
                return 0; // fallback: you may handle it differently
            }
        }


        public async Task<List<int>> GetInvoiceIdsAsync(DateTime fromDate)
        {
            await LoginAsync();
            if (Uid <= 0)
            {
                Console.WriteLine("You need to log in first!");
                return null;
            }

            Console.WriteLine($"Fetching invoice IDs from Odoo starting {fromDate:yyyy-MM-dd}...");

            try
            {
                // Filter: Only posted customer invoices from 'fromDate' to today
                var domain = new object[]
                {
                    new object[] { "invoice_date", ">=", fromDate.ToString("yyyy-MM-dd") },
                    new object[] { "invoice_date", "<=", DateTime.Now.ToString("yyyy-MM-dd") }
                };

                var ids = await CallMethodAsync<List<int>>(
                    "account.move",   // Odoo model
                    "search",         // Odoo method
                    new object[] { domain }
                );

                Console.WriteLine($"✓ Retrieved {ids.Count} invoice IDs.");
                return ids;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error fetching invoice IDs: {ex.Message}");
                return null;
            }
        }




        public async Task<T> CallMethodAsync<T>(string model, string method, object[] args)
        {
            // Prepare the payload for Odoo JSON-RPC
            var payload = new
            {
                jsonrpc = "2.0",
                method = "call",
                @params = new
                {
                    service = "object",
                    method = "execute_kw",
                    args = new object[]
                    {
                _odooDb,       // Your Odoo DB name
                Uid,      // Logged in user's UID
                _odooPassword, // User's password
                model,                // Odoo model name
                method,               // Odoo method name
                args                  // Method arguments
                    }
                },
                id = Guid.NewGuid().ToString()
            };

            using var httpClient = new HttpClient();

            var content = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                "application/json"
            );
            var _Jsonurl = $"{_url}/jsonrpc"; // Ensure _odooUrl is set to your Odoo instance URL
            var response = await httpClient.PostAsync(_Jsonurl, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var rpcResponse = JsonConvert.DeserializeObject<OdooRpcResponse<T>>(json);

            if (rpcResponse.Error != null)
            {
                throw new Exception($"Odoo Error: {rpcResponse.Error.Message}");
            }

            return rpcResponse.Result;
        }

        // Helper class to deserialize JSON-RPC responses
        public class OdooRpcResponse<T>
        {
            [JsonProperty("result")]
            public T Result { get; set; }

            [JsonProperty("error")]
            public OdooRpcError Error { get; set; }
        }

        public class OdooRpcError
        {
            [JsonProperty("code")]
            public int Code { get; set; }

            [JsonProperty("message")]
            public string Message { get; set; }

            [JsonProperty("data")]
            public object Data { get; set; }
        }




        public async Task<int?> CreateAndPostInvoiceForOrderAsync(int orderId, int customerId, List<InvoiceLineDto> orderLines)
        {

            string originRef = orderId.ToString();

            // 1. Check for existing invoice
            var existingInvoices = await CallMethodAsync(
                "account.move",
                "search_read",
                new object[]
                {
                    new object[]
                    {
                        new object[] { "invoice_origin", "=", originRef }
                    }
                },
                new { fields = new[] { "id" }, limit = 1 }
            );

            if (existingInvoices.HasValue && existingInvoices.Value.GetArrayLength() > 0)
            {
                int existingId = existingInvoices.Value[0].GetProperty("id").GetInt32();
                Console.WriteLine($"ℹ️ Invoice already exists for order {orderId} → ID = {existingId}");
                return existingId;
            }

            // 2. Prepare invoice line entries
            var lineEntries = new List<object>();
            foreach (var line in orderLines)
            {
                lineEntries.Add(new object[]
                {
            0, 0, new Dictionary<string, object>
            {
                ["name"] = line.Description,
                ["quantity"] = line.Quantity,
                ["price_unit"] = line.UnitPrice,
                ["account_id"] = line.AccountId, // Must be income account
                ["product_id"] = line.ProductId > 0 ? line.ProductId : null
            }
                });
            }

            // 3. Create invoice
            var invoiceValues = new Dictionary<string, object>
            {
                ["move_type"] = "out_invoice",
                ["partner_id"] = customerId,
                ["invoice_origin"] = originRef,
                ["invoice_date"] = DateTime.Today.ToString("yyyy-MM-dd"),
                ["invoice_line_ids"] = lineEntries.ToArray()
            };

            var invoiceId = await CreateRecordAsync("account.move", invoiceValues);
            if (invoiceId == null || invoiceId == 0)
            {
                Console.WriteLine($"❌ Failed to create invoice for order {orderId}");
                return null;
            }

            Console.WriteLine($"✅ Invoice {invoiceId} created for order {orderId}");

            // 4. Post the invoice
            await CallMethodAsync("account.move", "action_post", new object[] { new[] { invoiceId } });
            Console.WriteLine($"📤 Invoice {invoiceId} posted.");

            return invoiceId;
        }



        public async Task<bool> UpdateRecordAsync(
            string model,
            int[]? ids,
            Dictionary<string, object> values,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var sessionCookie = await GetSessionCookie();
                var url = "/web/dataset/call_kw";

                if (ids == null || ids.Length == 0)
                {
                    _logger.LogWarning("No IDs provided for update in model: {Model}", model);
                    return false;
                }

                var request = new
                {
                    jsonrpc = "2.0",
                    method = "call",
                    @params = new
                    {
                        model,
                        method = "write",
                        args = new object[] { ids, values },
                        kwargs = new Dictionary<string, object>()
                    }
                };

                using var content = new StringContent(JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");

                using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
                requestMessage.Headers.Add("Cookie", sessionCookie);
                requestMessage.Content = content;

                using var response = await _httpClient.SendAsync(requestMessage, cancellationToken);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent, _jsonOptions);

                return result?.TryGetValue("result", out var resultObj) == true &&
                       resultObj is bool boolResult &&
                       boolResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating record in model: {Model}", model);
                throw;
            }
        }

        public async Task<OdooProduct?> FindProductBySkuAsync(string sku, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                throw new ArgumentException("SKU cannot be empty", nameof(sku));
            }

            try
            {
                var domain = new List<object[]> { new object[] { "default_code", "=", sku } };
                var fields = new List<string> { "id", "name", "default_code", "barcode", "list_price", "standard_price" };

                var result = await ((IOdooService)this).SearchReadAsync<Dictionary<string, object>>("product.product", domain, fields, 1, 0, null, cancellationToken);

                if (result?.Records == null || !result.Records.Any())
                {
                    _logger.LogWarning("No product found with SKU {Sku}", sku);
                    return null;
                }

                var productData = result.Records.First();

                var product = new OdooProduct
                {
                    Id = Convert.ToInt32(productData.GetValueOrDefault("id")),
                    Name = productData.GetValueOrDefault("name")?.ToString() ?? string.Empty,
                    DefaultCode = productData.GetValueOrDefault("default_code")?.ToString() ?? string.Empty,
                    Barcode = productData.GetValueOrDefault("barcode")?.ToString() ?? string.Empty,
                    ListPrice = Convert.ToDecimal(productData.GetValueOrDefault("list_price") ?? 0m),
                    StandardPrice = Convert.ToDecimal(productData.GetValueOrDefault("standard_price") ?? 0m)
                };

                _logger.LogInformation("Found product with SKU {Sku}: {ProductName} (ID: {ProductId})",
                    sku, product.Name, product.Id);

                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding product by SKU {Sku}", sku);
                throw new InvalidOperationException($"Error finding product with SKU {sku}", ex);
            }
        }

        /// <summary>
        /// Maps a dictionary of order data from Odoo to an OdooOrder object.
        /// </summary>
        /// <param name="orderData">The dictionary containing order data from Odoo.</param>
        /// <returns>A populated OdooOrder object.</returns>
        /// <exception cref="ArgumentNullException">Thrown when orderData is null.</exception>
        /// <exception cref="ArgumentException">Thrown when orderData does not contain a valid ID.</exception>
        private OdooOrder MapToOdooOrder(Dictionary<string, object> orderData)
        {
            if (orderData == null)
                throw new ArgumentNullException(nameof(orderData));

            var orderId = orderData.GetValue<int>("id");
            if (orderId == 0)
                throw new ArgumentException("Order data does not contain a valid ID", nameof(orderData));

            var order = new OdooOrder
            {
                Id = orderId,
                Name = orderData.GetValue<string>("name"),
                State = orderData.GetValue<string>("state"),
                DateOrder = orderData.GetValue<string>("date_order") ?? string.Empty,
                AmountTotal = orderData.GetValue("amount_total", 0m),
                AmazonOrderId = orderData.GetValue<string>("client_order_ref"),
                ClientOrderRef = orderData.GetValue<string>("client_order_ref")
            };

            // Handle partner ID which can be either an array [id, name] or just an ID
            var partnerIdObj = orderData.GetValue<object>("partner_id");
            if (partnerIdObj != null)
            {
                order.PartnerId = partnerIdObj switch
                {
                    object[] array when array.Length > 0 => array[0] is int id ? id : 0,
                    int id => id,
                    _ => 0
                };
            }

            return order;
        }


        private sealed record RpcError(int Code, string Message, object? Data);

        public async Task<int?> CreateRecordAsync(string model, object fields)
        {
            return await _connector.CreateAsync(model, fields);
        }

        public async Task<bool> UpdateQuantityAsync(int productId, double quantity)
        {
            return await _connector.UpdateQuantityAsync(productId, quantity);
        }

        public async Task<bool> UpdateRecordAsync(string model, int id, object fields)
        {
            return await _connector.UpdateAsync(model, id, fields);
        }

        public async Task<bool> DeleteRecordAsync(string model, int id)
        {
            return await _connector.DeleteAsync(model, id);
        }

        public async Task SyncCustomersToOdooAsync(IEnumerable<CustomerDTO> customers)
        {
            foreach (var shopifyCustomer in customers)
            {
                var fullName = $"{shopifyCustomer.CustomerName ?? ""}".Trim();
                var partner = new OdooPartner
                {
                    Name = fullName,
                    CustomerRank = 1,
                    SupplierRank = 0
                };

                var odooCustomer = await FindOrCreatePartnerAsync(partner);

                if (odooCustomer != null)
                {
                    _logger.LogInformation("✅ Customer '{Name}' synced to Odoo with ID {Id}", odooCustomer.Name, odooCustomer.Id);
                }
                else
                {
                    _logger.LogError("❌ Failed to sync customer '{Name}' to Odoo", fullName);
                }
            }
        }


        public async Task SyncSuppliersToOdooAsync(IEnumerable<SupplierDTO> suppliers)
        {
            foreach (var supplier in suppliers)
            {
                if (string.IsNullOrWhiteSpace(supplier.Name))
                    continue;

                var partner = new OdooPartner
                {
                    Name = supplier.Name,
                    Email = null,
                    Phone = null,
                    CustomerRank = 0,
                    SupplierRank = 1 // Mark as supplier
                };

                var odooSupplier = await FindOrCreatePartnerAsync(partner);

                if (odooSupplier != null)
                {
                    _logger.LogInformation("✅ Supplier '{Name}' synced to Odoo with ID {Id}", odooSupplier.Name, odooSupplier.Id);
                }
                else
                {
                    _logger.LogError("❌ Failed to sync supplier '{Name}' to Odoo", supplier.Name);
                }
            }
        }

        public async Task<Dictionary<string, decimal>> GetStockForMultipleProductsAsync(List<string> skus)
        {
            var stockData = new Dictionary<string, decimal>();

            foreach (var sku in skus)
            {
                // Get the product template ID for the SKU
                var productTemplateId = await GetProductTemplateIdBySkuAsync(sku);

                if (productTemplateId == 0)
                {
                    _logger.LogWarning($"Product with SKU {sku} not found.");
                    stockData.Add(sku, 0);
                    continue;
                }

                // Get the stock for the product template (sum of variant stock)
                var productTemplateStock = await GetStockForProductTemplateAsync(productTemplateId);

                // Get the variants for the product template
                var variants = await GetVariantsByTemplateIdAsync(productTemplateId);

                decimal totalStock = productTemplateStock;

                // Add stock for each variant
                foreach (var variant in variants)
                {
                    var variantStock = await GetStockForVariantAsync(variant.VariantId);
                    totalStock += variantStock;
                }

                stockData.Add(sku, totalStock);
            }

            return stockData;
        }


        private async Task<decimal> GetStockForProductTemplateAsync(int productTemplateId)
        {
            var parameters = new
            {
                model = "stock.quant",  // Searching stock in stock.quant model
                method = "search_read",  // Use search_read to fetch stock data
                args = new object[] {
            new object[] {
                new KeyValuePair<string, object>("product_tmpl_id", productTemplateId)  // Filter by product template ID
            }
        }
            };

            // Make the API call to fetch stock data for product template
            var result = await CallOdooApiAsync(parameters);

            // Ensure result is not null and it is a list-like object (e.g., a list or array)
            if (result != null && result is IEnumerable<dynamic>)
            {
                // Cast the result to IEnumerable<dynamic> explicitly
                var stockList = result as IEnumerable<dynamic>;

                // Sum up the stock quantities for the variants of the product template
                var totalStock = stockList?.Sum(x => Convert.ToDecimal(x["quantity"])) ?? 0;
                return totalStock;
            }

            // Return 0 if no stock data was found
            _logger.LogWarning($"No stock data found for product template {productTemplateId}.");
            return 0;
        }



        private async Task<decimal> GetStockForVariantAsync(int variantId)
        {
            // Define parameters to query the stock.quant model based on the variantId (product_id)
            var parameters = new
            {
                model = "stock.quant",  // Searching stock in stock.quant model
                method = "search_read",  // Use search_read to fetch stock data
                args = new object[] {
            new object[] {
                new KeyValuePair<string, object>("product_id", variantId)  // Filter by variant ID (product_id is used for variants in stock.quant)
            }
        }
            };

            // Make the API call to fetch stock data for the variant
            var result = await CallOdooApiAsync(parameters);

            // Ensure result is not null and is a valid collection
            if (result is IEnumerable<dynamic> stockList && stockList.Any())
            {
                // Sum up stock quantities for the variant
                var totalStock = stockList.Sum(x => Convert.ToDecimal(x["quantity"]));
                return totalStock;
            }

            // Return 0 if no stock data was found
            _logger.LogWarning($"No stock data found for variant {variantId}.");
            return 0;
        }






        private async Task<int> GetProductTemplateIdBySkuAsync(string sku)
        {
            // Define the search parameters to look for the product based on SKU (default_code)
            var parameters = new
            {
                model = "product.product",  // Searching in product.product model (variant model)
                method = "search_read",     // Use search_read to get detailed results
                args = new object[] {      // Arguments for the search query
            new object[] {
                new KeyValuePair<string, object>("default_code", sku)  // Match SKU (default_code) with the provided SKU
            }
        }
            };

            // Make the API call to Odoo
            var result = await CallOdooApiAsync(parameters);

            // Check if any result is found and return the product template ID (product_tmpl_id)
            if (result != null && result.Length > 0)
            {
                // Return the product template ID from the first variant found
                return Convert.ToInt32(result.FirstOrDefault()["product_tmpl_id"]);
            }

            // If not found, log and return 0
            _logger.LogWarning($"Product with SKU {sku} not found in Odoo.");
            return 0;
        }

        private async Task<List<OdooVariantDto>> GetVariantsByTemplateIdAsync(int productTemplateId)
        {
            var parameters = new
            {
                model = "product.product",  // Searching variants in the product.product model
                method = "search_read",     // Use search_read to fetch detailed results
                args = new object[] {      // Arguments for the search query
            new object[] {
                new KeyValuePair<string, object>("product_tmpl_id", productTemplateId)  // Filter by product template ID
            }
        }
            };

            // Make the API call to fetch variants for the given product template
            var result = await CallOdooApiAsync(parameters);

            // Ensure result is a valid collection
            if (result is IEnumerable<dynamic> variants)
            {
                // Convert results to a list of OdooVariantDto objects
                return variants.Select(x => new OdooVariantDto
                {
                    VariantId = Convert.ToInt32(x["id"]),
                    Sku = x["default_code"].ToString(),
                    VariantName = x.ContainsKey("name") ? x["name"].ToString() : null
                }).ToList();
            }

            // If no variants found, return an empty list
            return new List<OdooVariantDto>();
        }




        private async Task<dynamic> CallOdooApiAsync(object parameters)
        {
            // Prepare the JSON-RPC request body
            var requestBody = new
            {
                jsonrpc = "2.0",  // Version of the JSON-RPC
                method = "call",           // Odoo method type
                id = _rpcId++,             // Incrementing RPC id to make each request unique
                Parameters = parameters        // Renamed 'params' to 'Parameters' to avoid conflict with the keyword
            };

            // Convert the request to a JSON string
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            // Send the POST request to Odoo's JSON-RPC endpoint
            var response = await _httpClient.PostAsync(_rpcUrl, content);

            // Check if the response was successful
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Error calling Odoo API: {StatusCode}", response.StatusCode);
                return null; // If failed, return null to indicate failure
            }

            // Read the response content as a string
            var jsonResponse = await response.Content.ReadAsStringAsync();

            // Deserialize the response into a dynamic object
            var apiResponse = JsonSerializer.Deserialize<dynamic>(jsonResponse);

            // Check if the response contains the 'result' key (indicating success)
            if (apiResponse?.result != null)
            {
                return apiResponse.result;  // Return the result (e.g., the records, success message, etc.)
            }

            // If no result is found, log the error and return null
            _logger.LogError("Error: No result returned from Odoo API.");
            return null;
        }




        //public Task<global::OdooSearchResult<T>> SearchReadAsync<T>(string model, List<object[]>? domain = null, List<string>? fields = null, int limit = 100, int offset = 0, string? order = null, CancellationToken cancellationToken = default)
        //{
        //    throw new NotImplementedException();
        //}

        //Task<global::OdooSearchResult<T>> IOdooService.SearchReadAsync<T>(string model, List<object[]>? domain, List<string>? fields, int limit, int offset, string? order, CancellationToken cancellationToken)
        //{
        //    throw new NotImplementedException();
        //}
    }

    public class OdooSearchResult<T>
    {
        [JsonPropertyName("result")]
        public List<T> Records { get; set; } = new();

        [JsonIgnore]
        public bool Success => Records != null && Records.Count > 0;

        [JsonIgnore]
        public string? Error { get; set; }
    }

    //public class OdooCreateResult
    //{
    //    [JsonPropertyName("result")]
    //    public object? Result { get; set; }

    //    [JsonIgnore]
    //    public bool Success => Result != null;

    //    [JsonIgnore]
    //    public string? Error { get; set; }
    //}
    public class OdooCreateResult
    {
        [JsonPropertyName("jsonrpc")]
        public string JsonRpc { get; set; }

        [JsonPropertyName("id")]
        public object Id { get; set; }

        [JsonPropertyName("result")]
        public int? Result { get; set; }
    }

    public class CreateResultData
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }
    }

    public class OdooResponse<T>
    {
        [JsonPropertyName("jsonrpc")]
        public string JsonRpc { get; set; }

        [JsonPropertyName("id")]
        public object Id { get; set; }

        [JsonPropertyName("result")]
        public T Result { get; set; }
    }
    public class InvoiceLineDto
    {
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int AccountId { get; set; } // Required: income account ID
        public int ProductId { get; set; } // Optional
    }


}
