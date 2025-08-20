// KauflandService.cs
using CsvHelper;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Net.Http;

namespace OdooMiddleware.Services
{
    public class KauflandService
    {
        //private readonly string _apiKey;
        //private readonly string _secretKey;
        private readonly HttpClient _httpClient;

        public KauflandService(HttpClient client)
        {
            //_apiKey = apiKey;
            //_secretKey = secretKey;
            //_httpClient = new HttpClient { BaseAddress = new Uri("https://sellerapi.kaufland.com") };
            _httpClient = client;
        }

        private static string SignHmacSha256Hex(string data, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        private HttpRequestMessage CreateSignedRequest(string apiKey, string secretKey ,HttpMethod method, string path, string query = "", string body = "")
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string fullUri = $"https://sellerapi.kaufland.com{path}" + (string.IsNullOrEmpty(query) ? "" : $"?{query}");
            string signatureString = $"{method.Method}\n{fullUri}\n{body}\n{timestamp}";
            string signature = SignHmacSha256Hex(signatureString, secretKey);

            var request = new HttpRequestMessage(method, fullUri);
            request.Headers.Add("Shop-Client-Key", apiKey);
            request.Headers.Add("Shop-Timestamp", timestamp.ToString());
            request.Headers.Add("Shop-Signature", signature);
            request.Headers.Add("User-Agent", "OdooMiddleware");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(body))
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

            return request;
        }

        private async Task<string> SendRequestAsync(string apiKey, string secretKey , HttpMethod method, string path, string query = "", string body = "")
        {
            var request = CreateSignedRequest(apiKey , secretKey , method, path, query, body);
            var response = await _httpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> UploadProductFileAsync(string apiKey, string secretKey ,string fileUrl)
        {
            string path = "/v2/product-data/import-files";
            string method = "POST";
            var body = JsonSerializer.Serialize(new { url = fileUrl });
            return await SendRequestAsync(apiKey, secretKey, HttpMethod.Post, path, "", body);
        }

        public async Task<string> UpdateProductStockAsync(string apiKey, string secretKey ,string sku, int stock)
        {
            string path = $"/v2/listings/{sku}";
            var body = JsonSerializer.Serialize(new { stock });
            return await SendRequestAsync(apiKey, secretKey, HttpMethod.Patch, path, "", body);
        }

        public async Task<string> GetCategoriesAsync(string apiKey, string secretKey) => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, "/v2/categories", "storefront=de");

        public async Task<string> GetCustomersAsync(string apiKey, string secretKey , int limit = 50, int offset = 0)
            => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, "/v2/customers", $"limit={limit}&offset={offset}");

        public async Task<string> GetAllOrdersAsync(string apiKey, string secretKey, int limit = 50, int offset = 0)
            => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, "/v2/orders", $"limit={limit}&offset={offset}");

        public async Task<string> GetOrderUnitsAsync(string apiKey, string secretKey , string status = "need_to_be_sent", int limit = 50, int offset = 0)
            => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, "/v2/order-units", $"status={status}&limit={limit}&offset={offset}");

        public async Task<string> GetUnitsAsync(string apiKey, string secretKey) => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, "/v2/units", "storefront=de");

        public async Task<string> GetProductByIdAsync(string apiKey, string secretKey , string productId)
            => await SendRequestAsync(apiKey, secretKey, HttpMethod.Get, $"/v2/products/{productId}", "storefront=de");
    }
}
