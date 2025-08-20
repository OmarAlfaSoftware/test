using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace CoreSystem.BL.Services
{
    public class OdooMiddlewareService
    {
        private readonly OdooJsonRpcConnector _connector;
        public int Uid { get; private set; }

        private string _url;
        private string _Odoourl;
        private string _db;
        private string _username;
        private string _password;
        private readonly HttpClient _httpClient;
        private int _requestId = 1;
        private string? _sessionId;
        private const string JsonRpcVersion = "2.0";
        private int _rpcId = 0;   // JSON‑RPC incremental id
        private string _rpcUrl;
        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        // Constructor now does not do the async work
        public OdooMiddlewareService(OdooJsonRpcConnector connector)
        {
            _connector = connector;
            _httpClient = new HttpClient();
            _url = string.Empty;
            _db = string.Empty;
            _username = string.Empty;
            _password = string.Empty;
            _Odoourl = string.Empty;
            _rpcUrl = string.Empty;
        }

        // Initialize method to configure async behavior
        public async Task InitializeAsync()
        {
            // Ensure the connector is configured properly
            await _connector.EnsureConfiguredAsync();

            if (_connector.Url == null || _connector.Db == null || _connector.Password == null || _connector.Username == null)
                return;
            _url = _connector.Url;
            _db = _connector.Db;
            _username = _connector.Username;
            _password = _connector.Password;
            _Odoourl = _connector.Url.TrimEnd('/');
            _rpcUrl = _connector.Url.TrimEnd('/') + "/jsonrpc";
        }

        public async Task<bool> AuthenticateAsync()
        {
            // Ensure that the initialization has completed before attempting to authenticate
            //await InitializeAsync();

            var isAuthenticated = await _connector.AuthenticateAsync();
            if (isAuthenticated)
            {
                Uid = _connector.Uid;
            }
            return isAuthenticated;
        }

        public async Task<JsonElement?> CallMethodAsync(string model, string method, object[] args)
        {
            // Ensure initialization is complete before calling the method
            //await InitializeAsync();

            var payload = new
            {
                jsonrpc = JsonRpcVersion,
                method = "call",
                @params = new
                {
                    service = "object",
                    method = "execute_kw",
                    args = new object[] { _db, Uid, _password, model, method, args }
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
            //await InitializeAsync();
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
                        ? new object[] { _db, Uid, _password, model, method, args, kwargs }
                        : new object[] { _db, Uid, _password, model, method, args }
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
            //await InitializeAsync();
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
            //await InitializeAsync();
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
            _db,          // database
            Uid,          // uid from AuthenticateAsync
            _password,    // user pwd (or api key)
            model,        // model name
            method,       // e.g. "search"
            posArgs,      // positional arguments for that method
            kwargs ?? new { }   // keyword args
                }
            };


        public async Task<T> CallAsync<T>(object odooKw, bool retry = true)
        {
            //await InitializeAsync();
            var rpcRequest = new
            {
                jsonrpc = "2.0",
                id = Interlocked.Increment(ref _rpcId),
                method = "call",
                @params = odooKw
            };

            using var msg = new HttpRequestMessage(HttpMethod.Post, _rpcUrl)
            {
                Content = new StringContent(JsonSerializer.Serialize(rpcRequest, _json),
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
                                               (await resp.Content.ReadAsStreamAsync(), _json)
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

            return  ids[0];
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


        private sealed record RpcError(int Code, string Message, object? Data);

        public async Task<int?> CreateRecordAsync(string model, object fields)
        {
            //await InitializeAsync();
            return await _connector.CreateAsync(model, fields);
        }

        public async Task<bool> UpdateQuantityAsync(int productId, double quantity)
        {
            //await InitializeAsync();
            return await _connector.UpdateQuantityAsync(productId, quantity);
        }

        public async Task<bool> UpdateRecordAsync(string model, int id, object fields)
        {
            //await InitializeAsync();
            return await _connector.UpdateAsync(model, id, fields);
        }

        public async Task<bool> DeleteRecordAsync(string model, int id)
        {
            //await InitializeAsync();
            return await _connector.DeleteAsync(model, id);
        }

        public async Task<bool> CreateOrUpdateProductAsync(MarketplaceProductDto dto)
        {
            try
            {
                //await InitializeAsync();
                if (!await AuthenticateAsync())
                    throw new Exception("Authentication to Odoo failed");

                // Check if product exists by SKU
                var searchResult = await CallMethodAsync("product.product", "search", new object[]
                {
                    new object[] { new object[] { "default_code", "=", dto.Sku } }
                });

                int? productId = null;
                if (searchResult.HasValue && searchResult.Value.GetArrayLength() > 0)
                {
                    productId = searchResult.Value[0].GetInt32();
                }

                var values = new Dictionary<string, object>
                {
                    { "name", dto.Title },
                    { "default_code", dto.Sku },
                    { "list_price", dto.Price },
                    { "type", "consu" }
                    // Optionally: { "barcode", dto.GTIN ?? "" }
                };

                if (productId.HasValue)
                {
                    await CallMethodAsync("product.product", "write", new object[] { new[] { productId.Value }, values });
                    Console.WriteLine($"Updated product SKU: {dto.Sku}");
                }
                else
                {
                    await CallMethodAsync("product.product", "create", new object[] { values });
                    Console.WriteLine($"Created product SKU: {dto.Sku}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateOrUpdateProductAsync: {ex.Message}");
                return false;
            }
        }



        //private async Task<T> ExecuteOdooRequest<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
 
        //        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        //        request.Headers.Add("Cookie", $"session_id={sessionCookie}");

        //        if (data != null)
        //        {
        //            var jsonContent = JsonSerializer.Serialize(data, _json);
        //            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        //        }

        //        //_logger.LogDebug("Sending request to {Endpoint}", endpoint);
        //        using var response = await _httpClient.SendAsync(request, cancellationToken);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        //            //_logger.LogError("Odoo API request failed with status {StatusCode}: {Error}",
        //                //response.StatusCode, errorContent);

        //            throw new HttpRequestException(
        //                $"Odoo API request failed with status code {response.StatusCode}: {errorContent}",
        //                null,
        //                response.StatusCode);
        //        }

        //        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        //        //_logger.LogDebug("Received response from {Endpoint}: {Response}", endpoint, responseContent);

        //        var result = JsonSerializer.Deserialize<T>(responseContent, _json);

        //        if (result == null)
        //        {
        //            //_logger.LogError("Failed to deserialize Odoo API response: {Response}", responseContent);
        //            throw new InvalidOperationException("Failed to deserialize Odoo API response");
        //        }

        //        return result;
        //    }
        //    catch (Exception ex) when (ex is not HttpRequestException)
        //    {
        //        //_logger.LogError(ex, "Error executing Odoo request to {Endpoint}", endpoint);
        //        throw new HttpRequestException($"Error executing Odoo request: {ex.Message}", ex);
        //    }
        //}



        //public async Task<CustomerDTO?> FindOrCreatePartnerAsync(CustomerDTO partner, CancellationToken cancellationToken = default)
        //{
        //    if (partner == null)
        //        throw new ArgumentNullException(nameof(partner));

        //    if (string.IsNullOrEmpty(partner.EmailAddress) || string.IsNullOrEmpty(partner.CompanyName))
        //        throw new ArgumentException("Partner must have both an email and a name to perform lookup");

        //    try
        //    {
        //        var domain = new List<object[]>
        //        {
        //            new object[] { "email", "=", partner.EmailAddress },
        //            new object[] { "name", "=", partner.CompanyName }
        //        };

        //        //_logger.LogDebug("Searching for partner with email '{Email}' and name '{Name}'",
        //            //partner.EmailAddress, partner.CompanyName);

        //        var searchData = new
        //        {
        //            model = "res.partner",
        //            method = "search_read",
        //            args = new object[] { domain.ToArray() },
        //            kwargs = new
        //            {
        //                fields = new[]
        //                {
        //            "id", "name", "email", "phone", "street", "street2", "city",
        //            "state_id", "zip", "country_id"
        //        },
        //                limit = 1
        //            }
        //        };

        //        var searchResult = await ExecuteOdooRequest<OdooSearchResult<OdooPartner>>("jsonrpc", searchData, cancellationToken);
        //        var existingPartner = searchResult.Records.FirstOrDefault();

        //        if (existingPartner != null)
        //        {
        //            //_logger.LogInformation("Found existing partner with ID {PartnerId}", existingPartner.Id);
        //            return existingPartner;
        //        }

        //        // Create partner
        //        var partnerData = new Dictionary<string, object>
        //        {
        //            { "name", partner.CompanyName },
        //            { "email", partner.EmailAddress },
        //            { "phone", partner.PhoneNumber ?? string.Empty },
        //            { "street", partner.StreetAndHousenumber ?? string.Empty },
        //            { "city", partner.City ?? string.Empty },
        //            { "zip", partner.ZipCode ?? string.Empty },
        //            { "customer_rank", 1 }
        //        };


        //        var createData = new
        //        {
        //            model = "res.partner",
        //            method = "create",
        //            args = new object[] { partnerData }
        //        };

        //        var result = await ExecuteOdooRequest<OdooCreateResult>("jsonrpc", createData, cancellationToken);

        //        if (result?.Result is int partnerId && partnerId > 0)
        //        {
        //            partner.CustomerId = partnerId;
        //            return partner;
        //        }

        //            JsonSerializer.Serialize(result, _json);

        //        return null;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new InvalidOperationException($"Failed to find or create partner in Odoo: {ex.Message}", ex);
        //    }
        //}



    }
}
