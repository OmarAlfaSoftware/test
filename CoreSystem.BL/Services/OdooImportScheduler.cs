//using AutoMapper;
//using CoreSystem.BL.Repositories;
//using CoreSystem.DAL.Context.Context;
//using CoreSystem.Shared.DTOs;
//using CoreSystem.Shared.enums;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using OdooMiddleware.Services;
//using System.Collections.ObjectModel;
//using System.Text.Json;

//namespace CoreSystem.BL.Services
//{
//    public class OdooImportScheduler 
//    {
//        private readonly IMapper _mapper;
//        private readonly IConfiguration _config;
//        public readonly OdooService _odoo;
//        private readonly OdooAccountsRepository _odooAccountsRepository;
//        public readonly CategoryService _categoriesService;
//        public readonly ProductService _productService;
//        public OdooImportScheduler( IMapper mapper, IConfiguration config,OdooService odoo , OdooAccountsRepository odooAccountsRepository, CategoryService categoryService , ProductService productService)
//        { 
//            _mapper = mapper;
//            _config = config;
//            _odoo = odoo;
//            _odooAccountsRepository = odooAccountsRepository;
//            _categoriesService = categoryService;
//            _productService = productService;
//        }


//        /// <summary>
//        /// //////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        public async Task<bool> OdooProductsAndCategories()
//        {
//            licenseServices.LoadConfiguration(_config);
//            var validLicense = licenseServices.pruefeProductKey(
//                _config["WawiHost:LicenseKey"],
//                _config["WawiHost:Email"]
//            );
//            if (!validLicense)
//            {
//                return false;
//            }

//            //await _odoo.InitializeAsync();
//            await _odoo.EnsureConfiguredAsync();

//            var odooAccount = (await _odooAccountsRepository.GetAllAsync()).First();
//            try
//            {
//                if (odooAccount == null)
//                {
//                    return false;
//                }
//                bool authenticated = await _odoo.AuthenticateAsync();
//                if (!authenticated)
//                {
//                    return false;
//                }
//                else
//                {
//                    if (odooAccount.SyncProducts == true)
//                    {

//                        ////Import categories
//                        var odooCategories = await _odoo.CallMethodAsync("product.category", "search_read", new object[]
//                        {
//                                    new object[] { },
//                                    new string[] { "id", "name", "parent_id" }
//                        });

//                        var existingCategoryOdooIds = await _categoriesService.GetAllOdooCategoryIdsAsync();
//                        var newCategories = new List<CategoryDto>();

//                        if (odooCategories.HasValue)
//                        {
//                            foreach (var item in odooCategories.Value.EnumerateArray())
//                            {
//                                int odooId = item.GetProperty("id").GetInt32();
//                                if (!existingCategoryOdooIds.Contains(odooId))
//                                {
//                                    var category = new CategoryDto
//                                    {
//                                        OdooId = odooId,
//                                        Name = item.GetProperty("name").GetString() ?? "",
//                                        UpperCategoryId = item.TryGetProperty("parent_id", out var parent)
//                                                        && parent.ValueKind == JsonValueKind.Array
//                                                        && parent.GetArrayLength() > 0
//                                                            ? (await _categoriesService.GetCategoryIdByOdooReferenceAsync(parent[0].GetInt32()) ?? null)
//                                                            : null
//                                    };
//                                    newCategories.Add(category);
//                                }
//                            }
//                        }

//                        foreach (var category in newCategories)
//                            await _categoriesService.CreateCategoryAsync(category);


//                        var products = await GetAllOdooTemplatesWithVariantsAsync();
//                        foreach (var product in products)
//                        {
//                            if (!await _productService.ProductExistsBySKUAsync(product.Sku))
//                            {
//                                if (product.SupplierId == 0 || product.SupplierId == null)
//                                {
//                                    var supplierId = await GetOrCreateSupplierAsync("OdooSupplier");
//                                    product.SupplierId = supplierId;
//                                }
//                                if ((product.CategoryId == 0 || product.CategoryId == null))
//                                {
//                                    product.CategoryId = await GetOrCreateCategoryAsync("OdooCategory");
//                                }
//                                await _productService.CreateProductwithoutOdooAsync(product);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(ex.ToString());
//            }
//        }


//        //    await GetDataFromOtto();
//        //    //Sync customers and suppliers
//        //    _logger.LogInformation("Starting SyncCustomersAndSuppliersAsync...");
//        //    await SendDataToOdooFromDatabaseAsync();
//        //    //await SyncCustomersAndSuppliersAsync(stoppingToken);
//        //}
//        //catch (Exception ex)
//        //{
//        //    _logger.LogError("Error during Odoo import task: {error}", ex.Message);
//        //}

//        // Import Odoo orders
//        //var resultOrder = await _odoo.CallMethodAsync("sale.order", "search_read", new object[]
//        //{
//        //    new object[] {},
//        //    new string[] { "id", "name", "date_order", "state", "partner_id", "order_line" }
//        //});

//        //// Insert or update Odoo orders
//        //if (resultOrder.HasValue)
//        //{
//        //    foreach (var item in resultOrder.Value.EnumerateArray())
//        //    {
//        //        var order = new OrderDTO
//        //        {
//        //            OdooId = item.GetProperty("id").GetInt32(),
//        //            OrderNumber = item.GetProperty("name").GetString(),
//        //            CreationTime = item.TryGetProperty("date_order", out var dateProp) && dateProp.ValueKind == JsonValueKind.String
//        //                            ? DateTime.Parse(dateProp.GetString())
//        //                            : DateTime.Now,
//        //            OrderStatus = item.TryGetProperty("state", out var stateProp) && stateProp.ValueKind == JsonValueKind.String
//        //                            ? ConvertStateToInt(stateProp.GetString())
//        //                            : 0,
//        //            CustomerId = item.TryGetProperty("partner_id", out var partner) && partner.ValueKind == JsonValueKind.Array && partner.GetArrayLength() > 0
//        //                            ? partner[0].GetInt32()
//        //                            : 0,
//        //            PaymentMethodId = 1
//        //        };

//        //        var Lines = new List<OrderPositionDTO>();
//        //        var orderLineIds = item.GetProperty("order_line").EnumerateArray().Select(el => el.GetInt32()).ToList();

//        //        if (orderLineIds.Count > 0)
//        //        {
//        //            var lineResult = await _odoo.CallMethodAsync("sale.order.line", "read", new object[]
//        //            {
//        //        orderLineIds.ToArray(),
//        //        new string[] { "product_id", "product_uom_qty", "price_unit" }
//        //            });

//        //            if (lineResult.HasValue)
//        //            {
//        //                foreach (var line in lineResult.Value.EnumerateArray())
//        //                {
//        //                    var productId = line.TryGetProperty("product_id", out var product_id) &&
//        //                                    product_id.ValueKind == JsonValueKind.Array &&
//        //                                    product_id.GetArrayLength() > 0
//        //                                    ? product_id[0].GetInt32()
//        //                                    : 0;

//        //                    var dbProductId = await _db.GetProductByOdooReferenceAsync(productId);
//        //                    Lines.Add(new OrderPositionDTO
//        //                    {
//        //                        ProductId = dbProductId ?? 0,
//        //                        Quantity = (int)line.GetProperty("product_uom_qty").GetDecimal(),
//        //                        PriceWithTax = (double)line.GetProperty("price_unit").GetDecimal()
//        //                    });
//        //                }
//        //            }
//        //        }

//        //        if (!string.IsNullOrEmpty(order.OrderNumber))
//        //        {
//        //            if (!await _orderService.OrderExistsAsync(order.OrderNumber))
//        //            {
//        //                var orderId = await _orderService.CreateOrderAsync(order);
//        //                foreach (var pos in Lines)
//        //                    pos.OrderId = orderId;

//        //                await _positionService.CreateManyAsync(Lines);
//        //                _logger.LogInformation("Inserted order: {order}", order.OrderNumber);
//        //            }
//        //            else
//        //            {
//        //                var existingOrder = await _orderService.GetOrderByNumberAsync(order.OrderNumber);
//        //                var existingPositions = await _positionService.GetByOrderIdAsync(existingOrder.Id);

//        //                foreach (var newLine in Lines)
//        //                {
//        //                    var existing = existingPositions.FirstOrDefault(p => p.ProductId == newLine.ProductId);

//        //                    if (existing != null)
//        //                    {
//        //                        if (existing.Quantity != newLine.Quantity || existing.PriceWithTax != newLine.PriceWithTax)
//        //                        {
//        //                            existing.Quantity = newLine.Quantity;
//        //                            existing.PriceWithTax = newLine.PriceWithTax;
//        //                            await _positionService.UpdateAsync(existing);
//        //                        }
//        //                    }
//        //                    else
//        //                    {
//        //                        newLine.OrderId = existingOrder.Id;
//        //                        await _positionService.CreateAsync(newLine);
//        //                    }
//        //                }

//        //                var newProductIds = Lines.Select(p => p.ProductId).ToHashSet();
//        //                foreach (var oldLine in existingPositions)
//        //                {
//        //                    if (!newProductIds.Contains(oldLine.ProductId))
//        //                    {
//        //                        await _positionService.DeleteAsync(oldLine.Id);
//        //                    }
//        //                }

//        //                _logger.LogInformation("Updated order: {order}", order.OrderNumber);
//        //            }
//        //        }
//        //    }
//        //}


//        //try
//        //{
//        //    await syncStock(stoppingToken);
//        //}
//        //catch (Exception ex)
//        //{
//        //    _logger.LogError("Error during Odoo order import: {error}", ex.Message);
//        //}


//        //await SyncDatabaseOrdersToOdooAsync();


//        //EventMessenger.Instance.RaiseSyncCompleted();
//        //await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
//        //}

//        //}

//        ///////////////////////////////

