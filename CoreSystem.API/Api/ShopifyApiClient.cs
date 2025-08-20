
using CoreSystem.Shared.Config;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OdooIntegrationMiddleware.Api
{
    public class ShopifyApiClient :ControllerBase
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly HttpClient _restClient;
        private readonly HttpClient _graphQlClient;

        private readonly Dictionary<string, string> _categoryCache = new();

        public ShopifyApiClient()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri($"https://dev-tecsee.myshopify.com/admin/api/2024-04/")
            };

            _client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", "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");
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            _restClient = new HttpClient();
            // Base address for REST Admin API
            _restClient.BaseAddress = new Uri($"https://{MarketplaceAuthSettings.Shopify.StoreName}/admin/api/2024-04/");
            _restClient.DefaultRequestHeaders.Add("X-Shopify-Access-Token", MarketplaceAuthSettings.Shopify.ApiToken);

            _graphQlClient = new HttpClient();
            // GraphQL endpoint is usually fixed
            _graphQlClient.BaseAddress = new Uri($"https://{MarketplaceAuthSettings.Shopify.StoreName}/admin/api/2024-04/graphql.json");
            _graphQlClient.DefaultRequestHeaders.Add("X-Shopify-Access-Token", MarketplaceAuthSettings.Shopify.ApiToken);
        }

        public async Task<(List<ShopifyProductDto>, List<string>)> GetProductsAsync(int limit = 100)
        {
            var response = await _client.GetAsync($"products.json?limit={limit}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ShopifyProductResponse>(json, _jsonOptions);
            var products = result?.Products ?? new List<ShopifyProductDto>();
            var uniqueVendors = products
                   .Where(p => !string.IsNullOrWhiteSpace(p.Vendor))
                   .Select(p => p.Vendor.Trim())
                   .Distinct()
                   .ToList();
            return (products, uniqueVendors);
        }

        public async Task<List<shopfiyOrderDto>> GetOrdersAsync(int limit = 100)
        {
            var response = await _client.GetAsync($"orders.json?limit={limit}&status=any");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ShopifyOrderResponse>(json, _jsonOptions);
            return result?.Orders ?? new List<shopfiyOrderDto>();
        }

        //        public async Task<string?> CreateProductWithCategoryAsync(object rawProduct, string taxonomyCategoryId)
        //        {
        //            var client = new HttpClient();
        //            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", MarketplaceAuthSettings.Shopify.ApiToken);

        //            var graphqlEndpoint = $"https://{MarketplaceAuthSettings.Shopify.StoreName}/admin/api/2024-04/graphql.json";

        //            var query = @"
        //mutation productCreate($input: ProductInput!) {
        //  productCreate(input: $input) {
        //    product {
        //      id
        //      title
        //      category {
        //        id
        //        name
        //      }
        //    }
        //    userErrors {
        //      field
        //      message
        //    }
        //  }
        //}";

        //            var rawJson = JsonSerializer.Serialize(rawProduct);
        //            var productNode = JsonNode.Parse(rawJson)?.AsObject();

        //            if (productNode == null)
        //            {
        //                Console.WriteLine("❌ Failed to parse product into JsonNode.");
        //                return null;
        //            }

        //            // ✅ Fix field names
        //            if (productNode.ContainsKey("body_html"))
        //            {
        //                productNode["descriptionHtml"] = productNode["body_html"];
        //                productNode.Remove("body_html");
        //            }

        //            if (productNode.ContainsKey("product_type"))
        //            {
        //                productNode["productType"] = productNode["product_type"];
        //                productNode.Remove("product_type");
        //            }

        //            if (productNode.ContainsKey("options"))
        //            {
        //                var optionNames = productNode["options"]
        //                    ?.AsArray()
        //                    .Select(o => o?["name"]?.ToString())
        //                    .Where(n => !string.IsNullOrWhiteSpace(n))
        //                    .ToList();

        //                if (optionNames?.Any() == true)
        //                {
        //                    productNode["options"] = JsonSerializer.SerializeToNode(optionNames);
        //                }
        //                else
        //                {
        //                    productNode.Remove("options");
        //                }
        //            }

        //            if (productNode.ContainsKey("variants"))
        //            {
        //                var cleanedVariants = new JsonArray();

        //                foreach (var variant in productNode["variants"]?.AsArray() ?? new JsonArray())
        //                {
        //                    var clean = new JsonObject();

        //                    if (variant["price"] != null) clean["price"] = variant["price"];
        //                    if (variant["sku"] != null) clean["sku"] = variant["sku"];
        //                    if (variant["option1"] != null) clean["options"] = new JsonArray(variant["option1"]!.ToString());

        //                    cleanedVariants.Add(clean);
        //                }

        //                productNode["variants"] = cleanedVariants;
        //            }

        //            // ✅ Add category using taxonomyCategoryId
        //            productNode["category"] = new JsonObject
        //            {
        //                ["taxonomyCategoryId"] = taxonomyCategoryId
        //            };

        //            // Build final request
        //            var requestBody = new JsonObject
        //            {
        //                ["query"] = query,
        //                ["variables"] = new JsonObject
        //                {
        //                    ["input"] = productNode
        //                }
        //            };

        //            var content = new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json");
        //            var response = await client.PostAsync(graphqlEndpoint, content);
        //            var responseBody = await response.Content.ReadAsStringAsync();
        //            Console.WriteLine(responseBody);

        //            if (!response.IsSuccessStatusCode || responseBody.Contains("userErrors"))
        //            {
        //                Console.WriteLine($"❌ Product creation failed: {response.StatusCode}");
        //                return null;
        //            }

        //            using var doc = JsonDocument.Parse(responseBody);
        //            var productId = doc.RootElement
        //                .GetProperty("data")
        //                .GetProperty("productCreate")
        //                .GetProperty("product")
        //                .GetProperty("id")
        //                .GetString();

        //            return productId;
        //        }





        [HttpPost("CreateShopifyProduct")]
        public async Task<IActionResult?> CreateProductAndAssignCategoryAsync([FromBody]object rawProduct)
        {
            try
            {
                Console.WriteLine("--- Creating Product via REST ---");
                var payload = JsonContent.Create(new { product = rawProduct });
                var response = await _restClient.PostAsync("products.json", payload);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Failed to create product. Status: {response.StatusCode}");
                    Console.WriteLine($"Response Body: {responseBody}");
                    return null;
                }

                using var doc = JsonDocument.Parse(responseBody);

                if (!doc.RootElement.TryGetProperty("product", out var productElement) ||
                    !productElement.TryGetProperty("id", out var idElement))
                {
                    Console.WriteLine($"❌ Could not find product ID in response: {responseBody}");
                    return null;
                }

                var idValue = idElement.GetInt64();
                var productGid = $"gid://shopify/Product/{idValue}";

                Console.WriteLine($"✅ Product created. GID: {productGid}");

                // ✅ No need for separate category call!
                return Ok(productGid);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                return BadRequest($"Exception: {ex.Message}");
            }
        }


        public async Task<bool> UpdateShopifyProductCategoryAsync(string productGid, string productType)
        {
            Console.WriteLine($"Updating product {productGid} with productType: {productType}...");

            var query = @"
    mutation productUpdate($input: ProductInput!) {
      productUpdate(input: $input) {
        product {
          id
          productType
        }
        userErrors {
          field
          message
        }
      }
    }";

            var variables = new
            {
                input = new
                {
                    id = productGid,
                    productType = productType
                }
            };

            var requestBody = new { query, variables };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            Console.WriteLine($"GraphQL Update Product Payload: {json}");

            var response = await _graphQlClient.PostAsync("", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ GraphQL Product update failed. HTTP Status: {response.StatusCode}");
                Console.WriteLine($"Response Content: {responseContent}");
                return false;
            }

            using var doc = JsonDocument.Parse(responseContent);

            if (doc.RootElement.TryGetProperty("data", out var dataElement) &&
                dataElement.TryGetProperty("productUpdate", out var productUpdateElement) &&
                productUpdateElement.TryGetProperty("userErrors", out var userErrorsElement) &&
                userErrorsElement.EnumerateArray().Any())
            {
                Console.WriteLine("❌ GraphQL 'productUpdate' returned userErrors:");
                Console.WriteLine($"Response Content: {responseContent}");
                foreach (var error in userErrorsElement.EnumerateArray())
                {
                    var field = error.TryGetProperty("field", out var f) ? f.ToString() : "N/A";
                    var message = error.TryGetProperty("message", out var m) ? m.ToString() : "N/A";
                    Console.WriteLine($"  Field: {field}, Message: {message}");
                }
                return false;
            }

            Console.WriteLine("✅ ProductType updated response:\n" + responseContent);
            return true;
        }






        //public async Task<List<ShopifyCategory>> GetCategoriesFromJsonAsync()
        //{
        //    using var stream = File.OpenRead("./shopify_taxonomy.json");
        //    var taxonomy = await JsonSerializer.DeserializeAsync<ShopifyTaxonomyResponse>(stream, _jsonOptions);

        //    var result = new List<ShopifyCategory>();
        //    if (taxonomy?.ProductTaxonomy != null)
        //    {
        //        FlattenTaxonomy(taxonomy.ProductTaxonomy, "", result);
        //    }
        //    return result;
        //}

        //private void FlattenTaxonomy(ShopifyCategory node, string path, List<ShopifyCategory> result)
        //{
        //    string fullPath = string.IsNullOrWhiteSpace(path) ? node.Name : $"{path} > {node.Name}";
        //    result.Add(new ShopifyCategory { Id = node.Id, Name = node.Name, FullPath = fullPath });

        //    if (node.Children != null)
        //    {
        //        foreach (var child in node.Children)
        //        {
        //            FlattenTaxonomy(child, fullPath, result);
        //        }
        //    }
        //}
    }
}
