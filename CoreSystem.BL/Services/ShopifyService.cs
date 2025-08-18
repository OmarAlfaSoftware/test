using CoreSystem.DAL.Context;
using CoreSystem.Shared.Config;
using CoreSystem.Shared.DTOs;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static CoreSystem.Shared.Config.MarketplaceAuthSettings;

namespace CoreSystem.BL.Services
{
    public class ShopifyService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly CategoryService _CategoryService;
        private readonly SupplierServices _SupplierServices;
        public ShopifyService(HttpClient client, SupplierServices supplierServices,CategoryService categoryService)
        {
            //_client = new HttpClient
            //{
            //    BaseAddress = new Uri($"https://{storeDomain}/admin/api/2024-04/")
            //};

            //_client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", accessToken);
            //_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _client = client;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            _SupplierServices = supplierServices;
            _CategoryService = categoryService;
        }

        private void ConfigureHttp(ShopifyAccountDTO acc)
        {
            _client.BaseAddress = new Uri($"https://{acc.StoreName}/admin/api/2024-04/");
            _client.DefaultRequestHeaders.Remove("X-Shopify-Access-Token");
            _client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", acc.ApiToken);
        }

        public void ConfigureHttpForNewClient(HttpClient client, ShopifyAccountDTO acc)
        {
            client.BaseAddress = new Uri($"https://{acc.StoreName}/admin/api/2024-04/");
            client.DefaultRequestHeaders.Remove("X-Shopify-Access-Token");
            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", acc.ApiToken);
        }

        public async Task<(List<ShopifyProductDto>, List<string>)> GetAllProductsAsync(ShopifyAccountDTO acc,int pageLimit = 250)
        {
            //ConfigureHttp(acc);
            using var client = new HttpClient
            {
                BaseAddress = new Uri($"https://{acc.StoreName}")
            };
            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", acc.ApiToken);
            var allProducts = new List<ShopifyProductDto>();
            var uniqueVendors = new HashSet<string>();
            //string? nextPageUrl = $"{_client.BaseAddress}products.json?limit={pageLimit}";
            string? nextPageUrl = $"admin/api/2024-07/products.json?limit={pageLimit}";
            while (!string.IsNullOrEmpty(nextPageUrl))
            {
                var response = await client.GetAsync(nextPageUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ShopifyProductResponse>(json, _jsonOptions);
                var products = result?.Products ?? new List<ShopifyProductDto>();
                foreach (var product in products)
                {
                    product.AccountId = acc.Id;
                    product.MarketplaceId = acc.MarketplaceTypeId;
                }
                allProducts.AddRange(products);
                foreach (var vendor in products.Select(p => p.Vendor).Where(v => !string.IsNullOrWhiteSpace(v)))
                    uniqueVendors.Add(vendor.Trim());

                if (response.Headers.TryGetValues("Link", out var linkHeader))
                {
                    var link = linkHeader.FirstOrDefault();
                    if (link != null && link.Contains("rel=\"next\""))
                    {
                        var start = link.IndexOf("<") + 1;
                        var end = link.IndexOf(">");
                        nextPageUrl = link.Substring(start, end - start);
                    }
                    else
                    {
                        nextPageUrl = null;
                    }
                }
                else
                {
                    nextPageUrl = null;
                }
            }

            return (allProducts, uniqueVendors.ToList());
        }



        public async Task<List<shopfiyOrderDto>> GetAllOrdersAsync(ShopifyAccountDTO acc , int pageLimit = 250)
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri($"https://{acc.StoreName}/admin/api/2023-10/") // ✅ add version
            };

            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", acc.ApiToken);
            var allOrders = new List<shopfiyOrderDto>();
            string? nextPageUrl = $"orders.json?limit={pageLimit}&status=any";

            while (!string.IsNullOrEmpty(nextPageUrl))
            {
                var response = await client.GetAsync(nextPageUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Shopify Orders Json        ", json);
                var result = JsonSerializer.Deserialize<ShopifyOrderResponse>(json, _jsonOptions);
                var orders = result?.Orders ?? new List<shopfiyOrderDto>();
                foreach (var order in orders)
                {
                    order.AccountId = acc.Id;
                    order.MarketplaceId = acc.MarketplaceTypeId;
                }
                allOrders.AddRange(orders);

                // Check for next page in Link header
                if (response.Headers.TryGetValues("Link", out var linkHeader))
                {
                    var link = linkHeader.FirstOrDefault();
                    if (link != null && link.Contains("rel=\"next\""))
                    {
                        var start = link.IndexOf('<') + 1;
                        var end = link.IndexOf('>');
                        var fullUrl = link.Substring(start, end - start);

                        // Convert full URL to relative if needed
                        var baseUri = _client.BaseAddress?.ToString();
                        nextPageUrl = fullUrl.StartsWith(baseUri)
                            ? fullUrl.Substring(baseUri.Length)
                            : fullUrl;
                    }
                    else
                    {
                        nextPageUrl = null;
                    }
                }
                else
                {
                    nextPageUrl = null;
                }
            }

            return allOrders;
        }