//        /// <summary>
//        /// ///////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// 
//        /// <returns></returns>
//        public async Task<List<ProductDTO>> GetAllOdooTemplatesWithVariantsAsync()
//        {
//            //if (stoppingToken.IsCancellationRequested)
//            //    return new List<ProductDTO>();

//            //using var scope = _scopeFactory.CreateScope();

//            //var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            //await _odoo.InitializeAsync();

//            _logger.LogInformation("Running Odoo product import task: {time}", DateTimeOffset.Now);

//            var products = new List<ProductDTO>();

//            bool authenticated = await _odoo.AuthenticateAsync();
//            if (!authenticated)
//            {
//                _logger.LogWarning("Odoo authentication failed.");
//                return products;
//            }

//            // 1. Get all product templates
//            var templateResult = await _odoo.CallMethodAsync("product.template", "search_read", new object[]
//            {
//        new object[] {},
//        new string[] { "id", "name", "default_code", "barcode", "list_price", "standard_price", "product_variant_ids" }
//            });

//            if (!templateResult.HasValue) return products;

//            // 2. Collect all variant IDs
//            var allVariantIds = new List<int>();
//            var templateMap = new Dictionary<int, JsonElement>();

//            foreach (var template in templateResult.Value.EnumerateArray())
//            {
//                int templateId = template.GetProperty("id").GetInt32();
//                templateMap[templateId] = template;

//                if (template.TryGetProperty("product_variant_ids", out var variantIdsArray))
//                {
//                    foreach (var id in variantIdsArray.EnumerateArray())
//                    {
//                        allVariantIds.Add(id.GetInt32());
//                    }
//                }
//            }

//            // 3. Load full product.product (variants)
//            var variantResult = await _odoo.CallMethodAsync("product.product", "read", new object[]
//            {
//        allVariantIds.ToArray(),
//        new string[] { "id", "name", "default_code", "barcode", "product_template_attribute_value_ids", "product_tmpl_id", "lst_price", "qty_available" }
//            });

//            if (!variantResult.HasValue) return products;

//            // 4. Collect attribute value IDs
//            var attributeValueIds = new HashSet<int>();
//            var variantList = new List<JsonElement>();

//            foreach (var variant in variantResult.Value.EnumerateArray())
//            {
//                variantList.Add(variant);
//            }

//            // 5. Load full attribute values with attribute names
//            var attributeMap = new Dictionary<int, (string Attribute, string Value)>();

//            if (attributeValueIds.Any())
//            {
//                var attributeResult = await _odoo.CallMethodAsync("product.template.attribute.value", "read", new object[]
//                {
//            attributeValueIds.ToArray(),
//            new string[] { "id", "name", "attribute_id" }
//                });

//                if (attributeResult.HasValue)
//                {
//                    foreach (var attr in attributeResult.Value.EnumerateArray())
//                    {
//                        var id = attr.GetProperty("id").GetInt32();
//                        var value = attr.GetProperty("name").GetString() ?? "";
//                        var attributeName = attr.TryGetProperty("attribute_id", out var attrId)
//                                            && attrId.ValueKind == JsonValueKind.Array && attrId.GetArrayLength() == 2
//                                                ? attrId[1].GetString() ?? ""
//                                                : "";

//                        attributeMap[id] = (attributeName, value);
//                    }
//                }
//            }

//            // 6. Build products with variants
//            foreach (var templateEntry in templateMap.Values)
//            {
//                var templateId = templateEntry.GetProperty("id").GetInt32();

//                var templateName = templateEntry.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String
//                                    ? nameProp.GetString()
//                                    : ""; // Default to empty string if not found or not a string

//                var sku = templateEntry.TryGetProperty("default_code", out var skuProp)
//                    ? (skuProp.ValueKind == JsonValueKind.String
//                        ? skuProp.GetString()
//                        : (skuProp.ValueKind == JsonValueKind.True || skuProp.ValueKind == JsonValueKind.False
//                            ? "false"
//                            : ""))
//                    : "";

//                //var barcode = templateEntry.TryGetProperty("barcode", out var barcodeProp) && barcodeProp.ValueKind == JsonValueKind.String
//                //              ? barcodeProp.GetString() ?? "" // Default to empty string if null or empty
//                //              : ""; // Default to empty string if property is missing or not a string

//                var barcode = templateEntry.TryGetProperty("barcode", out var barcodeProp)
//                            ? (barcodeProp.ValueKind == JsonValueKind.String
//                                ? barcodeProp.GetString()
//                                : (barcodeProp.ValueKind == JsonValueKind.True || skuProp.ValueKind == JsonValueKind.False
//                                    ? "false"
//                                    : ""))
//                            : "";

//                var price = templateEntry.TryGetProperty("list_price", out var priceProp) && priceProp.ValueKind == JsonValueKind.Number
//                            ? priceProp.GetDouble()
//                            : 19.99; // Default to 19.99 if not found or not a valid number

//                var product = new ProductDTO
//                {
//                    OdooId = templateId,
//                    Name = templateName,
//                    Sku = sku,
//                    GTIN = barcode,
//                    NetPrice = price,
//                    Variants = new List<VariantDto>()
//                };

//                foreach (var variant in variantList)
//                {
//                    if (variant.GetProperty("product_tmpl_id")[0].GetInt32() != templateId)
//                        continue;

//                    var attrDict = new Dictionary<string, string>();
//                    var attrItems = new ObservableCollection<AttributeItem>();

//                    if (variant.TryGetProperty("product_template_attribute_value_ids", out var attrArray))
//                    {
//                        foreach (var attrVal in attrArray.EnumerateArray())
//                        {
//                            if (attrVal.ValueKind == JsonValueKind.Number)
//                            {
//                                var attrId = attrVal.GetInt32();
//                                if (attributeMap.TryGetValue(attrId, out var attr))
//                                {
//                                    attrDict[attr.Attribute] = attr.Value;
//                                    attrItems.Add(new AttributeItem { Key = attr.Attribute, Value = attr.Value });
//                                }
//                            }
//                        }
//                    }

//                    int odooId = variant.GetProperty("id").GetInt32();
//                    var variantDto = new VariantDto
//                    {
//                        OdooId = odooId,
//                        Name = variant.GetProperty("name").GetString() ?? "",

//                        // Handling Sku (default_code)
//                        Sku = variant.TryGetProperty("default_code", out var vsku)
//                                ? (vsku.ValueKind == JsonValueKind.String
//                                    ? vsku.GetString()
//                                    : (vsku.ValueKind == JsonValueKind.True || vsku.ValueKind == JsonValueKind.False
//                                        ? "false"
//                                        : ""))
//                                : "",  // Default to empty string if property is missing or invalid type

//                        // Handling Barcode
//                        Barcode = variant.TryGetProperty("barcode", out var vbc)
//                                    ? (vbc.ValueKind == JsonValueKind.String
//                                        ? vbc.GetString()
//                                        : (vbc.ValueKind == JsonValueKind.True || vbc.ValueKind == JsonValueKind.False
//                                            ? "false"
//                                            : ""))
//                                    : "",  // Default to empty string if property is missing or invalid type

//                        // Handling PriceWithTax
//                        NetPrice = variant.TryGetProperty("lst_price", out var vprice) && vprice.ValueKind == JsonValueKind.Number
//                                    ? (decimal)vprice.GetDouble()
//                                    : 0m,  // Default to 0 if not found or not a valid number

//                        // Handling Quantity
//                        Quantity = variant.TryGetProperty("qty_available", out var qty) && qty.ValueKind == JsonValueKind.Number
//                                    ? (int)qty.GetDouble()
//                                    : 0,  // Default to 0 if not found or not a valid number

//                        Attributes = attrDict,
//                        VariantsAttributes = attrItems
//                    };



//                    product.Variants.Add(variantDto);
//                }

//                products.Add(product);
//            }

//            return products;
//        }






//        ///////////////////////////////////////////////////////////////////////////////////////////////////////
//        public async Task SyncCustomersAndSuppliersAsync(CancellationToken stoppingToken)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _odooAccountsRepository = scope.ServiceProvider.GetRequiredService<OdooAccountsRepository>();
//            await _odoo.InitializeAsync();
//            if (!await _odoo.AuthenticateAsync())
//                throw new Exception("Authentication to Odoo failed");

//            var odooAccount = (await _odooAccountsRepository.GetAllAsync()).First();
//            var existingCustomerOdooIds = _customerServices.GetAllOdooIds();
//            var existingSupplierOdooIds = await _supplierServices.GetAllOdooIdsAsync();

//            var newCustomers = new List<CustomerDTO>();
//            var newSuppliers = new List<SupplierDTO>();

//            if (odooAccount.SyncCustomers == true)
//            {

//                var odooCustomers = await _odoo.CallMethodAsync("res.partner", "search_read", new object[]
//               {
//                        new object[] { new object[] { "customer_rank", "=", true } },
//                        new string[] { "id", "name", "email", "phone" }
//               });
//                if (odooCustomers.HasValue)
//                {
//                    foreach (var item in odooCustomers.Value.EnumerateArray())
//                    {
//                        int odooId = item.GetProperty("id").GetInt32();
//                        if (!existingCustomerOdooIds.Contains(odooId))
//                        {
//                            newCustomers.Add(new CustomerDTO
//                            {
//                                OdooId = odooId,
//                                CustomerNumber = $"{odooId}",
//                                CustomerGroupId = 1,
//                                BirthDate = null
//                            });
//                        }
//                    }
//                }


//                foreach (var cust in newCustomers)
//                    await _customerServices.CreateCustomerAsync(cust);

//            }

//            if (odooAccount.SyncSuppliers == true)
//            {

