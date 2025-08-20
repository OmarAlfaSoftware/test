using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.enums;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services.Odoo
{
    public class ProductAndCategoriesServices
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        public readonly OdooService _odoo;
        private readonly OrdersServices ordersServices;
        private readonly OdooAccountsRepository _odooAccountsRepository;
        public readonly CategoryService _categoriesService;
        public readonly ProductService _productService;
        public readonly SuppliersAndCustomersServices _suppliersAndCustomersService;
        private readonly CustomerService _customerService;
        private readonly CustomerAddressService _customerAddressService;
        private readonly ProductStockService _productStockService;
        public ProductAndCategoriesServices(IMapper mapper, IConfiguration config, OdooService odoo, OrdersServices ordersServices, OdooAccountsRepository odooAccountsRepository, CategoryService categoryService, ProductService productService, SuppliersAndCustomersServices suppliersAndCustomersService, CustomerService customerService, CustomerAddressService customerAddressService, ProductStockService productStockService)
        {
            _mapper = mapper;
            _config = config;
            _odoo = odoo;
            this.ordersServices = ordersServices;
            _odooAccountsRepository = odooAccountsRepository;
            _categoriesService = categoryService;
            _productService = productService;
            _suppliersAndCustomersService = suppliersAndCustomersService;
            _customerService = customerService;
            _customerAddressService = customerAddressService;
            _productStockService = productStockService;
        }



        public async Task<bool> OdooProductsAndCategories()
        {
            licenseServices.LoadConfiguration(_config);
            var validLicense = licenseServices.pruefeProductKey(
                _config["WawiHost:LicenseKey"],
                _config["WawiHost:Email"]
            );
            if (!validLicense)
            {
                return false;
            }

            //await _odoo.InitializeAsync();
            await _odoo.EnsureConfiguredAsync();

            var odooAccount = (await _odooAccountsRepository.GetAllAsync()).FirstOrDefault();
            try
            {
                if (odooAccount == null)
                {
                    return false;
                }
                bool authenticated = await _odoo.AuthenticateAsync();
                if (!authenticated)
                {
                    return false;
                }
                else
                {
                    if (odooAccount.SyncProducts == true)
                    {

                        ////Import categories
                        var odooCategories = await _odoo.CallMethodAsync("product.category", "search_read", new object[]
                        {
                                    new object[] { },
                                    new string[] { "id", "name", "parent_id" }
                        });

                        var existingCategoryOdooIds = await _categoriesService.GetAllOdooCategoryIdsAsync();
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
                                                            ? (await _categoriesService.GetCategoryIdByOdooReferenceAsync(parent[0].GetInt32()) ?? null)
                                                            : null
                                    };
                                    newCategories.Add(category);
                                }
                            }
                        }

                        foreach (var category in newCategories)
                            await _categoriesService.CreateCategoryAsync(category);


                        var products = await GetAllOdooTemplatesWithVariantsAsync();
                        foreach (var product in products)
                        {
                            if (!await _productService.ProductExistsBySKUAsync(product.Sku))
                            {
                                if (product.SupplierId == 0 || product.SupplierId == null)
                                {
                                    var supplierId = await _suppliersAndCustomersService.GetOrCreateSupplierAsync("OdooSupplier");
                                    product.SupplierId = supplierId;
                                }
                                if ((product.CategoryId == 0 || product.CategoryId == null))
                                {
                                    product.CategoryId = await GetOrCreateCategoryAsync("OdooCategory");
                                }
                                await _productService.CreateProductwithoutOdooAsync(product);
                            }
                        }
                        return true;

                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


        public async Task<List<ProductDTO>> GetAllOdooTemplatesWithVariantsAsync()
        {
            //if (stoppingToken.IsCancellationRequested)
            //    return new List<ProductDTO>();

            //using var scope = _scopeFactory.CreateScope();

            //var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
            //await _odoo.InitializeAsync();


            var products = new List<ProductDTO>();

            //bool authenticated = await _odoo.AuthenticateAsync();
            //if (!authenticated)
            //{
            //    return products;
            //}

            // 1. Get all product templates
            var templateResult = await _odoo.CallMethodAsync("product.template", "search_read", new object[]
            {
                new object[] {},
                new string[] { "id", "name", "default_code", "barcode", "list_price", "standard_price", "product_variant_ids" }
            });

            if (!templateResult.HasValue) return products;

            // 2. Collect all variant IDs
            var allVariantIds = new List<int>();
            var templateMap = new Dictionary<int, JsonElement>();

            foreach (var template in templateResult.Value.EnumerateArray())
            {
                int templateId = template.GetProperty("id").GetInt32();
                templateMap[templateId] = template;

                if (template.TryGetProperty("product_variant_ids", out var variantIdsArray))
                {
                    foreach (var id in variantIdsArray.EnumerateArray())
                    {
                        allVariantIds.Add(id.GetInt32());
                    }
                }
            }

            // 3. Load full product.product (variants)
            var variantResult = await _odoo.CallMethodAsync("product.product", "read", new object[]
            {
                allVariantIds.ToArray(),
                new string[] { "id", "name", "default_code", "barcode", "product_template_attribute_value_ids", "product_tmpl_id", "lst_price", "qty_available" }
            });

            if (!variantResult.HasValue) return products;

            // 4. Collect attribute value IDs
            var attributeValueIds = new HashSet<int>();
            var variantList = new List<JsonElement>();

            foreach (var variant in variantResult.Value.EnumerateArray())
            {
                variantList.Add(variant);
            }

            // 5. Load full attribute values with attribute names
            var attributeMap = new Dictionary<int, (string Attribute, string Value)>();

            if (attributeValueIds.Any())
            {
                var attributeResult = await _odoo.CallMethodAsync("product.template.attribute.value", "read", new object[]
                {
                    attributeValueIds.ToArray(),
                    new string[] { "id", "name", "attribute_id" }
                });

                if (attributeResult.HasValue)
                {
                    foreach (var attr in attributeResult.Value.EnumerateArray())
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

            // 6. Build products with variants
            foreach (var templateEntry in templateMap.Values)
            {
                var templateId = templateEntry.GetProperty("id").GetInt32();

                var templateName = templateEntry.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String
                                    ? nameProp.GetString()
                                    : ""; // Default to empty string if not found or not a string
                                          // Leave template SKU only if there is no variant
                                          // Default to empty
                string sku = "";

                // If template has only one variant → take template SKU directly
                if (templateEntry.TryGetProperty("product_variant_ids", out var variantIdsArray))
                {
                    if (variantIdsArray.GetArrayLength() == 1)
                    {
                        if (templateEntry.TryGetProperty("default_code", out var skuProp) && skuProp.ValueKind == JsonValueKind.String)
                        {
                            sku = skuProp.GetString();
                        }
                    }
                    else if (variantIdsArray.GetArrayLength() > 1)
                    {
                        // Multiple variants → take the first variant's SKU
                        var firstVariantId = variantIdsArray[0].GetInt32();
                        var firstVariant = variantList.FirstOrDefault(v => v.GetProperty("id").GetInt32() == firstVariantId);

                        if (firstVariant.ValueKind != JsonValueKind.Undefined &&
                            firstVariant.TryGetProperty("default_code", out var vsku) &&
                            vsku.ValueKind == JsonValueKind.String)
                        {
                            sku = vsku.GetString();
                        }
                    }
                }

                //var barcode = templateEntry.TryGetProperty("barcode", out var barcodeProp) && barcodeProp.ValueKind == JsonValueKind.String
                //              ? barcodeProp.GetString() ?? "" // Default to empty string if null or empty
                //              : ""; // Default to empty string if property is missing or not a string

                var barcode = templateEntry.TryGetProperty("barcode", out var barcodeProp)
                            ? (barcodeProp.ValueKind == JsonValueKind.String
                                ? barcodeProp.GetString()
                                : (barcodeProp.ValueKind == JsonValueKind.True 
                                //|| sku.ValueKind == JsonValueKind.False
                                    ? string.Empty
                                    : ""))
                            : "";

                var price = templateEntry.TryGetProperty("list_price", out var priceProp) && priceProp.ValueKind == JsonValueKind.Number
                            ? priceProp.GetDouble()
                            : 19.99; // Default to 19.99 if not found or not a valid number

                var product = new ProductDTO
                {
                    OdooId = templateId,
                    Name = templateName,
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

                    int odooId = variant.GetProperty("id").GetInt32();
                    var variantDto = new VariantDto
                    {
                        OdooId = odooId,
                        Name = variant.GetProperty("name").GetString() ?? "",

                        // Handling Sku (default_code)
                        Sku = variant.TryGetProperty("default_code", out var vsku)
                                ? (vsku.ValueKind == JsonValueKind.String
                                    ? vsku.GetString()
                                    : (vsku.ValueKind == JsonValueKind.True || vsku.ValueKind == JsonValueKind.False
                                        ? string.Empty
                                        : ""))
                                : "",  // Default to empty string if property is missing or invalid type

                        // Handling Barcode
                        Barcode = variant.TryGetProperty("barcode", out var vbc)
                                    ? (vbc.ValueKind == JsonValueKind.String
                                        ? vbc.GetString()
                                        : (vbc.ValueKind == JsonValueKind.True || vbc.ValueKind == JsonValueKind.False
                                            ? string.Empty
                                            : string.Empty))
                                    : string.Empty,  // Default to empty string if property is missing or invalid type

                        // Handling PriceWithTax
                        NetPrice = variant.TryGetProperty("lst_price", out var vprice) && vprice.ValueKind == JsonValueKind.Number
                                    ? (decimal)vprice.GetDouble()
                                    : 0m,  // Default to 0 if not found or not a valid number

                        // Handling Quantity
                        Quantity = variant.TryGetProperty("qty_available", out var qty) && qty.ValueKind == JsonValueKind.Number
                                    ? (int)qty.GetDouble()
                                    : 0,  // Default to 0 if not found or not a valid number

                        Attributes = attrDict,
                        VariantsAttributes = attrItems
                    };



                    product.Variants.Add(variantDto);
                }

                products.Add(product);
            }

            return products;
        }


        private async Task<int> GetOrCreateCategoryAsync(string categoryName)
        {

            var existingCategory = await _categoriesService.GetByNameAsync(categoryName);
            if (existingCategory != null)
            {
                return existingCategory.ProductCategoryId;
            }

            var category = new CategoryDto { Name = categoryName };

            var response = await _categoriesService.CreateCategoryAsync(category); // Use the service to create category
            if (response > 0)
            {
                return response;
            }
            else
            {

                return 0; // fallback: you may handle it differently
            }
        }



        public async Task<bool> SendDataToOdooFromDatabaseAsync()
        {
            var odooAccount = (await _odooAccountsRepository.GetAllAsync()).FirstOrDefault();
            try
            {
                if (odooAccount == null)
                {
                    return false;
                }
                bool authenticated = await _odoo.AuthenticateAsync();
                if (!authenticated)
                {
                    return false;
                }
                else
                {

                    await _odoo.EnsureConfiguredAsync();
                    if (!await _odoo.AuthenticateAsync())
                        throw new Exception("Authentication to Odoo failed");
                    // 🟢 FIX 1: Materialize to avoid EF Core concurrency issues
                    //var suppliers = (await _supplierService.GetAllAsync()).ToList();
                    var customers = _customerService.GetAllMpCustomersNotInOdoo().ToList();

                    //// ✅ Sync Suppliers
                    //foreach (var supplier in suppliers)
                    //{
                    //    try
                    //    {
                    //        var odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
                    //        {
                    //            Name = supplier.Name,
                    //            Email = null,
                    //            Phone = null,
                    //            SupplierRank = 1, 
                    //            CustomerRank = 0
                    //        });

                    //        if (odooPartner != null && odooPartner.Id > 0)
                    //        {
                    //            await _supplierService.UpdateOdooPartnerIdAsync(supplier.Id, odooPartner.Id ?? 0);
                    //            _logger.LogInformation("✅ Synced Supplier {Name} to Odoo (ID: {Id})", supplier.Name, odooPartner.Id);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        _logger.LogError(ex, "❌ Failed to sync supplier {Name} to Odoo", supplier.Name);
                    //    }
                    //}

                    // ✅ Sync Customers
                    foreach (var customer in customers)
                    {
                        try
                        {
                            var fullName = $"{customer.CustomerName}".Trim();

                            var odooPartner = await _odoo.FindOrCreatePartnerAsync(new OdooPartner
                            {
                                Name = fullName,
                                SupplierRank = 0,
                                CustomerRank = 1
                            });

                            if (odooPartner != null && odooPartner.Id > 0)
                            {
                                // Update our DB
                                await _customerService.UpdateOdooPartnerIdAsync(customer.CustomerId, odooPartner.Id ?? 0);

                                // Sync each address
                                foreach (var addr in customer.CustomerAddresses
                                                            .Where(a => a.AddressType != null))
                                {
                                    var odooAddressType = (AddressTypes)addr.AddressType;

                                    // Map our AddressTypes enum to Odoo type
                                    var odooTypeString = odooAddressType switch
                                    {
                                        AddressTypes.Delivery => "delivery",
                                        AddressTypes.Invoivce => "invoice",
                                        AddressTypes.Contact => "contact"
                                    };

                                    // Create child contact
                                    var Address = await _odoo.FindOrCreatePartnerAsync(new OdooPartner
                                    {
                                        Name = string.IsNullOrWhiteSpace(addr.CompanyName) ? fullName : addr.CompanyName,
                                        Street = addr.StreetAndHousenumber,
                                        Street2 = addr.AddressAddition,
                                        City = addr.City,
                                        Zip = addr.ZipCode,
                                        Phone = addr.PhoneNumber,
                                        Email = addr.EmailAddress,
                                        Type = odooTypeString,
                                        ParentId = odooPartner.Id,
                                        CustomerRank = 0,
                                        SupplierRank = 0,
                                    });
                                    addr.OdooId = Address?.Id;
                                    await _customerAddressService.UpdateOdooIdAsync(addr.CustomerAddressId, Address.Id ?? 0);
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }

                            BackgroundJob.Schedule(
                    () => ordersServices.SyncDatabaseOrdersToOdooAsync(),
                    TimeSpan.FromMinutes(1)
                );
                    return true;
                    //var products = await _productService.GetProductsNotInOdooAsync();

                    //foreach (var product in products)
                    //{
                    //    try
                    //    {
                    //        int odooId = await _odoo.PushTemplateToOdooAsync(product);

                    //        if (odooId > 0)
                    //        {
                    //            await _productService.UpdateOdooProductIdAsync(product.Sku, odooId);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        Console.WriteLine(ex.ToString());
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


        public async Task<List<(string Sku, double Quantity)>> GetOdooStockBySkuAsync()
        {
            await _odoo.EnsureConfiguredAsync();
            var result = new List<(string Sku, double Quantity)>();

            var variantResult = await _odoo.CallMethodAsync("product.product", "search_read", new object[]
            {
                new object[] {},  // get all
                new string[] { "default_code", "qty_available" }
            });

            if (!variantResult.HasValue)
                return result;

            foreach (var variant in variantResult.Value.EnumerateArray())
            {
                string sku = variant.TryGetProperty("default_code", out var skuProp) && skuProp.ValueKind == JsonValueKind.String
                    ? skuProp.GetString()
                    : null;

                double quantity = variant.TryGetProperty("qty_available", out var qtyProp) && qtyProp.ValueKind == JsonValueKind.Number
                    ? qtyProp.GetDouble()
                    : 0;

                if (!string.IsNullOrWhiteSpace(sku))
                {
                    result.Add((sku, quantity));
                }
            }

            return result;
        }

        public async Task<int?> CreateProductInLocalAndOdoo(ProductDTO p)
        {
            await _odoo.EnsureConfiguredAsync();
            //var content = new StringContent(JsonSerializer.Serialize(p), Encoding.UTF8, "application/json");
            //var response = await _httpClient.PostAsync("http://localhost:5125/api/odooProduct/createWithDetails", content);
            var response = await _productService.CreateProductWithDetailsAsync(p); // Use the service to create product
            if (response.Id == 0)
            {
                //var err = await response.Content.ReadAsStringAsync();
                return null;
            }

            //var responseBody = await response.Content.ReadAsStringAsync();
            //var createdProduct = JsonSerializer.Deserialize<ProductDTO>(responseBody, new JsonSerializerOptions
            //{
            //    PropertyNameCaseInsensitive = true
            //});

            return response?.Id;
        }

        public async Task syncStock()
        {
            await _odoo.EnsureConfiguredAsync();
            if (!await _odoo.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            try
            {
                await _productStockService.SyncStockFromOdooAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString(), "❌ Error during scheduled sync cycle.");
            }


        }


        #region Images
        public async Task<byte[]> DownloadImageBytesFromUrlAsync(string imageUrl)
        {
            using var httpClient = new HttpClient();
            try
            {
                return await httpClient.GetByteArrayAsync(imageUrl);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"❌ Failed to download image: {ex.Message}");
                return Array.Empty<byte>();
            }
        }



        public async Task<(byte[] ImageBytes, string Extension)> DownloadImageAsBytes(string imageUrl)
        {
            using var httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15) // Add timeout
            };

            try
            {
                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

                var ext = System.IO.Path.GetExtension(imageUrl)?.ToLower();
                var extension = ext switch
                {
                    ".jpg" or ".jpeg" => ".jpg",
                    ".png" => ".png",
                    ".gif" => ".gif",
                    _ => ".jpg"
                };

                return (imageBytes, extension);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"❌ Failed to download image from {imageUrl}: {ex.Message}");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine($"⏱️ Timeout when trying to download image from {imageUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Unexpected error for {imageUrl}: {ex.Message}");
            }

            // Return default empty image if failed
            return (Array.Empty<byte>(), ".jpg");
        }
        #endregion
    }
}