        public async Task<List<ShopfiyCustomer>> GetAllCustomersAsync(ShopifyAccountDTO acc , int pageLimit = 250)
        {
            string baseUrl = $"https://{acc.StoreName}/admin/api/2024-07/";  // Ensure you're using the correct version (2024-07 in this case)

            // Create HttpClient and set the base URL
            using var client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };

            // Adding the Shopify API access token to the headers
            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", acc.ApiToken);
            var allCustomers = new List<ShopfiyCustomer>();
            string? nextPageUrl = $"customers.json?limit={pageLimit}&fields=id,first_name,last_name,email,default_address";

            while (!string.IsNullOrEmpty(nextPageUrl))
            {
                var response = await client.GetAsync(nextPageUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ShopifyCustomerResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var customers = result?.Customers ?? new List<ShopfiyCustomer>();

                foreach (var customer in customers)
                {
                    customer.AccountId = acc.Id;
                    customer.MarketplaceId = acc.MarketplaceTypeId;
                }
                allCustomers.AddRange(customers);

                // Show for debug
                foreach (var customer in customers)
                {
                    Console.WriteLine($"Customer: {customer.FirstName} {customer.LastName} - {customer.Email}");
                }

                // Handle pagination via Link header
                if (response.Headers.TryGetValues("Link", out var linkHeader))
                {
                    var link = linkHeader.FirstOrDefault();
                    if (link != null && link.Contains("rel=\"next\""))
                    {
                        var start = link.IndexOf('<') + 1;
                        var end = link.IndexOf('>');
                        var fullUrl = link.Substring(start, end - start);

                        // Remove base URL if needed
                        var baseUri = _client.BaseAddress?.ToString();
                        nextPageUrl = fullUrl.StartsWith(baseUri)
                            ? fullUrl.Substring(baseUri.Length)
                            : fullUrl;
                    }
                    else
                    {
                        nextPageUrl = null;
                    }
                }
                else
                {
                    nextPageUrl = null;
                }
            }

            return allCustomers;
        }