//                var odooSuppliers = await _odoo.CallMethodAsync("res.partner", "search_read", new object[]
//               {
//                        new object[] { new object[] { "supplier_rank", "=", true } },
//                        new string[] { "id", "name", "email", "phone" }
//               });
//                if (odooSuppliers.HasValue)
//                {
//                    foreach (var item in odooSuppliers.Value.EnumerateArray())
//                    {
//                        int odooId = item.GetProperty("id").GetInt32();
//                        if (!existingSupplierOdooIds.Contains(odooId))
//                        {
//                            newSuppliers.Add(new SupplierDTO
//                            {
//                                OdooId = odooId,
//                                Name = item.GetProperty("name").GetString() ?? "",
//                                Price = 0,
//                                Stock = 0,
//                                MinPurchaseQty = 0
//                            });
//                        }
//                    }
//                }

//                foreach (var supp in newSuppliers)
//                    await _supplierServices.CreateAsync(supp);
//            }







//            try
//            {
//                //await CreateShopifyProductsInSystemAsync();
//                //_logger.LogInformation("Shopify products synced successfully.");


//                //await SendDataToOdooFromDatabaseAsync();

//                if (odooAccount.SyncOrders == true)
//                {
//                    await SyncDatabaseOrdersToOdooAsync();
//                }

//                //await SaveShopifyOrdersToDatabaseAsync();

//                //await ImportShopifyOrdersAsync();
//                //_logger.LogInformation("Shopify Orders synced successfully.");

//                //await ImportKauflandDataAndSyncToOdooAsync();
//                //_logger.LogInformation("Kaufland Data synced successfully.");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error during scheduled sync cycle.");
//            }

//            // wait regardless of success/failure
//            //await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);

//        }

//        public async Task GetDataFromOtto()
//        {
//            using var scope = _scopeFactory.CreateScope();
//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _categoriesService = scope.ServiceProvider.GetRequiredService<CategoryService>();
//            var _ottoServices = scope.ServiceProvider.GetRequiredService<OttoServices>();
//            var _MarketplaceServices = scope.ServiceProvider.GetRequiredService<MarketplacesServices>();
//            await _odoo.InitializeAsync();
//            if (!await _odoo.AuthenticateAsync())
//                throw new Exception("Authentication to Odoo failed");
//            try
//            {
//                var result = await _ottoServices.GetProductsWithVariants();
//                if (result.IsSuccess)
//                    await _MarketplaceServices.CreateProductsFromMarketplaceAsync(result.Data);
//                _logger.LogInformation("Data sent to Odoo from database successfully.");




//                //var OrderResult = await _ottoServices.GetOrders();
//                //if (result.IsSuccess)
//                //    await _MarketplaceServices.CreateProductsFromMarketplaceAsync(result.Data);


//                //var StockResult = await _ottoServices.UpdateStock();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error during scheduled sync cycle.");
//            }
//        }

//        /// <summary>
//        /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="stoppingToken"></param>
//        /// <returns></returns>
//        /// <exception cref="Exception"></exception>
//        public async Task syncStock(CancellationToken stoppingToken)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _dbStock = scope.ServiceProvider.GetRequiredService<ProductStockService>();
//            await _odoo.InitializeAsync();
//            if (!await _odoo.AuthenticateAsync())
//                throw new Exception("Authentication to Odoo failed");

//            try
//            {
//                await _dbStock.SyncStockFromOdooAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error during scheduled sync cycle.");
//            }

//            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);

//        }


//        public async Task CreateShopifyProductsInSystemAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();


//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _categoriesService = scope.ServiceProvider.GetRequiredService<CategoryService>();
//            var _productImageMappingService = scope.ServiceProvider.GetRequiredService<ProductImageMappingService>();
//            var _shopifyService = scope.ServiceProvider.GetRequiredService<ShopifyCoordinator>();
//            var _ProductImageService = scope.ServiceProvider.GetRequiredService<ProductImageService>();
//            var _httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
//            await _odoo.InitializeAsync();
//            var (shopifyProducts, suppliers) = await _shopifyService.GetAllProductsAsync();
//            var Customers = await _shopifyService.GetAllCustomersAsync();
//            //var existingIds =await _db.GetAllSKUsAsync();

//            foreach (var sp in shopifyProducts)
//            {
//                var variant = sp.Variants.FirstOrDefault();
//                if (variant == null) continue;


//                if (await _db.GetProductBySKUAsync(sp.Id.ToString()) > 0 || await _db.GetProductBySKUAsync(sp.Sku) > 0)
//                {
//                    _logger.LogInformation($"?? Product with SKU {sp.Id} already exists.");
//                    continue;
//                }
//                var supplierName = sp.Vendor ?? "Unknown Supplier";
//                int supplierId = await GetOrCreateSupplierAsync(supplierName);


//                var categoryName = sp.ProductType ?? "Default Category";
//                int categoryId = await GetOrCreateCategoryAsync(categoryName);


//                var internalProduct = _mapper.Map<ProductDTO>(sp);

//                internalProduct.Variants = sp.Variants
//                    .Select(v => _mapper.Map<VariantDto>((v, (IReadOnlyList<ShopifyOption>)sp.Options)))
//                    .ToList();



//                internalProduct.SupplierId = supplierId;
//                internalProduct.CategoryId = categoryId;



//                var response = await _db.CreateProductwithoutOdooAsync(internalProduct);
//                if (response.Id > 0)
//                {


//                    int productId = response?.Id ?? 0;
//                    internalProduct.Id = productId;

//                    _logger.LogInformation("Product {sku} successfully created in Odoo with ID {id}.", internalProduct.Sku, productId);
//                }
//                else
//                {
//                    _logger.LogError("Failed to create product {sku} in Odoo. Response: {error}", internalProduct.Sku, $"{internalProduct.Name}");
//                    continue;
//                }
//                var imageUrl = sp.Images?.FirstOrDefault()?.Src;

//                if (!string.IsNullOrWhiteSpace(imageUrl))
//                {
//                    bool imageExistsForProduct = await _productImageMappingService.ExistsAsync(internalProduct.Id, imageUrl);

//                    if (imageExistsForProduct)
//                    {
//                        continue; // already linked to this product
//                    }

//                    // Check if the image exists for another product
//                    var existingImage = await _productImageMappingService.GetByImageUrlAsync(imageUrl);

//                    ProductImageDto imageModel;

//                    if (existingImage != null)
//                    {
//                        // Reuse the existing image bytes
//                        imageModel = new ProductImageDto
//                        {
//                            ProductId = internalProduct.Id,
//                            Number = 1,
//                            ImageBytes = existingImage.ImageBytes,
//                            Image = existingImage.Image,
//                        };
//                    }
//                    else
//                    {
//                        // Download and convert to base64
//                        var (imageBytes, extension) = await DownloadImageAsBytes(imageUrl);
//                        var base64Image = Convert.ToBase64String(imageBytes);

//                        imageModel = new ProductImageDto
//                        {
//                            ProductId = internalProduct.Id,
//                            Number = 1,
//                            ImageBytes = imageBytes,
//                            Image = $"data:image/{extension.TrimStart('.')};base64,{base64Image}"
//                        };
//                    }

//                    var imageResponse = await _ProductImageService.CreateAndUploadAsync(imageModel);

//                    if (imageResponse > 0)
//                    {
//                        Console.WriteLine($"✅ Image uploaded for {sp.Title}");
//                    }
//                    else
//                    {
//                        Console.WriteLine($"❌ Image upload failed for {sp.Title} - {imageResponse}");
//                    }
//                }

//            }

//            foreach (var supplierName in suppliers)
//            {
//                var existingSupplier = await _supplierServices.GetByNameAsync(supplierName); // Check if already exists

//                if (existingSupplier != null)
//                {
//                    _logger.LogInformation("🔁 Supplier {Name} already exists in DB.", supplierName);
//                    continue;
//                }

//                var supplier = new SupplierDTO
//                {
//                    Name = supplierName
//                };

//                //var supplierRequest = new StringContent(JsonSerializer.Serialize(supplier), Encoding.UTF8, "application/json");
//                var response = await _supplierServices.CreateAsync(supplier);
//                //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooSupplier/create", supplierRequest);

//                if (response > 0)
//                {
//                    _logger.LogInformation("✅ Supplier {Name} created in Odoo.", supplier.Name);
//                }
//                else
//                {
//                    //var error = await response.Content.ReadAsStringAsync();
//                    _logger.LogError("❌ Failed to create supplier {Name} in Odoo. Error: {Error}", supplier.Name, "");
//                }
//            }


//            foreach (var shopifyCustomer in Customers)
//            {
//                var firstName = shopifyCustomer.FirstName ?? "";
//                var lastName = shopifyCustomer.LastName ?? "";

//                var fullName = $"{firstName} {lastName}".Trim();
//                if (string.IsNullOrWhiteSpace(fullName))
//                    fullName = shopifyCustomer.Email ?? "Unknown Customer";

//                var customer = new CustomerDTO
//                {
//                    CustomerId = 0,
//                    CustomerNumber = shopifyCustomer.Id.ToString(),
//                    //CompanyName = fullName,
//                    //EmailAddress = shopifyCustomer.Email ?? string.Empty,
//                    //PhoneNumber = shopifyCustomer.Phone ?? string.Empty,
//                    CustomerGroupId = 1,
//                };

//                var exists = await _customerServices.CustomerExist(shopifyCustomer.Id.ToString());
//                if (exists) continue;

//                //var content = new StringContent(JsonSerializer.Serialize(customer), Encoding.UTF8, "application/json");
//                //var response = await _httpClient.PostAsync("http://localhost:5125/api/customers", content);

//                var response = await _customerServices.CreateCustomerAsync(customer);

//                if (response > 0)
//                {
//                    _logger.LogInformation("✅ Customer {Name} created in Odoo.", customer.CustomerNumber);
//                }
//                else
//                {
//                    //var error = await response.Content.ReadAsStringAsync();
//                    _logger.LogError("❌ Failed to create customer {Name}. Error: {Error}", customer.CustomerNumber, "");
//                }
//            }

