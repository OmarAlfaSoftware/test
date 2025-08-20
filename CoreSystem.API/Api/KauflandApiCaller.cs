using CsvHelper;
using Newtonsoft.Json.Linq;
//using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;

namespace OdooIntegrationMiddleware.Api
{

    public class KauflandApiCaller
    {
        private readonly string _apiKey; // shop-id
        private readonly string _secretKey; // secret for HMAC
        private readonly HttpClient _httpClient;

        public KauflandApiCaller(string apiKey, string secretKey)
        {
            _apiKey = apiKey;
            _secretKey = secretKey;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://sellerapi.kaufland.com")
            };
        }

        #region ✅ SIGNATURE UTILS

        private static string SignHmacSha256Hex(string data, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        private HttpRequestMessage CreateSignedRequest(System.Net.Http.HttpMethod method, string path, string query = "", string body = "")
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            string fullUri = $"https://sellerapi.kaufland.com{path}";
            if (!string.IsNullOrEmpty(query))
                fullUri += "?" + query;

            string signatureString = $"{method.Method}\n{fullUri}\n{body}\n{timestamp}";
            string signature = SignHmacSha256Hex(signatureString, _secretKey);

            var request = new HttpRequestMessage(method, fullUri);
            request.Headers.Add("Shop-Client-Key", _apiKey);
            request.Headers.Add("Shop-Timestamp", timestamp.ToString());
            request.Headers.Add("Shop-Signature", signature);
            request.Headers.Add("User-Agent", "Inhouse_development");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Console.WriteLine($"➡️ {method} {fullUri}");
            Console.WriteLine($"🔑 Signature String:\n{signatureString}");
            Console.WriteLine($"🔑 Signature: {signature}");
            return request;
        }

        private async Task<string> SendRequestAsync(HttpRequestMessage request)
        {
            var response = await _httpClient.SendAsync(request);
            string content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {(int)response.StatusCode}");
            Console.WriteLine("Response:");
            Console.WriteLine(content);
            return content;
        }

        #endregion

        #region ✅ PRODUCTS

        //public async Task<List<KauflandProductDto>> GetAllProductsAsync(string searchTerm = "   ")
        //{
        //    // ✅ Normalize query
        //    string q = searchTerm?.Trim() ?? "";
        //    if (q.Length < 3) q = "aaa";
        //    string encodedQ = Uri.EscapeDataString(q);

        //    int limit = 50;
        //    int offset = 0;

        //    var allProducts = new List<KauflandProductDto>();

        //    bool more = true;

        //    while (more)
        //    {
        //        string path = "/v2/products/search";
        //        string query = $"storefront=de&q={encodedQ}&limit={limit}&offset={offset}&embedded=category";

        //        var request = CreateSignedRequest(HttpMethod.Get, path, query);
        //        string json = await SendRequestAsync(request);

        //        var response = JsonSerializer.Deserialize<KauflandProductResponse>(json, new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        });

        //        if (response?.Data != null && response.Data > 0)
        //        {
        //            allProducts.AddRange(response.Data);

        //            offset += limit;
        //            // If we fetched less than limit, we reached the end
        //            more = response.Data.Count == limit;
        //        }
        //        else
        //        {
        //            // No data or end reached
        //            more = false;
        //        }
        //    }

        //    return allProducts;
        //}

        //public async Task<string> UploadProductFileAsync(string filePath)
        //{
        //    if (!File.Exists(filePath))
        //        throw new FileNotFoundException("Product file not found.", filePath);

        //    string path = "/v2/uploads/products/files";
        //    string method = "POST";

        //    // Prepare multipart content
        //    var form = new MultipartFormDataContent();
        //    var fileContent = new ByteArrayContent(await File.ReadAllBytesAsync(filePath));
        //    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");

        //    string fileName = Path.GetFileName(filePath);
        //    form.Add(fileContent, "file", fileName);

        //    // Generate timestamp and signature
        //    long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        //    string fullUri = $"{_httpClient.BaseAddress}{path}";
        //    string signatureString = $"{method}\n{fullUri}\n\n{timestamp}";
        //    string signature = SignHmacSha256Hex(signatureString, _secretKey);

        //    // Create request
        //    var request = new HttpRequestMessage(HttpMethod.Post, fullUri)
        //    {
        //        Content = form
        //    };

        //    request.Headers.Add("Shop-Client-Key", _apiKey);
        //    request.Headers.Add("Shop-Timestamp", timestamp.ToString());
        //    request.Headers.Add("Shop-Signature", signature);
        //    request.Headers.Add("User-Agent", "Inhouse_development");

        //    // Send request
        //    var response = await _httpClient.SendAsync(request);
        //    string content = await response.Content.ReadAsStringAsync();

        //    Console.WriteLine($"🆙 Upload Status: {(int)response.StatusCode}");
        //    Console.WriteLine(content);

        //    return content;
        //}

        public async Task<string> UploadProductFileAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                throw new ArgumentException("File URL cannot be empty", nameof(fileUrl));

            // Optional: Prüfen, ob Datei erreichbar ist
            //var checkClient = new HttpClient();
            //var response = await checkClient.GetAsync(fileUrl);
            //if (!response.IsSuccessStatusCode)
            //{
            //    throw new FileNotFoundException("The file could not be accessed or found at the given URL.");
            //}

            string path = "/v2/product-data/import-files";
            string method = "POST";
            var body = JsonSerializer.Serialize(new { url = fileUrl });

            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string fullUrl = $"https://sellerapi.kaufland.com{path}";
            string signature = SignHmacSha256Hex($"{method}\n{fullUrl}\n{body}\n{timestamp}", _secretKey);