        public async Task<bool> CreateProductAsync(ShopifyAccountDTO acc , ShopifyProductDto product)
        {
            ConfigureHttp(acc);
            var payload = new ShopifyProductRequest { Product = product };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("products.json", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"✅ Product '{product.Title}' created successfully.");
                return true;
            }
            else
            {
                Console.WriteLine($"❌ Failed to create product: {response.StatusCode}");
                Console.WriteLine(responseBody);
                return false;
            }
        }


        public async Task<List<string>> FetchShopifyCollectionsAsync(ShopifyAccountDTO acc)
        {
            ConfigureHttp(acc);
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", MarketplaceAuthSettings.Shopify.ApiToken);

            var response = await client.GetAsync($"https://${MarketplaceAuthSettings.Shopify.StoreName}/admin/api/2024-10/custom_collections.json");
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);

            var collections = new List<string>();

            if (doc.RootElement.TryGetProperty("custom_collections", out var collArray))
            {
                foreach (var coll in collArray.EnumerateArray())
                {
                    if (coll.TryGetProperty("title", out var titleProp))
                    {
                        var title = titleProp.GetString();
                        if (!string.IsNullOrWhiteSpace(title))
                            collections.Add(title);
                    }
                }
            }

            return collections;
        }


        //public async Task LoadShopifyCategoriesFromJsonAsync(string filePath)
        //{
        //    var _service = new OdooMiddlewareService(new OdooJsonRpcConnector(
        //        "http://localhost:8069", "odoo", "omniashehata36@gmail.com", "9ivu-2gbi-t3jd"));
        //    var _categoriesService = new CategoryService();

        //    var json = await File.ReadAllTextAsync(filePath);
        //    var result = JsonSerializer.Deserialize<ShopifyTaxonomyRoot>(json, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });

        //    // Step 1: Build dictionary from Full_Name parts
        //    var flatList = result?.Verticals.SelectMany(v => v.Categories ?? new List<ShopifyCategory>()).ToList() ?? new();
        //    var categoryDict = flatList.ToDictionary(c => c.Full_Name, c => c);

        //    // Step 2: Build tree structure from Full_Name
        //    foreach (var category in flatList)
        //    {
        //        var parts = category.Full_Name.Split(" > ").ToList();
        //        if (parts.Count > 1)
        //        {
        //            var parentPath = string.Join(" > ", parts.Take(parts.Count - 1));
        //            if (categoryDict.TryGetValue(parentPath, out var parent))
        //            {
        //                category.Parent_Id = parent.Id;
        //                parent.Children ??= new List<ShopifyCategory>();
        //                parent.Children.Add(category);
        //            }
        //        }
        //    }

        //    var rootCategories = flatList.Where(c => string.IsNullOrEmpty(c.Parent_Id)).ToList();

        //    // Step 3: Flatten the tree into ordered list
        //    var allCategories = new List<ShopifyCategory>();
        //    foreach (var root in rootCategories)
        //    {
        //        FlattenCategoriesRecursive(root, null, 0, allCategories);
        //    }

        //    var idMap = new Dictionary<string, int>();
        //    var authenticated = await _service.AuthenticateAsync();
        //    if (!authenticated)
        //    {
        //        Console.WriteLine("❌ Authentication to Odoo failed.");
        //        return;
        //    }

        //    foreach (var category in allCategories)
        //    {
        //        int? upperCategoryId = null; // correct: no parent means root

        //        if (!string.IsNullOrWhiteSpace(category.Parent_Id) && idMap.ContainsKey(category.Parent_Id))
        //        {
        //            upperCategoryId = idMap[category.Parent_Id];
        //        }

        //        var existing = _categoriesService.GetByNameAndParentIdAsync(category.Name, upperCategoryId ?? 0);
        //        if (existing != null)
        //        {
        //            Console.WriteLine($"⏭️ Skipped existing category: {category.Name} (DB ID: {existing.OdooId})");
        //            idMap[category.Id] = existing.OdooId ?? 0;
        //            continue;
        //        }

        //        var fields = new Dictionary<string, object>
        //        {
        //            { "name", category.Name }
        //        };

        //        if (upperCategoryId.HasValue && upperCategoryId.Value > 0)
        //        {
        //            fields["parent_id"] = upperCategoryId.Value;
        //        }

        //        var recordId = await _service.CreateRecordAsync("product.category", fields);

        //        if (recordId.HasValue && recordId.Value > 0)
        //        {
        //            try
        //            {
        //                await _categoriesService.AddAsync(new Shared.DTOs.CategoryDto
        //                {
        //                    Name = category.Name,
        //                    UpperCategoryId = upperCategoryId ?? 0,
        //                    OdooId = recordId.Value
        //                });

        //                Console.WriteLine($"✅ Created: {category.Name} (Odoo ID: {recordId.Value})");
        //                idMap[category.Id] = recordId.Value;
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"⚠️ Insert failed for {category.Name}: {ex.Message}");
        //            }
        //        }
        //        else
        //        {
        //            Console.WriteLine($"❌ Failed to create: {category.Name} in Odoo");
        //        }
        //    }

        //}


        private void FlattenCategoriesRecursive(ShopifyCategory category, string? parentId, int level, List<ShopifyCategory> all)
        {
            category.Parent_Id = parentId;
            category.Level = level;
            all.Add(category);

            if (category.Children != null)
            {
                foreach (var child in category.Children)
                {
                    FlattenCategoriesRecursive(child, category.Id, level + 1, all);
                }
            }
        }


        public async Task<ShopifyLocation> GetDefaultLocationAsync(ShopifyAccountDTO account)
        {
            var defaultLocation = new ShopifyLocation();

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", account.ApiToken);

                // Fetch locations from Shopify store
                var response = await client.GetAsync($"https://{account.StoreName}/admin/api/2024-07/locations.json");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var locations = JsonSerializer.Deserialize<List<ShopifyLocation>>(json);

                    // Assuming the first location in the list is the default location.
                    // You can adapt this if you have a different way of determining the default location.
                    defaultLocation = locations?.FirstOrDefault(location => location.IsDefault) ?? locations?.FirstOrDefault();
                }
                else
                {
                    Console.WriteLine($"Failed to fetch locations for store: {account.StoreName}");
                }
            }

            return defaultLocation;
        }



        public async Task<(bool Success, object ShopifyProduct, string ErrorMessage)> CreateShopifyProductAsync(ProductDTO product)
        {
            try
            {
                var Supplier = await _SupplierServices.GetByIdAsync(product.SupplierId);
                var category = await _CategoryService.GetByIdAsync(product.CategoryId ?? 0);
                var newShopifyProduct = new
                {
                    product = new
                    {
                        title = product.Name,
                        body_html = product.Description ?? product.ShortDescription,
                        vendor = Supplier?.Name,
                        product_type = category?.Name,
                        variants = new[]
                        {
                            new {
                                price = product.NetPrice,
                                sku = product.Sku,
                                barcode = product.GTIN ?? "",
                                inventory_quantity = product.Quantity,
                                inventory_management = "shopify",        
                                inventory_policy = "deny"
                            }
                       }
                    }
                };

                var json = JsonSerializer.Serialize(newShopifyProduct);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync("/admin/api/2023-07/products.json", content);
                response.EnsureSuccessStatusCode();

                var created = await response.Content.ReadAsStringAsync();
                return (true, JsonSerializer.Deserialize<object>(created), null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool Success, object ShopifyProduct, string ErrorMessage)> UpdateShopifyProductAsync(ShopifyAccountDTO acc , long productId, ProductDTO product)
        {
            try
            {
                ConfigureHttp(acc);
                var Supplier = await _SupplierServices.GetByIdAsync(product.SupplierId);
                var updatedShopifyProduct = new
                {
                    product = new
                    {
                        title = product.Name,
                        body_html = product.Description ?? "",
                        vendor = Supplier?.Name,
                        product_type = _CategoryService.GetByIdAsync(product.CategoryId ?? 0),
                        variants = new[]
                        {
                            new {
                                price = product.NetPrice,
                                sku = product.Sku,
                                barcode = product.GTIN ?? "",
                                inventory_quantity = product.Quantity
                            }
                       }
                    }
                };
                long shopifyProductId;
                if (!long.TryParse(product.Sku, out shopifyProductId))
                {
                    throw new InvalidOperationException($"SKU '{product.Sku}' is not a valid numeric ID.");
                }
                var json = JsonSerializer.Serialize(updatedShopifyProduct);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"/admin/api/2023-07/products/{shopifyProductId}.json", content);
                response.EnsureSuccessStatusCode();

                var updated = await response.Content.ReadAsStringAsync();
                return (true, JsonSerializer.Deserialize<object>(updated), null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateCustomerInShopifyAsync(CustomerDTO customer)
        {
            try
            {
                // You must store Shopify Customer ID somewhere.
                // Here, assume `CustomerNumber` is the Shopify Customer ID.
                var shopifyId = customer.CustomerNumber;

                var shopifyCustomer = new
                {
                    customer = new
                    {
                        id = shopifyId,
                        first_name = customer.CustomerName,
                    }
                };
                long shopifyProductId;
                if (!long.TryParse(customer.CustomerNumber, out shopifyProductId))
                {
                    throw new InvalidOperationException($"SKU '{customer.CustomerNumber}' is not a valid numeric ID.");
                }
                var json = JsonSerializer.Serialize(shopifyCustomer);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PutAsync($"/admin/api/2023-07/customers/{shopifyProductId}.json", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, $"Shopify error: {error}");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }


        public async Task<(bool Success, string ShopifyCustomerId, string ErrorMessage)> CreateCustomerInShopifyAsync(CustomerDTO customer)
        {
            try
            {
                var shopifyCustomer = new
                {
                    customer = new
                    {
                        first_name = customer.CustomerName,
                        verified_email = true
                    }
                };

                var json = JsonSerializer.Serialize(shopifyCustomer);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Example: Shopify API URL for customer creation
                var response = await _client.PostAsync($"/admin/api/2023-07/customers.json", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, null, $"Shopify error: {error}");
                }

                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

                // Extract Shopify customer ID:
                string shopifyId = result.GetProperty("customer").GetProperty("id").GetRawText();

                return (true, shopifyId, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool Success, string ErrorMessage)> DeleteCustomerInShopifyAsync(string shopifyCustomerId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(shopifyCustomerId))
                    return (false, "Shopify customer ID is required.");

                // Shopify API: DELETE /admin/api/2023-07/customers/{customer_id}.json
                var response = await _client.DeleteAsync($"/admin/api/2023-07/customers/{shopifyCustomerId}.json");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, $"Shopify error: {error}");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }

}