//        }

//        public async Task ImportShopifyOrdersToDatabaseAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _shopifyService = scope.ServiceProvider.GetRequiredService<ShopifyCoordinator>();
//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();

//            var shopifyOrders = await _shopifyService.GetAllOrdersAsync();
//            var existingOrderNumbers = (await _orderService.GetAllOrderNumbers()).ToHashSet();

//            foreach (var so in shopifyOrders)
//            {
//                var order = await MapShopifyOrderToInternal(so);

//                if (existingOrderNumbers.Contains(order.Order.OrderNumber))
//                {
//                    Console.WriteLine($"✅ Shopify order {order.Order.OrderNumber} already exists in DB → skip");
//                    continue;
//                }

//                var orderId = await _orderService.CreateOrderAsync(order.Order);
//                Console.WriteLine($"💾 Saved Shopify order {order.Order.OrderNumber} with ID {orderId}");

//                foreach (var item in order.Positions)
//                {
//                    item.OrderId = orderId;
//                    await _positionService.CreateAsync(item);
//                    Console.WriteLine($"   ↳ Saved position: {item.VariantName} x {item.Quantity}");
//                }
//            }
//        }

//        /// <summary>
//        /// /////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        public async Task SyncDatabaseOrdersToOdooAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();
//            var _odooService = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _marketplaceServices = scope.ServiceProvider.GetRequiredService<MarketplaceTypeService>();
//            await _odooService.InitializeAsync();
//            var unsyncedOrders = await _orderService.GetOrdersWithoutOdooIdAsync(); // you should implement this method

//           foreach (var localOrder in unsyncedOrders)
//            {
//                var positions = await _positionService.GetByOrderIdAsync(localOrder.Id); // you should implement this method
//                var marketplace = await _marketplaceServices.GetByIdAsync(localOrder.kMarketplaceId ?? 0);
//                //localOrder.OrderStatusName = Enum.GetName(typeof(OrderStatus), localOrder.OrderStatus);
//                var odooId = await CreateOdooOrderAsync(localOrder, positions,$"MediaMarket");
//                Console.WriteLine(odooId != null
//                    ? $"✅ Order {localOrder.OrderNumber} synced to Odoo with Odoo ID {odooId}"
//                    : $"❌ Failed to sync order {localOrder.OrderNumber} to Odoo");

//                if (odooId is > 0)
//                {
//                    await _orderService.UpdateOrderStatusAndOdooIdAsync(localOrder.OrderNumber, MediaMarktOrderMessageStatus.SentToOdoo, (int)odooId); // update the local order with the new OdooId
//                }
//            }
//        }




//        public async Task ImportShopifyOrdersAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _categoriesService = scope.ServiceProvider.GetRequiredService<CategoryService>();
//            var _productImageMappingService = scope.ServiceProvider.GetRequiredService<ProductImageMappingService>();
//            var _shopifyService = scope.ServiceProvider.GetRequiredService<ShopifyCoordinator>();
//            var _ProductImageService = scope.ServiceProvider.GetRequiredService<ProductImageService>();
//            var _httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
//            var _marketplaceServices = scope.ServiceProvider.GetRequiredService<MarketplaceTypeService>();

//            await _odoo.InitializeAsync();
//            var shopifyOrders = await _shopifyService.GetAllOrdersAsync();
//            var existingOrderNumbers = (await _orderService.GetAllOrderNumbers()).ToHashSet();

//            foreach (var so in shopifyOrders)
//            {
//                var order = await MapShopifyOrderToInternal(so);

//                if (existingOrderNumbers.Contains(order.Order.OrderNumber))
//                {
//                    Console.WriteLine($"✅ Shopify order {order.Order.OrderNumber} already exists in local DB → skip");
//                    continue;
//                }
//                var marketplace = await _marketplaceServices.GetByIdAsync(order.Order.kMarketplaceId ?? 0);
//                var odooId = await CreateOdooOrderAsync(order.Order, order.Positions, $"{marketplace.sName} Payment");
//                Console.WriteLine(odooId != null
//                    ? $"✅ Order {order.Order.OrderNumber} synced to Odoo"
//                    : $"❌ Order {order.Order.OrderNumber} failed to sync to Odoo");

//                if (odooId > 0)
//                {
//                    order.Order.OdooId = odooId ?? 0;
//                    //var customer = await _customerServices.GetCustomerByOdooId(order.Order.CustomerId);
//                    var orderId = await _orderService.CreateOrderAsync(order.Order);

//                    foreach (var item in order.Positions)
//                    {
//                        //if (item.FulfillableQuantity == 0)
//                        //{
//                        item.OrderId = orderId;

//                        await _positionService.CreateAsync(item);
//                        //}
//                    }
//                }
//            }
//        }

//        /// <summary>
//        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        /// <exception cref="Exception"></exception>
//        public async Task SendDataToOdooFromDatabaseAsync()
//        {


//            using var scope = _scopeFactory.CreateScope();

//            var _productService = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _odooService = scope.ServiceProvider.GetRequiredService<OdooService>();
//            var _supplierService = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _AddressServices = scope.ServiceProvider.GetRequiredService<CustomerAddressService>();
//            await _odooService.EnsureConfiguredAsync();
//            if (!await _odooService.AuthenticateAsync())
//                throw new Exception("Authentication to Odoo failed");
//            // 🟢 FIX 1: Materialize to avoid EF Core concurrency issues
//            //var suppliers = (await _supplierService.GetAllAsync()).ToList();
//            var customers = _customerService.GetAllMpCustomersNotInOdoo().ToList();

//            //// ✅ Sync Suppliers
//            //foreach (var supplier in suppliers)
//            //{
//            //    try
//            //    {
//            //        var odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
//            //        {
//            //            Name = supplier.Name,
//            //            Email = null,
//            //            Phone = null,
//            //            SupplierRank = 1, 
//            //            CustomerRank = 0
//            //        });

//            //        if (odooPartner != null && odooPartner.Id > 0)
//            //        {
//            //            await _supplierService.UpdateOdooPartnerIdAsync(supplier.Id, odooPartner.Id ?? 0);
//            //            _logger.LogInformation("✅ Synced Supplier {Name} to Odoo (ID: {Id})", supplier.Name, odooPartner.Id);
//            //        }
//            //    }
//            //    catch (Exception ex)
//            //    {
//            //        _logger.LogError(ex, "❌ Failed to sync supplier {Name} to Odoo", supplier.Name);
//            //    }
//            //}

//            // ✅ Sync Customers
//            foreach (var customer in customers)
//            {
//                try
//                {
//                    var fullName = $"{customer.CustomerName}".Trim();

//                    var odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
//                    {
//                        Name = fullName,
//                        SupplierRank = 0,
//                        CustomerRank = 1
//                    });

//                    if (odooPartner != null && odooPartner.Id > 0)
//                    {
//                        // Update our DB
//                        await _customerService.UpdateOdooPartnerIdAsync(customer.CustomerId, odooPartner.Id ?? 0);

//                        // Sync each address
//                        foreach (var addr in customer.CustomerAddresses
//                                                    .Where(a => a.AddressType != null))
//                        {
//                            var odooAddressType = (AddressTypes)addr.AddressType;

//                            // Map our AddressTypes enum to Odoo type
//                            var odooTypeString = odooAddressType switch
//                            {
//                                AddressTypes.Delivery => "delivery",
//                                AddressTypes.Invoivce => "invoice",
//                                AddressTypes.Contact => "contact"
//                            };

//                            // Create child contact
//                            var Address = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
//                            {
//                                Name = string.IsNullOrWhiteSpace(addr.CompanyName) ? fullName : addr.CompanyName,
//                                Street = addr.StreetAndHousenumber,
//                                Street2 = addr.AddressAddition,
//                                City = addr.City,
//                                Zip = addr.ZipCode,
//                                Phone = addr.PhoneNumber,
//                                Email = addr.EmailAddress,
//                                Type = odooTypeString,
//                                ParentId = odooPartner.Id,
//                                CustomerRank = 0,
//                                SupplierRank = 0,
//                            });
//                            addr.OdooId = Address?.Id;
//                            await _AddressServices.UpdateOdooIdAsync(addr.CustomerAddressId, Address.Id ?? 0);
//                        }

//                        _logger.LogInformation("✅ Synced Customer {Name} and addresses to Odoo (ID: {Id})", fullName, odooPartner.Id);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "❌ Failed to sync customer {Email} to Odoo", customer.CustomerNumber);
//                }
//            }


//            var products = await _productService.GetProductsNotInOdooAsync();

//            foreach (var product in products)
//            {
//                try
//                {
//                    int odooId = await _odooService.PushTemplateToOdooAsync(product);

//                    if (odooId > 0)
//                    {
//                        await _productService.UpdateOdooProductIdAsync(product.Sku, odooId);
//                        _logger.LogInformation("✅ Product {sku} sent to Odoo with ID {id}.", product.Sku, odooId);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "❌ Failed to sync product {sku} to Odoo.", product.Sku);
//                }
//            }
//        }


//        //private async Task MarkInvoiceAsPaid(int orderId)
//        //{
//        //    using var scope = _scopeFactory.CreateScope();
//        //    var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//        //    await _odoo.InitializeAsync();

//        //    // Step 1: Find invoice by order origin
//        //    var invoiceSearch = await _odoo.CallMethodAsync(
//        //        "account.move",
//        //        "search_read",
//        //        new object[]
//        //        {
//        //    new object[] { new object[] { "invoice_origin", "=", orderId.ToString() } }
//        //        },
//        //        new { fields = new[] { "id", "state", "partner_id", "amount_total" } }
//        //    );

