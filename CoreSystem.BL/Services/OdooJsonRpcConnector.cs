using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OdooJsonRpcConnector
    {
        public int Uid { get; private set; }

        public string Url => _url;
        public string Db => _db;
        public string Username => _username;
        public string Password => _password;

        private string _url;
        private string _db;
        private string _username;
        private string _password;
        private MarketplaceTypeService _marketplaceTypeService;
        private HttpClient _httpClient;
        private int _requestId = 1;
        private const string JsonRpcVersion = "2.0";

        public OdooJsonRpcConnector(MarketplaceTypeService marketplaceTypeService)
        {
            _marketplaceTypeService = marketplaceTypeService;
            _httpClient = new HttpClient();
        }

        public async Task EnsureConfiguredAsync()
        {
            var marketplace = await _marketplaceTypeService.GetByName("Odoo");

            if (marketplace == null)
                throw new InvalidOperationException("❌ Odoo marketplace type not found.");

            var settingsObj = await _marketplaceTypeService.GetAccountsByMarketplaceTypeIdAsync(marketplace.kMarketplaceType);
            var odooAccounts = settingsObj as List<OdooAccounts>;

            if (odooAccounts == null || odooAccounts.Count == 0)
                throw new InvalidOperationException("❌ Odoo settings not found in database.");

            var settings = odooAccounts.First();

            if (string.IsNullOrWhiteSpace(settings.URL))
                throw new InvalidOperationException("❌ Odoo URL is missing.");

            _url = settings.URL.TrimEnd('/');
            _httpClient.BaseAddress = new Uri(_url); // Now it's safe to initialize the base address

            _db = settings.DataBaseName;
            _username = settings.UserName;
            _password = settings.Password;
        }

        // Authentication logic
        public async Task<bool> AuthenticateAsync()
        {
            // Ensure that connection is properly configured
            await EnsureConfiguredAsync();

            if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
            {
                Console.WriteLine("Invalid credentials: Username or password is empty.");
                return false;
            }

            var loginPayload = new
            {
                jsonrpc = JsonRpcVersion,
                method = "call",
                @params = new
                {
                    db = _db,
                    login = _username,
                    password = _password
                },
                id = _requestId++
            };

            var content = new StringContent(JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json");
             var response = await _httpClient.PostAsync(_url + "/web/session/authenticate", content);
            var responseString = await response.Content.ReadAsStringAsync();
            var jsonDoc = JsonDocument.Parse(responseString);

            if (jsonDoc.RootElement.TryGetProperty("result", out var result))
            {
                Uid = result.GetProperty("uid").GetInt32();
                return true;
            }

            if (jsonDoc.RootElement.TryGetProperty("error", out var error))
            {
                string errorMessage = error.GetProperty("message").GetString();
                Console.WriteLine("Authentication failed: " + errorMessage);
            }

            return false;
        }

        public async Task<JsonElement?> CallAsync(string model, string method, object[] args)
        {
            //await EnsureConfiguredAsync();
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


            Console.WriteLine($"API Response: {responseString}");

            var jsonDoc = JsonDocument.Parse(responseString);
            if (jsonDoc.RootElement.TryGetProperty("result", out var result))
            {
                return result;
            }


            if (jsonDoc.RootElement.TryGetProperty("error", out var error))
            {
                string errorMessage = error.GetProperty("message").GetString();
                string errorData = error.GetProperty("data").ToString();
                Console.WriteLine($"Error: {errorMessage}, Data: {errorData}");
            }

            return null;
        }

        //create
        public async Task<int?> CreateAsync(string model, object fields)
        {
            //await EnsureConfiguredAsync();
            Console.WriteLine($"Creating record in model: {model} with fields: {JsonSerializer.Serialize(fields)}");

            var result = await CallAsync(model, "create", new object[] { fields });

            if (result.HasValue && result.Value.ValueKind == JsonValueKind.Number)
            {
                Console.WriteLine($"Record created successfully with ID: {result.Value.GetInt32()}");
                return result.Value.GetInt32();
            }

            Console.WriteLine("Failed to create record.");
            return null;
        }

        //quantity
        public async Task<bool> UpdateQuantityAsync(int productId, double quantity)
        {
            //await EnsureConfiguredAsync();
            var productTemplateId = await GetProductTemplateIdAsync(productId);
            if (productTemplateId == null)
            {
                Console.WriteLine($"No product template found for product ID: {productId}");
                return false;
            }


            var wizardId = await CreateAsync("stock.change.product.qty", new
            {
                product_id = productId,
                product_tmpl_id = productTemplateId,
                new_quantity = quantity
            });

            Console.WriteLine($"Wizard ID: {wizardId}");

            if (wizardId == null)
            {
                Console.WriteLine("Failed to create wizard entry.");
                return false;
            }

            var result = await CallAsync("stock.change.product.qty", "change_product_qty", new object[] { wizardId.Value });

            Console.WriteLine($"Result from change_product_qty: {result}");

            return result.HasValue;
        }

        public async Task<int?> GetProductTemplateIdAsync(int productId)
        {
            //await EnsureConfiguredAsync();
            var result = await CallAsync("product.product", "search_read", new object[]
            {
                new object[] { new object[] { "id", "=", productId } },
                new string[] { "product_tmpl_id" }
            });

            if (result.HasValue && result.Value.ValueKind == JsonValueKind.Array && result.Value.GetArrayLength() > 0)
            {
                var product = result.Value[0];
                if (product.GetProperty("product_tmpl_id").ValueKind == JsonValueKind.Array)
                {
                    var productTemplateArray = product.GetProperty("product_tmpl_id");
                    return productTemplateArray[0].GetInt32();
                }
            }

            return null;
        }

        // update
        public async Task<bool> UpdateAsync(string model, int id, object fields)
        {
            //await EnsureConfiguredAsync();
            Console.WriteLine($"Updating record in model: {model}, ID: {id}, fields: {JsonSerializer.Serialize(fields)}");

            var result = await CallAsync(model, "write", new object[]
            {
                new[] { id }, // list of record ids to update
                fields        // fields to update
            });

            if (result.HasValue && result.Value.ValueKind == JsonValueKind.True)
            {
                Console.WriteLine("Record updated successfully.");
                return true;
            }

            Console.WriteLine("Failed to update record.");
            return false;
        }

        // delete
        public async Task<bool> DeleteAsync(string model, int id)
        {
            //await EnsureConfiguredAsync();
            Console.WriteLine($"Deleting record in model: {model}, ID: {id}");

            var result = await CallAsync(model, "unlink", new object[]
            {
                new[] { id } // list of record ids to delete
            });

            if (result.HasValue && result.Value.ValueKind == JsonValueKind.True)
            {
                Console.WriteLine("Record deleted successfully.");
                return true;
            }

            Console.WriteLine("Failed to delete record.");
            return false;
        }



    }
}
