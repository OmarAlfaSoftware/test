using AutoMapper;
using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Common;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class MarketplacesServices
    {
        private readonly OdooMiddlewareService _odoo;
        private readonly ProductRepository _db;
        private readonly CategoryRepository _categories;
        private readonly ProductDescriptionRepository _descriptionService;
        private readonly ManufacturerRepository _manufacturerService;
        private readonly ConditionRepository _conditionService;
        private readonly AttributeGroupRepository _groupService;
        private readonly AttributeRepository _attributeService;
        private readonly ResponsiblePersonGPSRRepository _gpsrService;
        private readonly SalesChannelProductMappingRepository _salesMappingService;
        private readonly ProductStockRepository _productStockRepository;
        private readonly SupplierRepository _SupplierRepository;
        private readonly MarketplaceTypeService marketplaceTypeService;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MarketplacesServices> _logger;
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;

        public MarketplacesServices(
            OdooMiddlewareService odoo,
            ProductRepository db,
            CategoryRepository categories,
            ProductDescriptionRepository descriptionService,
            ManufacturerRepository manufacturerService,
            ConditionRepository conditionService,
            AttributeGroupRepository groupService,
            AttributeRepository attributeService,
            ResponsiblePersonGPSRRepository gpsrService,
            SalesChannelProductMappingRepository salesMappingService,
            ProductStockRepository productStockRepository,
            AppDbContext appDbContext,
            SupplierRepository SupplierRepository,
            MarketplaceTypeService marketplaceTypeService,
            IServiceScopeFactory scopeFactory,
            ILogger<MarketplacesServices> logger,
            IMapper mapper)
        {
            _odoo = odoo;
            _db = db;
            _categories = categories;
            _descriptionService = descriptionService;
            _manufacturerService = manufacturerService;
            _conditionService = conditionService;
            _groupService = groupService;
            _attributeService = attributeService;
            _gpsrService = gpsrService;
            _salesMappingService = salesMappingService;
            _productStockRepository = productStockRepository;
            _SupplierRepository = SupplierRepository;
            this.marketplaceTypeService = marketplaceTypeService;
            _appDbContext = appDbContext;
            _scopeFactory = scopeFactory;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ProductDTO>> CreateProductsFromMarketplaceAsync(List<MPProductDTO> marketplaceProducts)
        {
            var results = new List<ProductDTO>();
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();

            try
            {
                foreach (var mpProduct in marketplaceProducts)
                {
                    var productDto = _mapper.Map<ProductDTO>(mpProduct);

                    // -- Optional: Check for existing
                    var existingProduct = await _db.FindProductBySKUAsync(productDto.Sku);
                    if (existingProduct != null)
                    {
                        productDto.Id = existingProduct ?? 0;
                        results.Add(productDto);
                        continue;
                    }

                    // Create related entities
                    var gpsrId = await _gpsrService.CreateAsync(_mapper.Map<ResponsiblePersonGPSRDto>(productDto));
                    var salesChannelDto = _mapper.Map<SalesChannelProductMappingDto>(productDto);
                    salesChannelDto.MarketplaceId = productDto.kMarketplaceAccountId ?? 0;
                    var salesChannelId = await _salesMappingService.CreateAsync(salesChannelDto);
                    var manufacturerId = await _manufacturerService.AddAsync(_mapper.Map<ManufacturerDto>(productDto));
                    var conditionId = await _conditionService.AddAsync(_mapper.Map<ConditionDto>(productDto));
                    var groupId = await _groupService.AddAsync(new AttributeGroupDto { GroupName = productDto.AttributeGroupName });
                    var categoryId = await _categories.AddAsync(_mapper.Map<CategoryDto>(mpProduct.Category));

                    // Assign created references
                    productDto.ResponsiblePersonGPSRId = gpsrId;
                    productDto.SalesChannelProductMappingId = salesChannelId;
                    productDto.ManufacturerId = manufacturerId;
                    productDto.ConditionId = conditionId;
                    productDto.AttributeId = null;
                    productDto.SupplierId = productDto.SupplierId;
                    productDto.VatTypeId = 1;
                    productDto.CategoryId = categoryId;

                    var productId = await _db.InsertProductAsync(productDto);

                    if (mpProduct.Variants?.Any() == true)
                    {
                        foreach (var variant in mpProduct.Variants)
                        {
                            var displayName = $"{productDto.Name} " + string.Join(" ", variant.Attributes.Values);

                            var variantEntity = new tProductVariant
                            {
                                SKU = variant.Sku,
                                Barcode = variant.Barcode,
                                Price = variant.NetPrice,
                                Quantity = variant.Quantity,
                                Name = displayName.TrimEnd(),
                                Product_Id = productId
                            };

                            var variantId = await _db.InsertVariantAsync(variantEntity);

                            await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                            {
                                ProductVariantId = variantId,
                                WarehouseId = 1,
                                StockAvailable = variant.Quantity
                            });

                            foreach (var (attrName, attrValue) in variant.Attributes)
                            {
                                var attrId = await _attributeService.GetOrCreateAttributeAsync(attrName);
                                var valId = await _attributeService.GetOrCreateValueAsync(attrId, attrValue);
                                await _attributeService.LinkVariantAttributeAsync(variantId, valId);
                            }
                        }
                    }
                    else
                    {
                        var variantEntity = new tProductVariant
                        {
                            SKU = productDto.Sku,
                            Barcode = productDto.GTIN,
                            Price = (decimal)productDto.NetPrice,
                            Quantity = productDto.Quantity,
                            Name = productDto.Name,
                            Product_Id = productId
                        };

                        var variantId = await _db.InsertVariantAsync(variantEntity);

                        await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                        {
                            ProductVariantId = variantId,
                            WarehouseId = 1,
                            StockAvailable = productDto.Quantity
                        });

                        var attrId = await _attributeService.GetOrCreateAttributeAsync(productDto.Name);
                        var valId = await _attributeService.GetOrCreateValueAsync(attrId, productDto.Name);
                        await _attributeService.LinkVariantAttributeAsync(variantId, valId);
                    }

                    var descDto = _mapper.Map<ProductDescriptionDto>(productDto);
                    descDto.ProductId = productId ?? 0;
                    await _descriptionService.CreateAsync(descDto);

                    productDto.Id = productId ?? 0;
                    results.Add(productDto);
                }

                await tx.CommitAsync();
                return results;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new List<ProductDTO>(); // Or log and rethrow
            }
        }

        public async Task SendDataToOdooFromDatabaseAsync()
        {
            using var scope = _scopeFactory.CreateScope();

            var _odooService = scope.ServiceProvider.GetRequiredService<OdooService>();
            var _customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
            var _productService = scope.ServiceProvider.GetRequiredService<ProductService>();
            await _odooService.EnsureConfiguredAsync();
            if (!await _odoo.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            const int batchSize = 50;

            // ✅ Sync Suppliers in batches
            for (int skip = 0; ; skip += batchSize)
            {
                var suppliers = await _SupplierRepository.GetSuppliersBatchAsync(skip, batchSize);
                if (suppliers.Count == 0) break;

                foreach (var supplier in suppliers)
                {
                    try
                    {
                        var odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
                        {
                            Name = supplier.Name,
                            SupplierRank = 1,
                            CustomerRank = 0
                        });

                        if (odooPartner?.Id > 0)
                        {
                            await _SupplierRepository.UpdateOdooPartnerIdAsync(supplier.Id, odooPartner.Id.Value);
                            _logger.LogInformation("✅ Synced Supplier {Name} to Odoo (ID: {Id})", supplier.Name, odooPartner.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Failed to sync supplier {Name} to Odoo", supplier.Name);
                    }
                }
            }

            // ✅ Sync Customers in batches
            for (int skip = 0; ; skip += batchSize)
            {
                var customers = await _customerService.GetCustomersBatchAsync(skip, batchSize);
                if (customers.Count == 0) break;

                foreach (var customer in customers)
                {
                    try
                    {
                        var fullName = customer.CustomerName?.Trim();
                        if (string.IsNullOrWhiteSpace(fullName)) continue;

                        var odooPartner = await _odooService.FindOrCreatePartnerAsync(new OdooPartner
                        {
                            Name = fullName,
                            SupplierRank = 0,
                            CustomerRank = 1
                        });

                        if (odooPartner?.Id > 0)
                        {
                            await _customerService.UpdateOdooPartnerIdAsync(customer.CustomerId, odooPartner.Id.Value);
                            _logger.LogInformation("✅ Synced Customer {Name} to Odoo (ID: {Id})", fullName, odooPartner.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Failed to sync customer {Email} to Odoo", customer.CustomerName);
                    }
                }
            }

            // ✅ Sync Products in batches
            for (int skip = 0; ; skip += batchSize)
            {
                var products = await _productService.GetProductsBatchAsync(skip, batchSize);
                if (products.Count == 0) break;

                foreach (var product in products)
                {
                    try
                    {
                        int odooId = await _productService.PushTemplateToOdooAsync(product);
                        if (odooId > 0)
                        {
                            await _productService.UpdateOdooProductIdAsync(product.Sku, odooId);
                            _logger.LogInformation("✅ Product {Sku} sent to Odoo with ID {OdooId}", product.Sku, odooId);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Failed to sync product {Sku} to Odoo", product.Sku);
                    }
                }
            }
        }


        public async Task<List<OrderDTO>> CreateOrdersFromMarketplaceAsync(List<MPOrderDTO> marketplaceOrders)
        {
            var marketplaceTypeId = marketplaceOrders.FirstOrDefault()?.kMarketplaceId;
            var marketplacesIds = marketplaceOrders
                .Select(o => o.kMarketplaceAccountId)
                .Distinct()
                .ToList();

            var results = new List<OrderDTO>();
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();
            using var scope = _scopeFactory.CreateScope();

            var _customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
            var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                foreach (var mpOrder in marketplaceOrders)
                {
                    // 🔵 1. Map full customer
                    var order = _mapper.Map<tOrder>(mpOrder);

                    var customer = _mapper.Map<tCustomer>(mpOrder.Customer);
                    var orderAddressDto = mpOrder.Address;
                    var orderAddress = _mapper.Map<tCustomerAddress>(orderAddressDto);
                    orderAddress.AddressType = (int)AddressTypes.Delivery;
                    var customerAddressDto = mpOrder.Customer.Address;
                    var customerAddress = _mapper.Map<tCustomerAddress>(customerAddressDto);
                    customerAddress.AddressType = (int)AddressTypes.Contact;

                    var existingCustomer = await _db.tCustomers
                        .Include(c => c.tCustomerAddresses)
                        .FirstOrDefaultAsync(c => c.sCustomerNumber == customer.sCustomerNumber);

                    if (existingCustomer is tCustomer)
                    {
                        order.kCustomerId = existingCustomer.kCustomerId;
                        if (!existingCustomer.tCustomerAddresses.Any(ca => ca.Identifier == customerAddressDto.Identifier))
                        {
                            existingCustomer.tCustomerAddresses.Add(customerAddress);
                        }
                        if (!existingCustomer.tCustomerAddresses.Any(ca => ca.Identifier == orderAddressDto.Identifier))
                        {
                            existingCustomer.tCustomerAddresses.Add(orderAddress);
                        }                        
                    }
                    else
                    {
                        customer.tCustomerAddresses.Add(customerAddress);
                        customer.tCustomerAddresses.Add(orderAddress);
                        order.kCustomer = customer;
                    }

                    var existingAddress = _appDbContext.tCustomerAddresses.FirstOrDefault(ca => ca.Identifier == orderAddressDto.Identifier);
                    if (existingAddress is null)
                    {
                        order.kOrderAddress = orderAddress;
                    }
                    else
                    {
                        order.kOrderAddressId = existingAddress.kCustomerAddressId;
                    }

                    order.OrdersEdiMessage = mpOrder.EDIOrdersMessage;
                    order.OrderResponseStatus = (int)MediaMarktOrderMessageStatus.OrderSavedFromSFTP;
                    // 🔵 4. Map Order Positions
                    foreach (var position in mpOrder.Positions)
                    {
                        // Check if the variant SKU exists in the database
                        var variant = await _db.tProductVariants
                            .FirstOrDefaultAsync(v => v.SKU == position.MPVariantDto.Sku);  // Ensure the SKU is not null
                        if (variant == null)
                        {
                            // Handle the case where the variant does not exist
                            _logger.LogWarning($"Variant with SKU {position.MPVariantDto?.Sku} not found for order {order.sOrderNumber}.");
                            throw new Exception($"Variant with SKU {position.MPVariantDto?.Sku} not found for order {order.sOrderNumber}.");
                        }

                        var pos = _mapper.Map<tOrderPosition>(position);
                        pos.kVariantId = variant.Id;  // Assign the found variant
                        order.tOrderPositions.Add(pos);  // Link to the order
                    }



                    // 🔵 5. Add full object graph to EF
                    _db.tOrders.Add(order);

                    results.Add(_mapper.Map<OrderDTO>(order)); // You can map back to DTO
                }

                // 🔵 6. Save Last synced date in marketplace account

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                foreach (var accountId in marketplacesIds)
                {
                    dynamic accountExpando = new ExpandoObject();
                    accountExpando.AccountId = accountId;
                    accountExpando.MarketplaceTypeId = marketplaceTypeId;
                    accountExpando.LastSyncDate = DateTime.UtcNow;

                    var updateAccountResult = await marketplaceTypeService.UpdateAccount(accountExpando);
                }

                return results;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "❌ Failed to save marketplace orders with related entities");
                throw; 
                return new List<OrderDTO>();
            }
        }





        public async Task<List<Result<OrderDTO>>> CreateOrdersFromMediaMarketMarketplaceAsync(List<MPOrderDTO> marketplaceOrders)
        {
            var marketplaceTypeId = marketplaceOrders.FirstOrDefault()?.kMarketplaceId;
            var marketplacesIds = marketplaceOrders
                .Select(o => o.kMarketplaceAccountId)
                .Distinct()
                .ToList();

            var results = new List<Result<OrderDTO>>();
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();
            using var scope = _scopeFactory.CreateScope();

            var _customerService = scope.ServiceProvider.GetRequiredService<CustomerService>();
            var _orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
            var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                foreach (var mpOrder in marketplaceOrders)
                {
                    // 🔵 1. Map full customer
                    var order = _mapper.Map<tOrder>(mpOrder);

                    var customer = _mapper.Map<tCustomer>(mpOrder.Customer);
                    var orderAddressDto = mpOrder.Address;
                    var customerAddressDto = mpOrder.Customer.Address;
                    var customerAddress = _mapper.Map<tCustomerAddress>(customerAddressDto);

                    var existingCustomer = await _db.tCustomers
                        .Where(c => c.tCustomerAddresses.Any(s => s.sCompanyName == "Media_Market _Customer"))
                        .Include(c => c.tCustomerAddresses)
                        .FirstOrDefaultAsync();

                    if (existingCustomer is tCustomer)
                    {
                        order.kCustomerId = existingCustomer.kCustomerId;
                        //if (!existingCustomer.tCustomerAddresses.Any(ca => ca.Equals(customerAddress)))
                        //{
                        //    existingCustomer.tCustomerAddresses.Add(customerAddress);
                        //}
                    }
                    else
                    {
                        customer.tCustomerAddresses.Add(customerAddress);
                        order.kCustomer = customer;
                    }

                    order.kOrderAddress = _mapper.Map<tCustomerAddress>(orderAddressDto);

                    List<tOrderPosition> orderPositions = new List<tOrderPosition>();
                    bool variantMissing = false;

                    foreach (var p in mpOrder.Positions)
                    {
                        // First, check if the variant SKU exists in the database
                        var variant = _db.tProductVariants
                            .FirstOrDefault(v => v.SKU == p.MPVariantDto.Sku);  // Ensure the SKU is not null

                        if (variant == null)
                        {
                            // Handle the case where the variant does not exist
                            Console.WriteLine($"Variant with SKU {p.MPVariantDto?.Sku} not found.");
                            variantMissing = true;
                            break; // Stop processing further positions for this order
                        }

                        // If the variant exists, map it and the order position
                        var pos = _mapper.Map<tOrderPosition>(p);
                        pos.kVariant = variant;  // Assign the found variant
                        orderPositions.Add(pos);
                    }

                    if (variantMissing)
                    {
                        // Return failure for the order if any variant is missing
                        results.Add(Result<OrderDTO>.Failure($"No Variant Exists for this order {order.sOrderNumber}."));
                        continue;  // Skip to the next order
                    }

                    // After all positions have been processed, set the tOrderPositions list
                    order.tOrderPositions = orderPositions;
                    order.kPaymentMethodId = 1;
                    // 🔵 5. Add full object graph to EF
                    _db.tOrders.Add(order);

                    results.Add(Result<OrderDTO>.Success(_mapper.Map<OrderDTO>(order))); // Add the successful result
                }

                // 🔵 6. Save Last synced date in marketplace account
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                foreach (var accountId in marketplacesIds)
                {
                    dynamic accountExpando = new ExpandoObject();
                    accountExpando.AccountId = accountId;
                    accountExpando.MarketplaceTypeId = marketplaceTypeId;
                    accountExpando.LastSyncDate = DateTime.UtcNow;

                    var updateAccountResult = await marketplaceTypeService.UpdateAccount(accountExpando);
                }

                return results;  // Return the list of results (success or failure for each order)
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "❌ Failed to save marketplace orders with related entities");
                return results; // Optionally, add a general failure result here if needed
            }
        }


    }
}