//        //    if (!invoiceSearch.HasValue || invoiceSearch.Value.GetArrayLength() == 0)
//        //    {
//        //        Console.WriteLine("❌ No invoice found for orderId " + orderId);
//        //        return;
//        //    }

//        //    var invoice = invoiceSearch.Value[0];
//        //    int invoiceId = invoice.GetProperty("id").GetInt32();
//        //    string state = invoice.GetProperty("state").GetString();

//        //    if (state == "paid")
//        //    {
//        //        Console.WriteLine($"ℹ️ Invoice {invoiceId} already paid.");
//        //        return;
//        //    }

//        //    // Step 2: Post the invoice if still draft
//        //    if (state == "draft")
//        //    {
//        //        await _odoo.CallMethodAsync("account.move", "action_post", new object[] { new[] { invoiceId } });
//        //    }

//        //    int partnerId = invoice.GetProperty("partner_id")[0].GetInt32();
//        //    decimal amountTotal = invoice.GetProperty("amount_total").GetDecimal();

//        //    // Step 3: Create payment
//        //    var paymentFields = new Dictionary<string, object>
//        //    {
//        //        ["partner_id"] = partnerId,
//        //        ["amount"] = amountTotal,
//        //        ["payment_type"] = "inbound",
//        //        ["partner_type"] = "customer",
//        //        ["payment_method_id"] = 1,  // Usually 1 = manual
//        //        ["journal_id"] = 1,         // Replace with your payment journal ID
//        //        ["payment_date"] = DateTime.Now.ToString("yyyy-MM-dd"),
//        //        ["ref"] = $"Payment for Order {orderId}"
//        //    };

//        //    int? paymentId = await _odoo.CreateRecordAsync("account.payment", paymentFields);
//        //    if (paymentId == null || paymentId == 0)
//        //    {
//        //        Console.WriteLine("❌ Failed to create payment for invoice " + invoiceId);
//        //        return;
//        //    }

//        //    await _odoo.CallMethodAsync("account.payment", "action_post", new object[] { new[] { paymentId } });

//        //    Console.WriteLine($"✅ Invoice {invoiceId} marked as paid.");
//        //}


//        /// <summary>
//        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="order"></param>
//        /// <param name="lineItems"></param>
//        /// <param name="PaymentMethod"></param>
//        /// <returns></returns>
//        public async Task<int?> CreateOdooOrderAsync(OrderDTO order, List<OrderPositionDTO> lineItems, string PaymentMethod)
//        {
//            using var scope = _scopeFactory.CreateScope();
//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();

//            await _odoo.InitializeAsync();
//            if (!await _odoo.AuthenticateAsync())
//                return null;

//            // 1) Check if an order with the same name already exists in Odoo
//            var searchResult = await _odoo.CallMethodAsync(
//                "sale.order",
//                "search_read",
//                new object[] { new object[] { new object[] { "name", "=", order.OrderNumber } } },
//                new { fields = new[] { "id", "state" } }
//            );
//            var customer = await _customerServices.GetCustomerById(order.CustomerId);

//            int? existingOrderId = null;

//            if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array)
//            {
//                var array = searchResult.Value;
//                if (array.GetArrayLength() > 0)
//                {
//                    existingOrderId = array[0].GetProperty("id").GetInt32();
//                    var status = order.OrderStatusName;

//                    //var invoiceLineTasks = lineItems.Select(async x =>
//                    //{
//                    //    Console.WriteLine($"🔍 Looking up variant for ID: {x.VariantId}");
//                    //    var variant = await _db.FindVariantAsync(x.VariantId);
//                    //    if (variant == null || variant.OdooId == null)
//                    //    {
//                    //        Console.WriteLine($"⚠️ Variant with ID {x.VariantId} not found. Skipping.");
//                    //        return null;
//                    //    }

//                    //    return new InvoiceLineDto
//                    //    {
//                    //        Description = "Order Line",
//                    //        Quantity = x.Quantity,
//                    //        UnitPrice = (decimal)x.PriceWithTax,
//                    //        AccountId = 1,
//                    //        ProductId = variant.OdooId.Value
//                    //    };
//                    //});

//                    //var resolvedLines = await Task.WhenAll(invoiceLineTasks);
//                    //var invoiceLinesExist = resolvedLines.Where(x => x != null).Cast<InvoiceLineDto>().ToList();

//                    var invoiceLinesExist = new List<InvoiceLineDto>();

//                    foreach (var x in lineItems)
//                    {
//                        Console.WriteLine($"🔍 Looking up variant for ID: {x.VariantId}");

//                        // Perform the database query one by one sequentially
//                        var variant = await _db.FindVariantAsync(x.VariantId);

//                        if (variant == null || variant.OdooId == null)
//                        {
//                            Console.WriteLine($"⚠️ Variant with ID {x.VariantId} not found. Skipping.");
//                            continue;  // Skip to next item in lineItems
//                        }

//                        // Add the successfully created invoice line to the list
//                        invoiceLinesExist.Add(new InvoiceLineDto
//                        {
//                            Description = "Order Line",
//                            Quantity = x.Quantity,
//                            UnitPrice = (decimal)x.NetPrice,
//                            AccountId = 1,
//                            ProductId = variant.OdooId.Value
//                        });
//                    }


//                    //if (invoiceLinesExist.Any())
//                    //{
//                    //    await HandleOrderStatusChange(existingOrderId.Value, status, _odoo, customer.OdooId, invoiceLinesExist, PaymentMethod);

//                    //}

//                    return existingOrderId;
//                }
//            }


//            // 2) Create order because it does not exist yet

//            var orderFields = new Dictionary<string, object>
//            {
//                ["partner_id"] = order.Address.OdooId,
//                //["partner_shipping_id"] = order.OdooId,
//                ["date_order"] = order.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                ["name"] = order.OrderNumber,
//                ["payment_term_id"] = order.PaymentMethodId,
//                ["state"] = "draft",  // Default to 'quotations'
//                ["order_line"] = new object[0] // No lines yet
//            };

//            var orderId = await _odoo.CreateRecordAsync("sale.order", orderFields);
//            if (orderId == null || orderId.Value == 0)
//                return null;
//            List<InvoiceLineDto> invoiceLines = new List<InvoiceLineDto>();
//            // 3) Create order lines
//            foreach (var line in lineItems)
//            {
//                var odooProduct = await _db.FindVariantAsync(line.VariantId);
//                if (odooProduct is null || odooProduct.OdooId == null || odooProduct.OdooId == 0)
//                {
//                    Console.WriteLine($"❌ Could not find Odoo product ID for local ProductId {line.VariantId}");
//                    continue;
//                }

//                var lineFields = new Dictionary<string, object>
//                {
//                    ["order_id"] = orderId.Value,
//                    ["product_id"] = odooProduct.OdooId,
//                    ["product_uom_qty"] = line.Quantity,
//                    ["price_unit"] = line.NetPrice,
//                    ["sequence"] = int.Parse(line.LineItemNumber)
//                };

//                invoiceLines.Add(new InvoiceLineDto
//                {
//                    Description = "Order Line",
//                    Quantity = line.Quantity,
//                    UnitPrice = (decimal)line.NetPrice,
//                    AccountId = 1, // Use dynamic if needed
//                    ProductId = odooProduct.OdooId.Value
//                });
//                var lineId = await _odoo.CreateRecordAsync("sale.order.line", lineFields);
//                if (lineId == null || lineId.Value == 0)
//                    Console.WriteLine($"❌ Failed to create order line for product {line.VariantId}");
//            }

//            // 4) Update order status based on the order's status
//            //await HandleOrderStatusChange(orderId.Value, order.OrderStatusName, _odoo, customer.OdooId, invoiceLines, PaymentMethod);

//            return orderId.Value;
//        }


//        /// <summary>
//        /// //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="orderId"></param>
//        /// <param name="orderStatusName"></param>
//        /// <param name="_odoo"></param>
//        /// <param name="customerId"></param>
//        /// <param name="orderLines"></param>
//        /// <param name="PaymentMethod"></param>
//        /// <returns></returns>
//        private async Task HandleOrderStatusChange(int orderId, string orderStatusName, OdooMiddlewareService _odoo, int customerId, List<InvoiceLineDto> orderLines, string PaymentMethod)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _odooService = scope.ServiceProvider.GetRequiredService<OdooService>();
//            await _odooService.EnsureConfiguredAsync();
//            switch (orderStatusName)
//            {

//                case "draft":
//                    await _odoo.UpdateRecordAsync("sale.order", orderId, new { state = "draft" });
//                    break;

//                case "payment_pending":
//                    await _odoo.UpdateRecordAsync("sale.order", orderId, new { state = "sale" });
//                    break;

//                //case "paid":
//                //    await _odooService.MarkInvoiceAsPaid(orderId, customerId, orderLines, PaymentMethod);
//                //    break;

//                case "cancel":
//                    await _odoo.UpdateRecordAsync("sale.order", orderId, new { state = "cancel" });
//                    break;

//                case "refunded":
//                    await _odoo.UpdateRecordAsync("sale.order", orderId, new { state = "refunded" });
//                    break;

//                default:
//                    break;
//            }
//        }




//        public async Task<(OrderDTO Order, List<OrderPositionDTO> Positions)> MapShopifyOrderToInternal(shopfiyOrderDto so)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _ShopifyCoordinator = scope.ServiceProvider.GetRequiredService<ShopifyCoordinator>();
//            var _custmerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _odooService = scope.ServiceProvider.GetRequiredService<OdooService>();
//            await _odooService.EnsureConfiguredAsync();
//            CustomerDTO customer = new CustomerDTO();

