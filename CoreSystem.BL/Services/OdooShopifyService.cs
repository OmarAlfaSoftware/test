using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OdooShopifyService
    {
        private readonly HttpClient _httpClient;
        private readonly string _odooUrl;
        private readonly string _db;
        private readonly string _username;
        private readonly string _password;

        private int _uid;

        public OdooShopifyService(string odooUrl, string db, string username, string password)
        {
            _odooUrl = odooUrl.TrimEnd('/') + "/jsonrpc";
            _db = db;
            _username = username;
            _password = password;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Log in to Odoo and store the UID for future calls.
        /// </summary>
        public async Task<bool> AuthenticateAsync()
        {
            var payload = new
            {
                jsonrpc = "2.0",
                method = "call",
                @params = new
                {
                    service = "common",
                    method = "login",
                    args = new object[] { _db, _username, _password }
                },
                id = Guid.NewGuid().ToString()
            };

            var response = await _httpClient.PostAsync(_odooUrl,
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<OdooRpcResponse<int>>(content);

            if (result != null && result.Result > 0)
            {
                _uid = result.Result;
                Console.WriteLine($"✅ Odoo login successful. UID: {_uid}");
                return true;
            }

            Console.WriteLine($"❌ Odoo login failed.");
            return false;
        }

        /// <summary>
        /// Generic JSON-RPC helper for any execute_kw call.
        /// </summary>
        private async Task<OdooRpcResponse<T>> CallAsync<T>(string model, string method, object[] args, object kwargs)
        {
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
                    _db, _uid, _password,
                    model, method,
                    args,
                    kwargs
                    }
                },
                id = Guid.NewGuid().ToString()
            };

            var response = await _httpClient.PostAsync(_odooUrl,
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<OdooRpcResponse<T>>(content);
        }

        /// <summary>
        /// Search for a product by Shopify ID stored in SKU.
        /// </summary>

        public async Task<ProductDTO> SearchProductByShopifyIdAsync(long shopifyId)
        {
            // 1️⃣ Prepare domain filter & fields
            var domain = new object[]
            {
                new object[] { "default_code", "=", shopifyId.ToString() }
        };


            var fields = new[] { "id", "name", "default_code", "barcode", "list_price" };

            // ✅ CORRECT: args is [domain], kwargs is { fields = ..., limit = 1 }
            var result = await CallMethodAsync(
                "product.product",
                "search_read",
                new object[] { domain },               // args
                new { fields, limit = 1 }              // kwargs
            );

            // 3️⃣ Parse JsonElement result
            if (result.HasValue && result.Value.ValueKind == JsonValueKind.Array && result.Value.GetArrayLength() > 0)
            {
                var item = result.Value[0];

                var product = new ProductDTO
                {
                    OdooId = item.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.Number ? idProp.GetInt32() : 0,
                    Name = item.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String ? nameProp.GetString() : "",
                    Sku = item.TryGetProperty("default_code", out var skuProp) && skuProp.ValueKind == JsonValueKind.String ? skuProp.GetString() : "",
                    GTIN = item.TryGetProperty("barcode", out var bcProp) && bcProp.ValueKind == JsonValueKind.String ? bcProp.GetString() : "",
                    NetPrice = item.TryGetProperty("list_price", out var priceProp) && priceProp.ValueKind == JsonValueKind.Number ? priceProp.GetDouble() : 0.0
                };

                return product;
            }

            // 4️⃣ Nothing found
            return null;
        }




        public async Task<JsonElement?> CallMethodAsync(string model, string method, object[] args, object kwargs)
        {
            if (_uid == 0)
            {
                await AuthenticateAsync();
            }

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
                _db,
                _uid,
                _password,
                model,
                method,
                args,
                kwargs   // ✅ NOW INCLUDED!
                    }
                },
                id = 1
            };

            var requestBody = System.Text.Json.JsonSerializer.Serialize(payload);
            var response = await _httpClient.PostAsync(
                _odooUrl,
                new StringContent(requestBody, Encoding.UTF8, "application/json"));

            var responseJson = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(responseJson);

            if (doc.RootElement.TryGetProperty("result", out var result))
            {
                return result;
            }

            return null;
        }



        /// <summary>
        /// Create a record in any Odoo model.
        /// </summary>
        public async Task<int?> CreateRecordAsync(string model, object fields)
        {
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
                    _db, _uid, _password,
                    model, "create",
                    new object[] { fields }
                    }
                },
                id = Guid.NewGuid().ToString()
            };

            var response = await _httpClient.PostAsync(_odooUrl,
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<OdooRpcResponse<int>>(content);

            return result?.Result;
        }

        /// <summary>
        /// Update a record in any Odoo model.
        /// </summary>
        public async Task<bool> UpdateRecordAsync(string model, int id, object fields)
        {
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
                    _db, _uid, _password,
                    model, "write",
                    new object[] { new int[] { id }, fields }
                    }
                },
                id = Guid.NewGuid().ToString()
            };

            var response = await _httpClient.PostAsync(_odooUrl,
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<OdooRpcResponse<bool>>(content);

            return result != null && result.Result;
        }

        public async Task<bool> DeleteRecordAsync(string model, int id)
        {
            // CallAsync returns OdooRpcResponse<T>
            var response = await CallAsync<bool>(
                model,
                "unlink",
                new object[] { id },
                new { }  // kwargs
            );

            // ✅ Extract result from envelope
            return response.Result;
        }



    }
    public class OdooRpcResponse<T>
    {
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("result")]
        public T Result { get; set; }
    }
}