            var request = new HttpRequestMessage(HttpMethod.Post, fullUrl) // FIXED
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("Shop-Client-Key", _apiKey);
            request.Headers.Add("Shop-Timestamp", timestamp.ToString());
            request.Headers.Add("Shop-Signature", signature);
            request.Headers.Add("User-Agent", "KauflandUploader");

            var apiResponse = await _httpClient.SendAsync(request);
            return await apiResponse.Content.ReadAsStringAsync();
        }


        public void WriteCsvFileKauflandStyle(List<ProductDTO> products,string filePath)
        {

            List<KauflandProductDto> KauflandProducts = new List<KauflandProductDto>();
            foreach(var product in products)
            {
                KauflandProducts.Add(MapProductDtoToKauflandProductDto(product));
            }
            using var writer = new StreamWriter(filePath, false, new UTF8Encoding(true)); // UTF-8 with BOM
            using var csv = new CsvWriter(writer, new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                Encoding = Encoding.UTF8
            });

            csv.WriteRecords(products);

            Console.WriteLine("✅ Kaufland CSV file saved at: " + filePath);
        }




        public static KauflandProductDto MapProductDtoToKauflandProductDto(ProductDTO productDto)
        {
            // Create a new KauflandProductDto and map fields from ProductDto
            var kauflandProduct = new KauflandProductDto
            {
                Id = 0, // You can set this if you have a way to get product IDs
                Title = productDto.Name,
                Eans = new List<string> { productDto.Sku }, // Assuming SKU maps to EAN
                Manufacturer = productDto.ManufacturerName, // Assuming brand is manufacturer
                Url = $"{productDto.Website}", // Construct the product URL (can be modified)
                Category = new KauflandCategoryDto // You'll need to define how to map categories
                {
                    // Map Category (you might need to create a category logic or mapping based on your system)
                    Id = productDto.CategoryId ?? 0, // This is just a placeholder
                    Name = "Default Category" // Placeholder, adjust based on your logic
                }
            };

            return kauflandProduct;
        }


        public async Task<string> UpdateProductStockAsync(string sku, int stock)
        {
            string path = $"/v2/listings/{sku}";
            var body = new { stock };
            string jsonBody = JsonSerializer.Serialize(body);
            return await SendRequestAsync(HttpMethod.Patch, path, "", jsonBody);
        }

        //public async Task<string> GetAllProductsAsync(int limit = 50, int offset = 0)
        //{
        //    string path = "/v2/listings";
        //    string query = $"limit={limit}&offset={offset}";
        //    var request = CreateSignedRequest(System.Net.Http.HttpMethod.Get, path, query);
        //    return await SendRequestAsync(request);
        //}

        #endregion

        #region ✅ CATEGORIES

        public async Task<string> GetCategoriesAsync()
        {
            string path = "/v2/categories";
            string query = "storefront=de";
            var request = CreateSignedRequest(System.Net.Http.HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }

        #endregion

        #region ✅ CUSTOMERS

        public async Task<string> GetCustomersAsync(int limit = 50, int offset = 0)
        {
            string path = "/v2/customers";
            string query = $"limit={limit}&offset={offset}";
            var request = CreateSignedRequest(System.Net.Http.HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }

        #endregion


        #region ✅ ORDERS

        public async Task<string> GetAllOrdersAsync(int limit = 50, int offset = 0)
        {
            string path = "/v2/orders";
            string query = $"limit={limit}&offset={offset}";
            var request = CreateSignedRequest(System.Net.Http.HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }
        public async Task<string> GetOrderUnitsAsync(string status = "need_to_be_sent", int limit = 50, int offset = 0)
        {
            string path = "/v2/order-units";
            string query = $"status={status}&limit={limit}&offset={offset}";
            var request = CreateSignedRequest(System.Net.Http.HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }


        #endregion

        private async Task<string> SendRequestAsync(HttpMethod method, string path, string query = "", string body = "")
        {
            try
            {
                long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string fullUri = $"{_httpClient.BaseAddress}{path}?{query}";
                string signature = SignHmacSha256Hex($"${method.Method}\n{fullUri}\n{body}\n{timestamp}", _secretKey);

                var request = new HttpRequestMessage(method, fullUri)
                {
                    Content = string.IsNullOrEmpty(body) ? null : new StringContent(body, Encoding.UTF8, "application/json")
                };

                request.Headers.Add("Shop-Client-Key", _apiKey);
                request.Headers.Add("Shop-Timestamp", timestamp.ToString());
                request.Headers.Add("Shop-Signature", signature);
                request.Headers.Add("User-Agent", "YourApp");

                var response = await _httpClient.SendAsync(request);
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in API request: {ex.Message}");
                return null;
            }
        }
        //public async Task SyncProductsToKauflandAsync()
        //{
        //    var productServices = new PostgresService();

        //    List<Product> products = productServices.GetAllProducts().Where(s => s.SKU.ToLower() == "496766757".ToLower()) .ToList();
        //    string bmecatXml = BmecatGenerator.Generate(products);
        //    string fileName = "bmecat_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xml"; 

        //    KauflandSftpUploader sftpUploader = new KauflandSftpUploader();
        //    sftpUploader.UploadFile(bmecatXml, fileName); 

        //    Console.WriteLine($"✅ BMEcat file uploaded to Kaufland: {fileName}");
        //}
        public async Task<string> GetUnitsAsync()
        {
            string path = "/v2/units";
            string query = "storefront=de"; 
            var request = CreateSignedRequest(HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }

        public async Task<string> GetProductByIdAsync(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be null or empty.", nameof(productId));

            string path = $"/v2/products/{productId}";
            string query = "storefront=de"; 

            var request = CreateSignedRequest(HttpMethod.Get, path, query);
            return await SendRequestAsync(request);
        }



    }

}