//            if (so.Customer != null)
//            {
//                customer = await _custmerService.GetCustomerByNumber(so.Customer.Id.ToString());
//            }
//            else if (customer?.CustomerId == null)
//            {
//                customer = await _custmerService.GetCustomerByNumber("8786675434");
//            }
//            if (customer?.CustomerId == 0)
//            {
//                var newCustomer = new CustomerDTO
//                {
//                    CustomerNumber = "8786675434",
//                    //CompanyName = $"Shopify Customer",
//                    CustomerGroupId = 1
//                };

//                customer.CustomerId = await _custmerService.CreateCustomerAsync(newCustomer);
//                var localcustomer = await _custmerService.GetCustomerById(customer.CustomerId);
//                var odooPartner = new OdooPartner();
//                if (localcustomer.OdooId == 0)
//                {
//                    odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
//                    {
//                        Name = $"Shopify Customer",
//                        Email = "Shopify Customer@TecSee",
//                        SupplierRank = 0,
//                        CustomerRank = 1
//                    });
//                }

//                if (odooPartner != null && odooPartner.Id > 0)
//                {
//                    await _custmerService.UpdateOdooPartnerIdAsync(customer.CustomerId, odooPartner.Id ?? 0);
//                    _logger.LogInformation("✅ Synced Customer {Name} to Odoo (ID: {Id})", odooPartner.Name, odooPartner.Id);
//                }
//            }

//            var order = new OrderDTO
//            {
//                Id = 0,
//                OrderNumber = so.Name,
//                CreationTime = so.CreatedAt,
//                OrderStatus = _ShopifyCoordinator.GetCombinedOrderStatus(so),
//                //OrderStatusName = _ShopifyCoordinator.GetCombinedOrderStatusName(so),
//                CustomerId = customer.CustomerId,
//                PaymentMethodId = 1,
//                OdooId = 0,
//                kMarketplaceAccountId = so.AccountId,
//                kMarketplaceId = so.MarketplaceId,
//            };

//            var positions = new List<OrderPositionDTO>();

//            if (so.LineItems != null && so.LineItems.Any())
//            {
//                foreach (var line in so.LineItems)
//                {
//                    var productId = await _db.GetVariantIdBySKUAsync(line.VariantId.ToString()) ?? 0;

//                    positions.Add(new OrderPositionDTO
//                    {
//                        VariantId = productId,
//                        Quantity = line.Quantity,
//                        NetPrice = double.Parse(line.Price),
//                        FulfillableQuantity = line.FulfillableQuantity
//                    });
//                }
//            }

//            return (order, positions.ToList());
//        }


//        /// <summary>
//        /// ///////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="imageUrl"></param>
//        /// <returns></returns>
//        private async Task<byte[]> DownloadImageBytesFromUrlAsync(string imageUrl)
//        {
//            using var httpClient = new HttpClient();
//            try
//            {
//                return await httpClient.GetByteArrayAsync(imageUrl);
//            }
//            catch (HttpRequestException ex)
//            {
//                Console.WriteLine($"❌ Failed to download image: {ex.Message}");
//                return Array.Empty<byte>();
//            }
//        }


//        /// <summary>
//        /// /////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="imageUrl"></param>
//        /// <returns></returns>
//        private async Task<(byte[] ImageBytes, string Extension)> DownloadImageAsBytes(string imageUrl)
//        {
//            using var httpClient = new HttpClient
//            {
//                Timeout = TimeSpan.FromSeconds(15) // Add timeout
//            };

//            try
//            {
//                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

//                var ext = System.IO.Path.GetExtension(imageUrl)?.ToLower();
//                var extension = ext switch
//                {
//                    ".jpg" or ".jpeg" => ".jpg",
//                    ".png" => ".png",
//                    ".gif" => ".gif",
//                    _ => ".jpg"
//                };

//                return (imageBytes, extension);
//            }
//            catch (HttpRequestException ex)
//            {
//                Console.WriteLine($"❌ Failed to download image from {imageUrl}: {ex.Message}");
//            }
//            catch (TaskCanceledException)
//            {
//                Console.WriteLine($"⏱️ Timeout when trying to download image from {imageUrl}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"⚠️ Unexpected error for {imageUrl}: {ex.Message}");
//            }

//            // Return default empty image if failed
//            return (Array.Empty<byte>(), ".jpg");
//        }




//        //public ProductDTO MapShopifyToInternalProduct(ShopifyProductDto sp)
//        //{
//        //    var variant = sp.Variants.FirstOrDefault() ?? new ShopifyVariant();

//        //    return new ProductDTO
//        //    {
//        //        //ProductId = (Int64)sp.Id,
//        //        Name = sp.Title,
//        //        Sku = sp.Id.ToString(),
//        //        PriceWithTax = double.TryParse(variant.Price, out var price) ? price : 0,
//        //        Quantity = variant.InventoryQuantity,

//        //        GTIN = variant.Barcode ?? string.Empty,
//        //        UPC = string.Empty,
//        //        MPN = string.Empty,
//        //        ASIN = string.Empty,
//        //        TaricCode = string.Empty,

//        //        Weight = 0,
//        //        PackedWeight = 0,
//        //        Length = 0,
//        //        Width = 0,
//        //        HandlingTime = 1,

//        //        CategoryId = 1,
//        //        SupplierId = 1,
//        //        ManufacturerName = string.Empty,

//        //        OriginCountry = "DE",
//        //        KWarehouseId = 1,
//        //        ProductStockId = 0,

//        //        OdooId = null,

//        //        ShortDescription = sp.BodyHtml ?? string.Empty,
//        //        Description = sp.BodyHtml ?? string.Empty,

//        //        CompanyName = "Imported via Shopify",
//        //        CompanyNameAddition = string.Empty,
//        //        Salutation = string.Empty,
//        //        Title = sp.Title ?? string.Empty,
//        //        Forename = string.Empty,
//        //        Surename = string.Empty,
//        //        Street = "",
//        //        Housenumber = "",
//        //        AdressAddition = string.Empty,
//        //        ZipCode = "",
//        //        City = "",
//        //        Country = "",
//        //        State = "",
//        //        Phonenumber = "",
//        //        Mobilephonenumber = "",
//        //        Faxnumber = string.Empty,
//        //        EmailAddress = "",
//        //        Website = string.Empty,

//        //        AttributeGroupName = "",
//        //        AttributeName = "",
//        //        AttributeId = 0,

//        //        MarketplaceId = 1,
//        //        SurchargeType = 0,
//        //        SurchargeAmount = 0,
//        //        Enabled = true,
//        //    };
//        //}


//        private int ConvertStateToInt(string state)
//        {
//            return state switch
//            {
//                "draft" => 0,
//                "sent" => 1,
//                "sale" => 2,
//                "done" => 3,
//                "cancel" => -1,
//                "payment_pending" => -2,
//                "paid" => 4,
//                "Refunded" => 5,
//                _ => 0
//            };
//        }

//        private int ConvertKauflandOrderState(string kauflandStatus)
//        {
//            return kauflandStatus.ToLowerInvariant() switch
//            {
//                "open" => 1,
//                "cancelled" => 2,
//                "returned" => 3,
//                "shipped" => 4,
//                _ => 0 // Unknown
//            };
//        }

//        /////////////////////////////////
//        //// ✅ Get or create Supplier
//        //private async Task<int> GetOrCreateSupplierAsync(string supplierName)
//        //{

//        //    using var scope = _scopeFactory.CreateScope();

//        //    var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//        //    var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();

//        //    var existingSupplier = await _supplierServices.GetByNameAsync(supplierName);
//        //    if (existingSupplier != null)
//        //    {
//        //        _logger.LogInformation("✅ Supplier {Name} exists, ID: {Id}", supplierName, existingSupplier.Id);
//        //        return existingSupplier.Id;
//        //    }

//        //    var supplier = new SupplierDTO { Name = supplierName };
//        //    //var request = new StringContent(JsonSerializer.Serialize(supplier), Encoding.UTF8, "application/json");
//        //    //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooSupplier/create", request);
//        //    var response = await _supplierServices.CreateAsync(supplier); // Use the service to create supplier
//        //    if (response > 0)
//        //    {
//        //        //var json = await response.Content.ReadAsStringAsync();
//        //        //var created = JsonSerializer.Deserialize<SupplierDTO>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
//        //        _logger.LogInformation("✅ Supplier {Name} created with ID: {Id}", supplierName, response);
//        //        return response;
//        //    }
//        //    else
//        //    {
//        //        //var error = await response.Content.ReadAsStringAsync();
//        //        _logger.LogError("❌ Failed to create supplier {Name}. Error: {Error}", supplierName, "");
//        //        return 0; // fallback: you may handle it differently
//        //    }
//        //}
//        /// <summary>
//        /// ///////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        //// ✅ Get or create Category
//        //private async Task<int> GetOrCreateCategoryAsync(string categoryName)
//        //{
//        //    using var scope = _scopeFactory.CreateScope();
//        //    var _categoriesService = scope.ServiceProvider.GetRequiredService<CategoryService>();


//        //    var existingCategory = await _categoriesService.GetByNameAsync(categoryName);
//        //    if (existingCategory != null)
//        //    {
//        //        _logger.LogInformation("✅ Category {Name} exists, ID: {Id}", categoryName, existingCategory.ProductCategoryId);
//        //        return existingCategory.ProductCategoryId;
//        //    }

//        //    var category = new CategoryDto { Name = categoryName };
//        //    //var request = new StringContent(JsonSerializer.Serialize(category), Encoding.UTF8, "application/json");
//        //    //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooCategory/create", request);
//        //    var response = await _categoriesService.CreateCategoryAsync(category); // Use the service to create category
//        //    if (response > 0)
//        //    {
//        //        //var json = await response.Content.ReadAsStringAsync();
//        //        //var created = JsonSerializer.Deserialize<CategoryDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
//        //        _logger.LogInformation("✅ Category {Name} created with ID: {Id}", categoryName, response);
//        //        return response;
//        //    }
//        //    else
//        //    {
//        //        //var error = await response.Content.ReadAsStringAsync();
//        //        _logger.LogError("❌ Failed to create category {Name}. Error: {Error}", categoryName, "");
//        //        return 0; // fallback: you may handle it differently
//        //    }
//        //}



//        public async Task ImportKauflandDataAndSyncToOdooAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
//            var _positionService = scope.ServiceProvider.GetRequiredService<OrderPositionService>();
//            var _customerServices = scope.ServiceProvider.GetRequiredService<CustomerService>();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            var _categoriesService = scope.ServiceProvider.GetRequiredService<CategoryService>();
//            var _productImageMappingService = scope.ServiceProvider.GetRequiredService<ProductImageMappingService>();
//            var kauflandApiCaller = scope.ServiceProvider.GetRequiredService<KauflandCoordinator>();
//            var _ProductImageService = scope.ServiceProvider.GetRequiredService<ProductImageService>();
//            await _odoo.InitializeAsync();
//            string unitsJson = await kauflandApiCaller.GetUnitsAsync();
//            var unitsResponse = JsonSerializer.Deserialize<KauflandUnitResponse>(unitsJson);
//            if (unitsResponse?.Data == null || unitsResponse.Data.Count == 0)
//            {
//                _logger.LogWarning("⚠️ No units retrieved frofix it m Kaufland.");
//                return;
//            }

//            var units = unitsResponse.Data;
//            var localProducts = _db.GetProductsByMarketplaceAsync(2);
//            var localOrders = await _orderService.GetOrdersByMarketplaceIdAsync(2);
//            int kauflandSupplierId = await GetOrCreateKauflandSupplierAsync();

//            List<string> remoteSkus = new();

//            foreach (var unit in units)
//            {
//                string sku = unit.Sku;
//                remoteSkus.Add(sku);

//                if (string.IsNullOrWhiteSpace(unit.ProductId.ToString()))
//                {
//                    _logger.LogWarning("❗ Unit with SKU {SKU} has no productId, skipping", sku);
//                    continue;
//                }

//                var productJson = await kauflandApiCaller.GetProductByIdAsync(unit.ProductId.ToString());
//                var productResponse = JsonSerializer.Deserialize<KauflandProductResponse>(productJson);
//                var productData = productResponse?.Data;
//                if (productData == null)
//                {
//                    _logger.LogWarning("❌ Could not fetch product data for productId: {ID}", unit.ProductId);
//                    continue;
//                }

//                var localProduct = localProducts.FirstOrDefault(p => p.Sku == unit.Id.ToString());
//                int categoryId = await GetOrCreateCategoryAsync(productData.Category?.Name ?? "Default");

//                int productId;
//                if (localProduct == null)
//                {
//                    var newProduct = _mapper.Map<ProductDTO>((productData, unit, categoryId, kauflandSupplierId, localProduct?.OdooId));
//                    newProduct.Sku = unit.Id.ToString();
//                    newProduct.NetPrice = (double)unit.Price;

//                    var CreatedProduct = await CreateProductInLocalAndOdoo(newProduct);
//                    _logger.LogInformation("✅ Created product: {SKU}", sku);

//                    productId = CreatedProduct ?? 0;
//                }
//                else
//                {
//                    bool needsUpdate = localProduct.Name != productData.Title || localProduct.Website != productData.Url;
//                    if (needsUpdate)
//                    {
//                        localProduct.Name = productData.Title;
//                        localProduct.Website = productData.Url;
//                        localProduct.CategoryId = categoryId;
//                        localProduct.SupplierId = kauflandSupplierId;
//                        await _db.UpdateProductAsync(localProduct);

//                        await _odoo.UpdateRecordAsync("product.product", localProduct.OdooId ?? 0, new
//                        {
//                            name = localProduct.Name,
//                            default_code = localProduct.Sku,
//                            barcode = localProduct.GTIN
//                        });

//                        _logger.LogInformation("✅ Updated product: {SKU}", sku);
//                    }

//                    productId = localProduct.Id;
//                }

//                if (productId > 0 && !string.IsNullOrWhiteSpace(productData.MainPicture))
//                {
//                    string imageUrl = productData.MainPicture;
//                    bool imageExists = await _productImageMappingService.ExistsAsync(productId, imageUrl);

//                    if (!imageExists)
//                    {
//                        var (imageBytes, extension) = await DownloadImageAsBytes(imageUrl);
//                        string base64Image = Convert.ToBase64String(imageBytes);

//                        var imageModel = new ProductImageDto
//                        {
//                            ProductId = productId,
//                            Number = 1,
//                            ImageBytes = imageBytes,
//                            Image = $"data:image/{extension.TrimStart('.')};base64,{base64Image}"
//                        };

//                        //var imageContent = new StringContent(JsonSerializer.Serialize(imageModel), Encoding.UTF8, "application/json");
//                        //var imageResponse = await _httpClient.PostAsync("http://localhost:5125/api/odooProductImage/create", imageContent);
//                        var imageResponse = await _ProductImageService.CreateAndUploadAsync(imageModel);
//                        if (imageResponse > 0)
//                        {
//                            _logger.LogInformation("🖼️ Image uploaded for SKU {SKU}", sku);
//                        }
//                        else
//                        {
//                            //var error = await imageResponse.Content.ReadAsStringAsync();
//                            _logger.LogWarning("❌ Failed to upload image for SKU {SKU}: {Error}", sku, "");
//                        }
//                    }
//                }

//            }


//            // 🗑️ Delete missing products
//            var deletedSkus = localProducts.Select(p => p.Sku).Except(remoteSkus);
//            foreach (var sku in deletedSkus)
//            {
//                var prod = localProducts.FirstOrDefault(p => p.Sku == sku);
//                if (prod != null)
//                {
//                    if (prod.OdooId > 0)
//                        await _odoo.CallMethodAsync("product.product", "unlink", new object[] { new[] { prod.OdooId } }, new { });

//                    await _db.DeleteProductAsync(prod.Id);
//                    _logger.LogInformation("🗑️ Deleted product: {SKU}", sku);
//                }
//            }
//            //List<KauflandProductDto> allProducts = await kauflandApiCaller.GetAllProductsAsync();
//            //string ordersJson = await kauflandApiCaller.GetAllOrdersAsync();
//            //var ordersResponse = JsonSerializer.Deserialize<KauflandOrderResponse>(ordersJson);

//            //var localProducts = _db.GetAllProductsByMarketplace(2); 
//            //var localOrders = _orderService.GetAllOrdersByMarketplaceId(2);
//            //int kauflandSupplierId = await GetOrCreateKauflandSupplierAsync();

//            //foreach (var kp in allProducts)
//            //{
//            //    string sku = kp.Id.ToString();
//            //    var localProduct = localProducts.FirstOrDefault(p => p.SKU == sku);
//            //    int categoryId = await GetOrCreateCategoryAsync(kp.Category?.Name ?? "Default");

//            //    if (localProduct == null)
//            //    {
//            //        var newProduct = BuildProduct(kp, categoryId, kauflandSupplierId);
//            //        await CreateProductInLocalAndOdoo(newProduct);
//            //        _logger.LogInformation("✅ Created product: {SKU}", sku);
//            //    }
//            //    else
//            //    {
//            //        bool needsUpdate = localProduct.Name != kp.Title || localProduct.Website != kp.Url;
//            //        if (needsUpdate)
//            //        {
//            //            localProduct.Name = kp.Title;
//            //            localProduct.Website = kp.Url;
//            //            localProduct.CategoryId = categoryId;
//            //            localProduct.SupplierId = kauflandSupplierId;
//            //            _db.UpdateProduct(localProduct);

//            //            await _odoo.UpdateRecordAsync("product.product", localProduct.OdooId ?? 0, new
//            //            {
//            //                name = localProduct.Name,
//            //                default_code = localProduct.SKU,
//            //                barcode = localProduct.GTIN
//            //            });

//            //            _logger.LogInformation("✅ Updated product: {SKU}", sku);
//            //        }
//            //    }
//            //}

//            //var remoteProductSkus = allProducts.Select(p => p.Id.ToString()).ToList();
//            //var localSkus = localProducts.Select(p => p.SKU).ToList();
//            //var deletedProducts = localSkus.Except(remoteProductSkus);
//            //foreach (var sku in deletedProducts)
//            //{
//            //    var prod = localProducts.FirstOrDefault(p => p.SKU == sku);
//            //    if (prod != null)
//            //    {
//            //        if (prod.OdooId > 0)
//            //            await _odoo.CallMethodAsync("product.product", "unlink", new object[] { new[] { prod.OdooId } }, new { });

//            //         _db.DeleteProduct(prod.ProductId ?? 0);
//            //        _logger.LogInformation("🗑️ Deleted product: {SKU}", sku);
//            //    }
//            //}


//            // ✅ Call API & get parsed list:
//            string orderUnitsJson = await kauflandApiCaller.GetOrderUnitsAsync();

//            var orderUnitsResponse = JsonSerializer.Deserialize<RootOrderUnits>(orderUnitsJson, new JsonSerializerOptions
//            {
//                PropertyNameCaseInsensitive = true
//            });

//            var orderUnits = orderUnitsResponse?.data ?? new List<KauflandOrderUnit>();


//            // ✅ Check
//            if (orderUnits == null || orderUnits.Count == 0)
//            {
//                _logger.LogWarning("⚠️ No order-units retrieved from Kaufland.");
//                return;
//            }

//            // ✅ Use directly:
//            var unitsByOrderId = orderUnits
//                .GroupBy(u => u.IdOrder)
//                .ToDictionary(g => g.Key, g => g.ToList());

//            // ✅ 3) Build 'orders' from groups
//            var remoteOrderIds = unitsByOrderId.Keys.ToList();

//            foreach (var orderId in remoteOrderIds)
//            {
//                var groupedUnits = unitsByOrderId[orderId];

//                // First unit gives billing/customer info
//                var firstUnit = groupedUnits.First();
//                var billing = firstUnit.BillingAddress;

//                string customerKey = billing.Email ?? $"{billing.Name}";
//                var localCustomer = _customerServices.GetCustomerByNumber(customerKey);

//                int customerId;
//                if (localCustomer == null)
//                {
//                    var newCustomer = _mapper.Map<CustomerDTO>(billing);
//                    await _customerServices.CreateCustomerAsync(newCustomer);
//                    customerId = newCustomer.CustomerId;
//                    _logger.LogInformation("✅ Created customer: {Name}", newCustomer.CustomerNumber);
//                }
//                else
//                {
//                    customerId = localCustomer.Id;
//                }

//                var localOrder = localOrders.FirstOrDefault(o => o.OrderNumber == orderId);

//                if (localOrder == null)
//                {
//                    var newOrder = new OrderDTO
//                    {
//                        OrderNumber = orderId,
//                        CustomerId = customerId,
//                        CreationTime = DateTime.Parse(firstUnit.TsCreatedIso), // use unit timestamp
//                        OrderStatus = ConvertKauflandOrderState(firstUnit.Status),
//                        kMarketplaceAccountId = 2
//                    };
//                    int newOrderId = await _orderService.CreateOrderAsync(newOrder);

//                    foreach (var unit in groupedUnits)
//                    {
//                        int pid = await _db.GetProductIdBySKUAsync(unit.Product.Id.ToString()) ?? 0;
//                        var pos = new OrderPositionDTO
//                        {
//                            OrderId = newOrderId,
//                            VariantId = pid,
//                            Quantity = 1, // Each unit is 1 product item
//                            NetPrice = (double)unit.Price
//                        };
//                        await _positionService.CreateAsync(pos);
//                    }

//                    _logger.LogInformation("✅ Created order: {OID}", orderId);
//                }
//                else
//                {
//                    var newState = ConvertKauflandOrderState(firstUnit.Status);
//                    if (localOrder.OrderStatus != newState)
//                    {
//                        localOrder.OrderStatus = newState;
//                        await _orderService.UpdateOrderAsync(localOrder);
//                        await _odoo.UpdateRecordAsync("sale.order", localOrder.OdooId, new { state = newState });
//                        _logger.LogInformation("✅ Updated order status: {OID}", orderId);
//                    }
//                }
//            }

//            // ✅ 4) Delete local orders that no longer exist remotely
//            var localOrderIds = localOrders.Select(o => o.OrderNumber).ToList();
//            var deletedOrderIds = localOrderIds.Except(remoteOrderIds);
//            foreach (var oid in deletedOrderIds)
//            {
//                var order = localOrders.FirstOrDefault(o => o.OrderNumber == oid);
//                if (order != null)
//                {
//                    if (order.OdooId > 0)
//                        await _odoo.CallMethodAsync("sale.order", "unlink", new object[] { new[] { order.OdooId } }, new { });

//                    await _orderService.DeleteOrderAsync(order.Id);
//                    _logger.LogInformation("🗑️ Deleted order: {OID}", oid);
//                }
//            }

//        }
//        //private ProductDTO BuildProduct(KauflandProductDto kp, int categoryId, KauflandUnitDto kauflandUnit, int supplierId , int OdooId)
//        //{
//        //    return new ProductDTO
//        //    {
//        //        Sku = kauflandUnit.Id.ToString(),
//        //        Name = kp.Title,
//        //        Description = kp.Title,
//        //        CategoryId = categoryId,
//        //        Website = kp.Url,
//        //        GTIN = kp.Gtin,
//        //        SupplierId = supplierId,
//        //        MarketplaceId = 2,
//        //        PriceWithTax = (double)kauflandUnit.Price,
//        //        Quantity = kauflandUnit.Amount,
//        //        OriginCountry = "DE",
//        //        KWarehouseId = 1,
//        //        HandlingTime = 1,
//        //        ShortDescription = kp.Title,
//        //        CompanyName = "Imported via Kaufland",
//        //        Enabled = true,
//        //        OdooId = OdooId > 0 ? OdooId : null,
//        //    };
//        //}


//        /// <summary>
//        /// ///////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <param name="p"></param>
//        /// <returns></returns>
//        private async Task<int?> CreateProductInLocalAndOdoo(ProductDTO p)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var _db = scope.ServiceProvider.GetRequiredService<ProductService>();
//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            await _odoo.InitializeAsync();
//            //var content = new StringContent(JsonSerializer.Serialize(p), Encoding.UTF8, "application/json");
//            //var response = await _httpClient.PostAsync("http://localhost:5125/api/odooProduct/createWithDetails", content);
//            var response = await _db.CreateProductWithDetailsAsync(p); // Use the service to create product
//            if (response.Id == 0)
//            {
//                //var err = await response.Content.ReadAsStringAsync();
//                _logger.LogError("❌ Failed to create product {Sku}. Error: {Err}", p.Sku, "");
//                return null;
//            }

//            //var responseBody = await response.Content.ReadAsStringAsync();
//            //var createdProduct = JsonSerializer.Deserialize<ProductDTO>(responseBody, new JsonSerializerOptions
//            //{
//            //    PropertyNameCaseInsensitive = true
//            //});

//            return response?.Id;
//        }



//        /// <summary>
//        /// /////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        private async Task<int> GetOrCreateKauflandSupplierAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();
//            var _supplierServices = scope.ServiceProvider.GetRequiredService<SupplierServices>();
//            const string kauflandSupplierName = "Kaufland";

//            // 1) Try to find it in your local DB
//            var existingSupplier = await _supplierServices.GetByNameAsync(kauflandSupplierName);
//            if (existingSupplier != null)
//            {
//                return existingSupplier.Id;
//            }

//            // 2) If not found → create it via API
//            var newSupplier = new SupplierDTO
//            {
//                Name = kauflandSupplierName
//            };

//            //var content = new StringContent(JsonSerializer.Serialize(newSupplier), Encoding.UTF8, "application/json");
//            //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooSupplier/create", content);
//            var response = await _supplierServices.CreateAsync(newSupplier); // Use the service to create supplier
//            if (response > 0)
//            {
//                _logger.LogInformation("✅ Supplier 'Kaufland' created.");
//                //var created = JsonSerializer.Deserialize<SupplierDTO>(await response.Content.ReadAsStringAsync());
//                return response;
//            }
//            else
//            {
//                //var err = await response.Content.ReadAsStringAsync();
//                _logger.LogError("❌ Failed to create Kaufland supplier. Response: {Err}", "");
//                //throw new Exception("Failed to create Kaufland supplier");
//                return 0; // fallback: you may handle it differently
//            }
//        }

//        /// <summary>
//        /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        public async Task<List<(string Sku, double Quantity)>> GetOdooStockBySkuAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();
//            var _odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            await _odoo.InitializeAsync();
//            var result = new List<(string Sku, double Quantity)>();

//            var variantResult = await _odoo.CallMethodAsync("product.product", "search_read", new object[]
//            {
//                new object[] {},  // get all
//                new string[] { "default_code", "qty_available" }
//            });

//            if (!variantResult.HasValue)
//                return result;

//            foreach (var variant in variantResult.Value.EnumerateArray())
//            {
//                string sku = variant.TryGetProperty("default_code", out var skuProp) && skuProp.ValueKind == JsonValueKind.String
//                    ? skuProp.GetString()
//                    : null;

//                double quantity = variant.TryGetProperty("qty_available", out var qtyProp) && qtyProp.ValueKind == JsonValueKind.Number
//                    ? qtyProp.GetDouble()
//                    : 0;

//                if (!string.IsNullOrWhiteSpace(sku))
//                {
//                    result.Add((sku, quantity));
//                }
//            }

//            return result;
//        }

//        /// <summary>
//        /// //////////////////////////////////////////////////////////////////////////////////////////
//        /// </summary>
//        /// <returns></returns>
//        /// <exception cref="Exception"></exception>
//        public async Task ExportAllOrdersToOdooAsync()
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//            var odoo = scope.ServiceProvider.GetRequiredService<OdooMiddlewareService>();
//            await odoo.InitializeAsync();
//            if (!await odoo.AuthenticateAsync())
//                throw new Exception("Authentication to Odoo failed");

//            // Load all orders and related lines
//            var orders = await db.tOrders
//                .Include(o => o.tOrderPositions)
//                .ToListAsync();

//            foreach (var order in orders)
//            {
//                try
//                {
//                    // 1. Create sale.order
//                    var saleOrderVals = new Dictionary<string, object>
//                    {
//                        { "partner_id", order.kCustomerId }, // Must be existing Odoo customer ID
//                        { "client_order_ref", order.sOrderNumber },
//                        { "date_order", order.dCreationTime?.ToString("yyyy-MM-dd HH:mm:ss") },
//                    };

//                    var orderId = await odoo.CreateRecordAsync("sale.order", saleOrderVals);

//                    // 2. Create sale.order.line items
//                    foreach (var line in order.tOrderPositions)
//                    {
//                        var orderLineVals = new Dictionary<string, object>
//                        {
//                            { "order_id", orderId },
//                            { "product_id", line.kVariantId }, // existing Odoo product
//                            { "product_uom_qty", line.iQuantity },
//                            { "price_unit", line.dNetPrice },
//                        };

//                        await odoo.CreateRecordAsync("sale.order.line", orderLineVals);
//                    }

//                    Console.WriteLine($"✅ Order {order.sOrderNumber} exported to Odoo");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"❌ Failed to export order {order.sOrderNumber}: {ex.Message}");
//                }
//            }
//        }


//    }
//}
