using AutoMapper;
using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CoreSystem.BL.Services
{
    public class ProductService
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
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;

        public ProductService(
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
            IMapper mapper)
        {
            _odoo = odoo;
            _odoo.InitializeAsync().GetAwaiter().GetResult(); // Ensure Odoo is initialized before use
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
            _appDbContext = appDbContext;
            _mapper = mapper;
        }

        // Get all products
        public List<ProductDTO> GetAllProductsAsync()
        {
            return  _db.GetAllProductsAsync();

        }

        // Get a product by its ID
        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var product = await _db.FindProductAsyncM(id);
            if (product == null)
            {
                return null;
            }
            return product;
        }

        // Get a product by SKU
        public async Task<int?> GetProductBySKUAsync(string sku)
        {
            var product = await _db.GetProductDataBySKU(sku);
            if (product == null)
            {
                return null;
            }
            return product.Id;
        }

        // Get a product by Odoo Reference
        public async Task<int?> GetProductByOdooReferenceAsync(int odooReference)
        {
            var productId = await _db.GetProductIdByOdooReferenceAsync(odooReference);
            if (productId == null)
            {
                return null;
            }
            return productId;
        }

        public async Task<int?> GetVariantByOdooReferenceAsync(int odooReference)
        {
            var variantId = await _db.GetVariantByOdooReferenceAsync(odooReference);
            if (variantId == null)
            {
                return null;
            }
            return variantId;
        }

        public async Task<List<ProductDTO>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _db.GetByCategoryAsync(categoryId);
            return products;
        }

        public async Task<PaginatedDtoResult<ProductDTO>> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            return await _db.Search(page, pagesize, searchterm, OrderBy);
        }

        public async Task<List<ProductDTO>> GetProductsByConditionAsync(int conditionId)
        {
            var products = await _db.GetByConditionAsync(conditionId);
            return products;
        }


        public async Task<ProductDTO?> GetProductDataBySKU(string SKU)
        {
            var product = await _db.GetProductDataBySKU(SKU);
            return product;
        }
        public async Task UpdateProductOdooIdAsync(string sku, int odooId)
        {
            await _db.UpdateProductOdooIdAsync(sku, odooId);
        }

        public async Task<List<string>> GetAllSKUsAsync()
        {
            return await _db.GetAllSKUsAsync();
        }

        public async Task<int?> GetProductIdBySKUAsync(string sku)
        {
            return (await _db.GetProductDataBySKU(sku))?.Id;
        }

        public async Task<int?> GetVariantIdBySKUAsync(string sku)
         {
            return (await _db.GetVariantDataBySKU(sku))?.Id;
        }

        public async Task<ProductDTO> FindProductByIdAsync(int id)
        {
            var product = await _db.FindProductAsync(id);
            if (product == null)
            {
                return null;
            }
            return product;
        }

        public async Task<ProductDTO> FindProductDetailsByIdAsync(int id)
        {
            var product = await _db.FindProductAsync(id);
            if (product == null)
            {
                return null;
            }
            return product;
        }

        public async Task<ProductStockDTO> FindProductStockByIdAsync(int id)
        {
            var stock = await _productStockRepository.FindProductStockAsync(id);
            if (stock == null)
            {
                return null;
            }
            return stock;
        }


        public List<ProductDTO> GetProductsByMarketplaceAsync(int marketplaceId)
        {
            var products = _db.GetAllProductsByMarketplaceAsync(marketplaceId).ToList();
            return products;
        }

        public async Task<bool> ProductExistsBySKUAsync(string sku)
        {
            return await _db.ProductExistsBySKUAsync(sku);
        }

        public async Task<int?> GetOdooProductIdByLocalProductIdAsync(int productId)
        {
            return await _db.GetOdooProductIdByLocalProductIdAsync(productId);
        }

        public async Task<ProductDTO> GetProductByShopifyIdAsync(long shopifyId)
        {
            var product = await _db.GetByShopifyIdAsync(shopifyId);

            if (product == null)
            {
                return null;
            }

            return product;
        }

        public async Task<bool> IsSkuUniqueAsync(string sku)
        {
            var existingProduct = await _db.IsSkuUniqueAsync(sku);
            return existingProduct;
        }
        public async Task<List<ProductDTO>> GetAllFromOdooAsync()
        {
            if (!await _odoo.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            var result = await _odoo.CallMethodAsync("product.product", "search_read", new object[]
            {
            new object[] {},
            new string[] { "id", "name", "default_code", "barcode" }
            });

            var list = new List<ProductDTO>();
            if (result.HasValue)
            {
                foreach (var item in result.Value.EnumerateArray())
                {
                    string name = item.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String
                        ? nameProp.GetString()
                        : string.Empty;

                    string sku = item.TryGetProperty("default_code", out var skuProp) && skuProp.ValueKind == JsonValueKind.String
                        ? skuProp.GetString()
                        : string.Empty;

                    string gtin = item.TryGetProperty("barcode", out var bcProp) && bcProp.ValueKind == JsonValueKind.String
                        ? bcProp.GetString()
                        : string.Empty;

                    list.Add(new ProductDTO
                    {
                        Name = name,
                        Sku = sku,
                        GTIN = gtin
                    });
                }
            }
            return list;
        }

        public async Task<ProductDTO> CreateProductWithDetailsAsync(ProductDTO product)
        {
            if (!await _odoo.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            int? gpsrId = null;
            int? salesChannelId = null;
            int? manufacturerId = null;
            int? conditionId = null;
            int? groupId = null;
            int? attributeId = null;
            int? stockId = null;
            int? productId = null;
            int? odooId = null;
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();
            try
            {
                var existingProduct = await _db.FindProductBySKUAsync(product.Sku);
                if (existingProduct != null)
                {
                    return new ProductDTO { Id = existingProduct ?? 0 };
                }
                var gpsrDto = _mapper.Map<ResponsiblePersonGPSRDto>(product);
                gpsrId = await _gpsrService.CreateAsync(gpsrDto);

                var salesChannelDto = _mapper.Map<SalesChannelProductMappingDto>(product);
                salesChannelDto.MarketplaceId = product.kMarketplaceAccountId ?? 0;
                salesChannelId = await _salesMappingService.CreateAsync(salesChannelDto);

                var manufacturerDto = _mapper.Map<ManufacturerDto>(product);
                manufacturerId = await _manufacturerService.AddAsync(manufacturerDto);

                var conditionDto = _mapper.Map<ConditionDto>(product);
                conditionId = await _conditionService.AddAsync(conditionDto);

                groupId = await _groupService.AddAsync(new AttributeGroupDto
                {
                    GroupName = product.AttributeGroupName
                });

                //var attributeDto = _mapper.Map<AttributeDto>(product);
                //attributeDto.AttributeGroupId = groupId ?? 0;
                //attributeId = await _attributeService.AddAsync(attributeDto);

                var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);
                var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;

                if (!product.OdooId.HasValue)
                {
                    odooId = await PushTemplateToOdooAsync(product);
                    if (!odooId.HasValue)
                        return new ProductDTO { Id = 0 };
                }


                product.ResponsiblePersonGPSRId = gpsrId;
                product.SalesChannelProductMappingId = salesChannelId;
                product.ManufacturerId = manufacturerId ?? 0;
                product.ConditionId = conditionId;
                product.AttributeId = attributeId;
                product.OdooId = odooId > 0 ? odooId : product.OdooId;
                product.VatTypeId = 1;
                product.CategoryId = category?.ProductCategoryId > 0 ? category.ProductCategoryId : 1;
                product.SupplierId = product.SupplierId > 0 ? product.SupplierId : 1;

                productId = await _db.InsertProductAsync(product);


                foreach (var variant in product.Variants)
                {
                    string displayName =
                            $"{product.Name} " +
                            string.Join(" ",
                                variant.Attributes.Select(kv => kv.Value));
                    var varRow = new tProductVariant
                    {
                        SKU = variant.Sku ?? string.Empty,
                        Barcode = variant.Barcode ?? string.Empty,
                        Price = variant.NetPrice,
                        Quantity = variant.Quantity,
                        Name = displayName.TrimEnd(),
                        Product_Id = productId
                    };

                    int variantId = await _db.InsertVariantAsync(varRow);

                    await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                    {
                        ProductVariantId = variantId,
                        WarehouseId = 1,
                        StockAvailable = variant.Quantity,
                        StockInDelivery = 0,
                        StockInOrders = 0
                    });

                    foreach (var (attrName, attrValue) in variant.Attributes)
                    {
                        int attrId = await _attributeService.GetOrCreateAttributeAsync(attrName);
                        int valueId = await _attributeService.GetOrCreateValueAsync(attrId, attrValue);
                        await _attributeService.LinkVariantAttributeAsync(variantId, valueId);
                    }
                }
                if (product.Variants.Count == 0)
                {
                    string displayName =
                            $"{product.Name} ";
                    var varRow = new tProductVariant
                    {
                        SKU = product.Sku ?? string.Empty,
                        Barcode = product.GTIN,
                        Price = (decimal)product.NetPrice,
                        Quantity = product.Quantity,
                        Name = displayName.TrimEnd(),
                        Product_Id = productId
                    };

                    int variantId = await _db.InsertVariantAsync(varRow);

                    await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                    {
                        ProductVariantId = variantId,
                        WarehouseId = 1,
                        StockAvailable = product.Quantity,
                        StockInDelivery = 0,
                        StockInOrders = 0
                    });


                    int attrId = await _attributeService.GetOrCreateAttributeAsync(product.Name);
                    int valueId = await _attributeService.GetOrCreateValueAsync(attrId, product.Name);
                    await _attributeService.LinkVariantAttributeAsync(variantId, valueId);
                }

                var descriptionDto = _mapper.Map<ProductDescriptionDto>(product);
                descriptionDto.ProductId = productId ?? 0;
                descriptionDto.LanguageId = 1;
                await _descriptionService.CreateAsync(descriptionDto);
                product.Id = productId ?? 0;
                //await AdjustQuantityUsingWizardAsync(product.OdooId ?? 0, product?.Quantity ?? 0);
                await tx.CommitAsync();
                return product;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new ProductDTO { Id = 0 };
            }
        }
        //string BuildSku(string root, IDictionary<string, string> attrs)
        //=> $"{root}-{attrs[key][0]}-{attrs[]}";


        public async Task<ProductDTO> CreateProductwithoutOdooAsync(ProductDTO product)
        {
            int? gpsrId = null;
            int? salesChannelId = null;
            int? manufacturerId = null;
            int? conditionId = null;
            int? groupId = null;
            int? attributeId = null;
            int? stockId = null;
            int? productId = null;
            int? odooId = null;
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();
            try
            {
                var existingProduct = await _db.FindProductBySKUAsync(product.Sku);
                if (existingProduct != null)
                {
                    return new ProductDTO { Id = existingProduct ?? 0 };
                }
                var gpsrDto = _mapper.Map<ResponsiblePersonGPSRDto>(product);
                gpsrId = await _gpsrService.CreateAsync(gpsrDto);

                var salesChannelDto = _mapper.Map<SalesChannelProductMappingDto>(product);
                salesChannelDto.MarketplaceId = product.kMarketplaceAccountId ?? 0;
                salesChannelId = await _salesMappingService.CreateAsync(salesChannelDto);

                var manufacturerDto = _mapper.Map<ManufacturerDto>(product);
                manufacturerId = await _manufacturerService.AddAsync(manufacturerDto);

                var conditionDto = _mapper.Map<ConditionDto>(product);
                conditionId = await _conditionService.AddAsync(conditionDto);

                groupId = await _groupService.AddAsync(new AttributeGroupDto
                {
                    GroupName = product.AttributeGroupName
                });

                //var attributeDto = _mapper.Map<AttributeDto>(product);
                //attributeDto.AttributeGroupId = groupId ?? 0;
                //attributeId = await _attributeService.AddAsync(attributeDto);

                //var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);
                //var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;

                //if (!product.OdooId.HasValue)
                //{
                //    odooId = await PushTemplateToOdooAsync(product);
                //    if (!odooId.HasValue)
                //        return new ProductDTO { Id = 0 };
                //}


                product.ResponsiblePersonGPSRId = gpsrId;
                product.SalesChannelProductMappingId = salesChannelId;
                product.ManufacturerId = manufacturerId ?? 0;
                product.ConditionId = conditionId;
                product.AttributeId = attributeId;
                product.OdooId = odooId > 0 ? odooId : product.OdooId;
                product.VatTypeId = 1;
                product.CategoryId = product.CategoryId;
                product.SupplierId = product.SupplierId > 0 ? product.SupplierId : 1;

                productId = await _db.InsertProductAsync(product);


                foreach (var variant in product.Variants)
                {
                    string displayName =
                            $"{product.Name} " +
                            string.Join(" ",
                                variant.Attributes.Select(kv => kv.Value));
                    var varRow = new tProductVariant
                    {
                        SKU = variant.Sku ?? string.Empty,
                        Barcode = variant.Barcode ?? string.Empty,
                        Price = variant.NetPrice,
                        Quantity = variant.Quantity,
                        Name = displayName.TrimEnd(),
                        Product_Id = productId,
                        OdooId = variant.OdooId
                    };

                    int variantId = await _db.InsertVariantAsync(varRow);

                    await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                    {
                        ProductVariantId = variantId,
                        WarehouseId = 1,
                        StockAvailable = variant.Quantity,
                        StockInDelivery = 0,
                        StockInOrders = 0
                    });

                    foreach (var (attrName, attrValue) in variant.Attributes)
                    {
                        int attrId = await _attributeService.GetOrCreateAttributeAsync(attrName);
                        int valueId = await _attributeService.GetOrCreateValueAsync(attrId, attrValue);
                        await _attributeService.LinkVariantAttributeAsync(variantId, valueId);
                    }
                }
                if (product.Variants.Count == 0)
                {
                    string displayName =
                            $"{product.Name} ";
                    var varRow = new tProductVariant
                    {
                        SKU = product.Sku ?? string.Empty,
                        Barcode = product.GTIN,
                        Price = (decimal)product.NetPrice,
                        Quantity = product.Quantity,
                        Name = displayName.TrimEnd(),
                        Product_Id = productId
                    };

                    int variantId = await _db.InsertVariantAsync(varRow);

                    await _productStockRepository.CreateProductStockAsync(new ProductStockDTO
                    {
                        ProductVariantId = variantId,
                        WarehouseId = 1,
                        StockAvailable = product.Quantity,
                        StockInDelivery = 0,
                        StockInOrders = 0
                    });


                    int attrId = await _attributeService.GetOrCreateAttributeAsync(product.Name);
                    int valueId = await _attributeService.GetOrCreateValueAsync(attrId, product.Name);
                    await _attributeService.LinkVariantAttributeAsync(variantId, valueId);
                }

                var descriptionDto = _mapper.Map<ProductDescriptionDto>(product);
                descriptionDto.ProductId = productId ?? 0;
                descriptionDto.LanguageId = 1;
                await _descriptionService.CreateAsync(descriptionDto);
                product.Id = productId ?? 0;
                //await AdjustQuantityUsingWizardAsync(product.OdooId ?? 0, product?.Quantity ?? 0);
                await tx.CommitAsync();
                return product;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return new ProductDTO { Id = 0 };
            }
        }



        public async Task<bool> UpdateProductWithDetailsAsync(ProductDTO product)
        {
            if (!await _odoo.AuthenticateAsync())
                return false;
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();


            try
            {
                // Update ResponsiblePersonGPSR
                var gpsrDto = _mapper.Map<ResponsiblePersonGPSRDto>(product);
                await _gpsrService.UpdateAsync(gpsrDto);

                // ✅ Update SalesChannelProductMapping
                var salesChannelDto = _mapper.Map<SalesChannelProductMappingDto>(product);
                await _salesMappingService.UpdateAsync(salesChannelDto);

                // ✅ Update Manufacturer
                var manufacturerDto = _mapper.Map<ManufacturerDto>(product);
                await _manufacturerService.UpdateAsync(manufacturerDto);

                // ✅ Update Condition
                var conditionDto = _mapper.Map<ConditionDto>(product);
                await _conditionService.UpdateAsync(conditionDto);

                // Update Attribute Group and Attribute
                var attr = await _attributeService.GetByIdAsync(product.AttributeId ?? 0);
                if (attr is not null)
                {
                    var groupDto = _mapper.Map<AttributeGroupDto>(product);
                    groupDto.AttributeGroupId = attr.AttributeGroupId;
                    await _groupService.UpdateAsync(groupDto);

                    var attrDto = _mapper.Map<AttributeDto>(product);
                    attrDto.AttributeGroupId = attr.AttributeGroupId;
                    await _attributeService.UpdateAsync(attrDto);
                }

                // Warehouse stock (template level)
                var stockDto = _mapper.Map<ProductStockDTO>(product);
                stockDto.WarehouseId = 1;
                await _productStockRepository.UpdateProductStockAsync(stockDto);


                await _db.UpdateVariants(product);
                // Update Product Stock
                //var stockDto = _mapper.Map<ProductStockDTO>(product);
                //stockDto.WarehouseId = 1;
                //await _productStockRepository.UpdateProductStockAsync(stockDto);

                // Update Product in Odoo
                var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);
                var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;


                var success = await UpdateOdooAsync(product);
                if (!success)
                    return false;


                // Update product in DB
                await _db.UpdateProductAsync(product);
                var productDescription = await _descriptionService.FindByProductIdAsync(product.Id);
                var descriptionDto = _mapper.Map<ProductDescriptionDto>(product);
                descriptionDto.ProductDescriptionId = productDescription?.kProductDescriptionId ?? 0;
                descriptionDto.LanguageId = 1;
                await _descriptionService.UpdateAsync(descriptionDto);
                await tx.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return false;
            }
        }


        public async Task<bool> UpdateProductWithoutOdooAsync(ProductDTO product)
        {
            await using var tx = await _appDbContext.Database.BeginTransactionAsync();


            try
            {
                // Update ResponsiblePersonGPSR
                var gpsrDto = _mapper.Map<ResponsiblePersonGPSRDto>(product);
                await _gpsrService.UpdateAsync(gpsrDto);

                // ✅ Update SalesChannelProductMapping
                var salesChannelDto = _mapper.Map<SalesChannelProductMappingDto>(product);
                await _salesMappingService.UpdateAsync(salesChannelDto);

                // ✅ Update Manufacturer
                var manufacturerDto = _mapper.Map<ManufacturerDto>(product);
                await _manufacturerService.UpdateAsync(manufacturerDto);

                // ✅ Update Condition
                var conditionDto = _mapper.Map<ConditionDto>(product);
                await _conditionService.UpdateAsync(conditionDto);

                // Update Attribute Group and Attribute
                var attr = await _attributeService.GetByIdAsync(product.AttributeId ?? 0);
                if (attr is not null)
                {
                    var groupDto = _mapper.Map<AttributeGroupDto>(product);
                    groupDto.AttributeGroupId = attr.AttributeGroupId;
                    await _groupService.UpdateAsync(groupDto);

                    var attrDto = _mapper.Map<AttributeDto>(product);
                    attrDto.AttributeGroupId = attr.AttributeGroupId;
                    await _attributeService.UpdateAsync(attrDto);
                }

                // Warehouse stock (template level)
                var stockDto = _mapper.Map<ProductStockDTO>(product);
                stockDto.WarehouseId = 1;
                await _productStockRepository.UpdateProductStockAsync(stockDto);


                await _db.UpdateVariants(product);
                // Update Product Stock
                //var stockDto = _mapper.Map<ProductStockDTO>(product);
                //stockDto.WarehouseId = 1;
                //await _productStockRepository.UpdateProductStockAsync(stockDto);

                // Update Product in Odoo
                var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);
                var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;


                //var success = await UpdateOdooAsync(product);
                //if (!success)
                //    return false;


                // Update product in DB
                await _db.UpdateProductAsync(product);
                var productDescription = await _descriptionService.FindByProductIdAsync(product.Id);
                var descriptionDto = _mapper.Map<ProductDescriptionDto>(product);
                descriptionDto.ProductDescriptionId = productDescription?.kProductDescriptionId ?? 0;
                descriptionDto.LanguageId = 1;
                await _descriptionService.UpdateAsync(descriptionDto);
                await tx.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return false;
            }
        }

        public async Task<ProductDTO> UpdateProductAsync(ProductDTO product)
        {
            var existing = await GetProductByIdAsync(product.Id);
            if (existing == null)
                return new ProductDTO { Id = existing.Id };

            product.OdooId = existing.OdooId;

            if (!await _odoo.AuthenticateAsync())
                return null;

            var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);

            var odooFields = new
            {
                name = product.Name,
                default_code = product.Sku,
                barcode = product.GTIN,
                list_price = product.NetPrice,
                categ_id = category?.OdooId > 0 ? category.OdooId : 1,
                qty_available = product.Quantity
            };

            if (product.OdooId.HasValue)
            {
                var updated = await _odoo.UpdateRecordAsync("product.product", product.OdooId.Value, odooFields);
                if (!updated) throw new Exception("Odoo update failed");
            }

            await _db.UpdateProductAsync(product);
            //await AdjustQuantityUsingWizardAsync(product.OdooId.Value, product.Quantity);
            return product;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await GetProductByIdAsync(productId);
            if (product == null)
                return false;

            await _db.DeleteProductAsync(productId);

            if (product.OdooId.HasValue)
            {
                if (!await _odoo.AuthenticateAsync())
                    return false;
                var success = await _odoo.DeleteRecordAsync("product.product", product.OdooId.Value);
                if (!success) return false;
            }
            return true;
        }

        public async Task<bool> DeleteProductWithDetailsAsync(int productId)
        {
            var product = await _db.FindProductAsync(productId);
            if (product == null)
                return false;

            try
            {
                // Delete Description
                var description = await _descriptionService.FindByProductIdAsync(productId);
                if (description != null && description.kProductDescriptionId > 0)
                    await _descriptionService.DeleteAsync(description.kProductDescriptionId);

                // Delete Stock
                if (product.ProductStockId.HasValue)
                    await _productStockRepository.DeleteProductStockAsync(product.ProductStockId.Value);

                // Delete Manufacturer
                if (product.ManufacturerId > 0)
                    await _manufacturerService.DeleteAsync(product.ManufacturerId);

                // Delete Condition
                if (product.ConditionId.HasValue)
                    await _conditionService.DeleteAsync(product.ConditionId.Value);

                // Delete Attribute + Group
                if (product.AttributeId.HasValue)
                {
                    var attr = await _attributeService.GetByIdAsync(product.AttributeId.Value);
                    if (attr != null)
                    {
                        if (attr.AttributeGroupId > 0)
                            await _groupService.DeleteAsync(attr.AttributeGroupId);

                        await _attributeService.DeleteAsync(attr.AttributeId);
                    }
                }

                // Delete GPSR
                if (product.ResponsiblePersonGPSRId.HasValue)
                    await _gpsrService.DeleteAsync(product.ResponsiblePersonGPSRId.Value);

                // Delete SalesChannel Mapping
                if (product.SalesChannelProductMappingId.HasValue)
                    await _salesMappingService.DeleteAsync(product.SalesChannelProductMappingId.Value);

                // Delete main product record
                await _db.DeleteProductAsync(productId);

                // Delete in Odoo
                if (product.OdooId.HasValue)
                {
                    if (!await _odoo.AuthenticateAsync())
                        return false;

                    var odooDeleted = await _odoo.DeleteRecordAsync("product.product", product.OdooId.Value);
                    if (!odooDeleted)
                        return false; // Odoo delete failed
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteProductWithoutOdooAsync(int productId)
        {
            var product = await _db.FindProductAsync(productId);
            if (product == null)
                return false;

            try
            {
                // Delete Description
                var description = await _descriptionService.FindByProductIdAsync(productId);
                if (description != null && description.kProductDescriptionId > 0)
                    await _descriptionService.DeleteAsync(description.kProductDescriptionId);

                // Delete Stock
                if (product.ProductStockId.HasValue)
                    await _productStockRepository.DeleteProductStockAsync(product.ProductStockId.Value);

                // Delete Manufacturer
                if (product.ManufacturerId > 0)
                    await _manufacturerService.DeleteAsync(product.ManufacturerId);

                // Delete Condition
                if (product.ConditionId.HasValue)
                    await _conditionService.DeleteAsync(product.ConditionId.Value);

                // Delete Attribute + Group
                if (product.AttributeId.HasValue)
                {
                    var attr = await _attributeService.GetByIdAsync(product.AttributeId.Value);
                    if (attr != null)
                    {
                        if (attr.AttributeGroupId > 0)
                            await _groupService.DeleteAsync(attr.AttributeGroupId);

                        await _attributeService.DeleteAsync(attr.AttributeId);
                    }
                }

                // Delete GPSR
                if (product.ResponsiblePersonGPSRId.HasValue)
                    await _gpsrService.DeleteAsync(product.ResponsiblePersonGPSRId.Value);

                // Delete SalesChannel Mapping
                if (product.SalesChannelProductMappingId.HasValue)
                    await _salesMappingService.DeleteAsync(product.SalesChannelProductMappingId.Value);

                // Delete main product record
                await _db.DeleteProductAsync(productId);

                // Delete in Odoo
                //if (product.OdooId.HasValue)
                //{
                //    if (!await _odoo.AuthenticateAsync())
                //        return false;

                //    var odooDeleted = await _odoo.DeleteRecordAsync("product.product", product.OdooId.Value);
                //    if (!odooDeleted)
                //        return false; // Odoo delete failed
                //}

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public async Task<int> PushTemplateToOdooAsync(ProductDTO tpl)
        //{
        //    /* 0. LOGIN -------------------------------------------------------- */
        //    if (!await _odoo.AuthenticateAsync())
        //        throw new InvalidOperationException("Odoo auth failed");

        //    /* 1. product.template ---------------------------------------------- */
        //    int tmplId = await _odoo.GetOrCreateIdAsync(
        //        "product.template",
        //        _odoo.Dom(("name", "=", tpl.Name)),
        //        new
        //        {
        //            name = tpl.Name,
        //            default_code = tpl.Sku,
        //            categ_id = 1,   // single int
        //            type = "product",
        //            detailed_type = "product",
        //            sale_ok = true,
        //            purchase_ok = true,
        //            tracking = "none",
        //            list_price = tpl.PriceWithTax,
        //            qty_available = tpl.Quantity,
        //            standard_price = tpl.PriceWithTax, // cost price

        //            /* Units of measure (1 = “Units” in demo data) */
        //            uom_id = 1,
        //            uom_po_id = 1,

        //            /* warn the user on sale / purchase lines */
        //            sale_line_warn = "warning",
        //            sale_line_warn_msg = "Check stock before sale",
        //            purchase_line_warn = "warning",
        //            purchase_line_warn_msg = "Request quality certificate",

        //            /* DO NOT send product_variant_ids here */
        //        });

        //    /* 2. collect attributes/values ------------------------------------- */
        //    var attrValueIds = new Dictionary<string, List<int>>();

        //    foreach (var v in tpl.Variants)
        //    {
        //        foreach (KeyValuePair<string, string> kv in v.Attributes)   // 👈 no deconstruct
        //        {
        //            string attr = kv.Key;
        //            string val = kv.Value;

        //            int attrId = await _odoo.GetOrCreateIdAsync(
        //                "product.attribute",
        //                _odoo.Dom(("name", "=", attr)),
        //                new { name = attr });

        //            int valId = await _odoo.GetOrCreateIdAsync(
        //                "product.attribute.value",
        //                _odoo.Dom(("name", "=", val), ("attribute_id", "=", attrId)),
        //                new { name = val, attribute_id = attrId });

        //            if (!attrValueIds.TryGetValue(attr, out var list))
        //                attrValueIds[attr] = list = new();
        //            if (!list.Contains(valId)) list.Add(valId);
        //        }
        //    }

        //    /* 3. attribute lines on template ----------------------------------- */
        //    foreach (var (attr, valIds) in attrValueIds)
        //    {
        //        int attrId = await _odoo.GetOrCreateIdAsync("product.attribute",
        //                                                    _odoo.Dom(("name", "=", attr)),
        //                                                    new { name = attr });

        //        int lineId = await _odoo.GetOrCreateIdAsync(
        //            "product.template.attribute.line",
        //            _odoo.Dom(("product_tmpl_id", "=", tmplId), ("attribute_id", "=", attrId)),
        //            new
        //            {
        //                product_tmpl_id = tmplId,
        //                attribute_id = attrId,
        //                value_ids = new object[] { new object[] { 6, 0, valIds.ToArray() } }
        //            });

        //        foreach (int valId in valIds)
        //        {
        //            decimal extra = LookupPriceExtra(attr, valId, tpl); // your own rule

        //            int ptavId = await _odoo.GetOrCreateIdAsync(
        //                "product.template.attribute.value",
        //                _odoo.Dom(("attribute_line_id", "=", lineId),
        //                          ("product_attribute_value_id", "=", valId)),
        //                new
        //                {
        //                    attribute_line_id = lineId,
        //                    product_tmpl_id = tmplId,
        //                    product_attribute_value_id = valId,
        //                    price_extra = extra
        //                });

        //            await _odoo.UpdateRecordAsync("product.template.attribute.value",
        //                                          ptavId,
        //                                          new { price_extra = extra });
        //        }
        //    }
        //    var category = await _categories.GetByIdAsync(tpl.CategoryId ?? 0);
        //    var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;
        //    /* 4. create / update variants -------------------------------------- */
        //    foreach (var v in tpl.Variants)
        //    {
        //        var valueIds = new List<int>();
        //        foreach (KeyValuePair<string, string> kv in v.Attributes)
        //        {
        //            int valId = await _odoo.GetIdAsync("product.attribute.value",
        //                                               _odoo.Dom(("name", "=", kv.Value)));
        //            valueIds.Add(valId);
        //        }

        //        if (valueIds == null || valueIds.Count == 0)
        //        {
        //            Console.WriteLine($"⚠️ No attribute values found for variant SKU. Skipping...", v.Sku);
        //            continue;
        //        }



        //    }

        //    var result = await _odoo.CallMethodAsync(
        //        "product.product",
        //        "search_read",
        //        new object[]                      // positional args array
        //        {
        //            new object[]                  // 1️⃣  domain
        //            {
        //                new object[] { "product_tmpl_id", "=", tmplId },
        //                new object[] { "active", "in", new object[] { true, false } }
        //            },
        //            new[]                         // 2️⃣  list of fields to read
        //            {
        //                "id", "default_code", "barcode", "product_template_variant_value_ids"
        //            }

        //        });


        //    var productIds = new List<int>();
        //    if (result is JsonElement elem && elem.ValueKind == JsonValueKind.Array)
        //    {
        //        foreach (var rec in elem.EnumerateArray())
        //        {
        //            if (rec.TryGetProperty("id", out var idProp) &&
        //                idProp.ValueKind == JsonValueKind.Number)
        //            {
        //                productIds.Add(idProp.GetInt32());
        //            }
        //        }
        //    }

        //    var variants = tpl.Variants.ToList();
        //    var productsIds = productIds;

        //    int count = Math.Min(variants.Count, productsIds.Count);

        //    for (int i = 0; i < count; i++)
        //    {
        //        var v = variants[i];
        //        int prodId = productsIds[i];

        //        var odooFields = new
        //        {
        //            name = tpl.Name,
        //            default_code = v.Sku,
        //            barcode = v.Barcode,
        //            list_price = v.PriceWithTax,
        //            categ_id = 1,
        //            qty_available = v.Quantity
        //        };

        //        await _odoo.UpdateRecordAsync("product.product", prodId, odooFields);
        //        await AdjustQuantityUsingWizardAsync(prodId, tmplId, v.Quantity);
        //    }




        //    return tmplId;
        //}
        public async Task<int> PushTemplateToOdooAsync(ProductDTO tpl)
        {
            /* 1. CREATE/UPDATE product.template ---------------------------------------------- */
            int tmplId = await _odoo.GetOrCreateIdAsync(
                "product.template",
                _odoo.Dom(("name", "=", tpl.Name)),
                new
                {
                    name = tpl.Name,
                    default_code = tpl.Sku,
                    categ_id = 1,   // Default category (You can modify as needed)
                    type = "product",
                    detailed_type = "product",
                    sale_ok = true,
                    purchase_ok = true,
                    tracking = "none",
                    list_price = tpl.NetPrice,
                    qty_available = tpl.Quantity,
                    standard_price = tpl.NetPrice, // cost price

                    /* Units of measure (1 = “Units” in demo data) */
                    uom_id = 1,
                    uom_po_id = 1,

                    /* warn the user on sale / purchase lines */
                    sale_line_warn = "warning",
                    sale_line_warn_msg = "Check stock before sale",
                    purchase_line_warn = "warning",
                    purchase_line_warn_msg = "Request quality certificate",
                });

            /* 2. CREATE ATTRIBUTES AND ATTRIBUTE VALUES ------------------------------------- */
            var attrValueIds = new Dictionary<string, List<int>>();

            foreach (var v in tpl.Variants)
            {
                foreach (KeyValuePair<string, string> kv in v.Attributes) // Attributes for variants
                {
                    string attr = kv.Key;
                    string val = kv.Value;

                    // Get or create attribute ID
                    int attrId = await _odoo.GetOrCreateIdAsync(
                        "product.attribute",
                        _odoo.Dom(("name", "=", attr)),
                        new { name = attr });

                    // Get or create attribute value ID
                    int valId = await _odoo.GetOrCreateIdAsync(
                        "product.attribute.value",
                        _odoo.Dom(("name", "=", val), ("attribute_id", "=", attrId)),
                        new { name = val, attribute_id = attrId });

                    if (!attrValueIds.TryGetValue(attr, out var list))
                        attrValueIds[attr] = list = new List<int>();

                    if (!list.Contains(valId))
                        list.Add(valId);
                }
            }

            /* 3. CREATE ATTRIBUTE LINES ON TEMPLATE ----------------------------------- */
            foreach (var (attr, valIds) in attrValueIds)
            {
                int attrId = await _odoo.GetOrCreateIdAsync("product.attribute",
                                                            _odoo.Dom(("name", "=", attr)),
                                                            new { name = attr });

                // Create product.template.attribute.line
                int lineId = await _odoo.GetOrCreateIdAsync(
                    "product.template.attribute.line",
                    _odoo.Dom(("product_tmpl_id", "=", tmplId), ("attribute_id", "=", attrId)),
                    new
                    {
                        product_tmpl_id = tmplId,
                        attribute_id = attrId,
                        value_ids = new object[] { new object[] { 6, 0, valIds.ToArray() } }
                    });

                // Create product.template.attribute.value for each variant
                foreach (int valId in valIds)
                {
                    decimal extra = LookupPriceExtra(attr, valId, tpl); // Custom price extra logic (optional)

                    int ptavId = await _odoo.GetOrCreateIdAsync(
                        "product.template.attribute.value",
                        _odoo.Dom(("attribute_line_id", "=", lineId),
                                  ("product_attribute_value_id", "=", valId)),
                        new
                        {
                            attribute_line_id = lineId,
                            product_tmpl_id = tmplId,
                            product_attribute_value_id = valId,
                            price_extra = extra
                        });

                    await _odoo.UpdateRecordAsync("product.template.attribute.value",
                                                  ptavId,
                                                  new { price_extra = extra });
                }
            }

            var category = await _categories.GetByIdAsync(tpl.CategoryId ?? 0);
            var odooCategoryId = category?.OdooId > 0 ? category.OdooId : 1;

            /* 4. CREATE OR UPDATE VARIANTS -------------------------------------- */
            var variants = tpl.Variants.ToList();

            foreach (var v in variants)
            {
                var valueIds = new List<int>();
                foreach (KeyValuePair<string, string> kv in v.Attributes)
                {
                    int valId = await _odoo.GetIdAsync("product.attribute.value",
                                                       _odoo.Dom(("name", "=", kv.Value)));
                    valueIds.Add(valId);
                }

                if (valueIds.Count == 0)
                {
                    Console.WriteLine($"⚠️ No attribute values found for variant SKU {v.Sku}. Skipping...");
                    continue;
                }

                // Create the variant using the product template ID (tmplId)
                var variantFields = new Dictionary<string, object>
                {
                    ["product_tmpl_id"] = tmplId,
                    ["default_code"] = v.Sku,
                    ["barcode"] = v.Barcode,
                    ["list_price"] = v.NetPrice,
                    ["categ_id"] = odooCategoryId, // Set category ID
                    ["qty_available"] = v.Quantity,
                    ["attribute_value_ids"] = valueIds.ToArray()
                };

                int variantId = await _odoo.CreateRecordAsync("product.product", variantFields) ?? 0;

                if (variantId != null && variantId > 0)
                {
                    // Update local database with the Odoo variant ID
                    await _db.UpdateOdooProductVariantIdAsync(v.Sku, variantId);

                    Console.WriteLine("✅ Variant {sku} created in Odoo with ID {variantOdooId}.", v.Sku, variantId);
                }
                else
                {
                    Console.WriteLine("❌ Failed to create variant {sku} in Odoo.", v.Sku);
                }
            } 

            // Return the product template ID (tmplId)
            return tmplId;
        }



        private async Task<bool> UpdateOdooAsync(ProductDTO product)
        {
            if (!await _odoo.AuthenticateAsync())
                return false;

            /* 1. Update Template Info -------------------------------------------- */
            int templateId = product.OdooId ?? 0;
            if (templateId <= 0)
                return false;

            var category = await _categories.GetByIdAsync(product.CategoryId ?? 0);
            int odooCategoryId = category?.OdooId ?? 1;

            var templateFields = new
            {
                name = product.Name,
                default_code = product.Sku,
                barcode = product.GTIN,
                list_price = product.NetPrice,
                qty_available = product.Quantity,
                categ_id = 1,
                standard_price = product.NetPrice,
                sale_ok = true,
                purchase_ok = true,
                type = "product",
                detailed_type = "product",
                uom_id = 1,
                uom_po_id = 1,
                sale_line_warn = "warning",
                sale_line_warn_msg = "Check stock before sale",
                purchase_line_warn = "warning",
                purchase_line_warn_msg = "Request quality certificate"
            };

            var success = await _odoo.UpdateRecordAsync("product.template", templateId, templateFields);
            if (!success) return false;

            /* 2. Update Variants -------------------------------------------------- */
            var searchResult = await _odoo.CallMethodAsync("product.product", "search_read", new object[]
            {
        new object[]
        {
            new object[] { "product_tmpl_id", "=", templateId },
            new object[] { "active", "in", new object[] { true, false } }
        },
        new[]
        {
            "id", "default_code", "barcode", "product_template_variant_value_ids"
        }
            });

            var odooProductIds = new List<int>();
            if (searchResult is JsonElement element && element.ValueKind == JsonValueKind.Array)
            {
                foreach (var rec in element.EnumerateArray())
                {
                    if (rec.TryGetProperty("id", out var idProp) &&
                        idProp.ValueKind == JsonValueKind.Number)
                    {
                        odooProductIds.Add(idProp.GetInt32());
                    }
                }
            }

            var variants = product.Variants.ToList();
            int count = Math.Min(variants.Count, odooProductIds.Count);

            for (int i = 0; i < count; i++)
            {
                var variant = variants[i];
                int odooProdId = odooProductIds[i];

                var variantFields = new
                {
                    name = product.Name,
                    default_code = variant.Sku,
                    barcode = variant.Barcode,
                    list_price = variant.NetPrice,
                    categ_id = odooCategoryId,
                    qty_available = variant.Quantity
                };

                await _odoo.UpdateRecordAsync("product.product", odooProdId, variantFields);
                await AdjustQuantityUsingWizardAsync(odooProdId, templateId, variant.Quantity);
            }

            return true;
        }





        private decimal LookupPriceExtra(string attr, int valId, ProductDTO tpl)
        {

            // quick/dirty: inspect the value name via cache/read
            string valueName = _odoo.CallMethodAsync("product.attribute.value", "read",
                                                     new object[] { new[] { valId } },
                                                     new { fields = new[] { "name" } })
                                   .Result?[0].GetProperty("name").GetString() ?? "";

            foreach (var v in tpl.Variants)
            {
                if (v.Attributes is IDictionary<string, string> dict &&
                    dict.TryGetValue(attr, out var attrValue) &&
                    attrValue == valueName)
                {
                    return v.NetPrice;
                }

            }

            return 0;
        }

        public async Task<BatchImportResult> BatchImportProductsAsync(List<ProductDTO> products)
        {
            var result = new BatchImportResult { Total = products.Count };

            foreach (var product in products)
            {
                try
                {
                    await _db.InsertProductAsync(product);
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"SKU {product.Sku}: {ex.Message}");
                }
            }

            return result;
        }
        /// <summary>
        /// Sets On‑Hand Qty for one variant in WH/Stock (internal location id = 8 in demo).
        /// Works by running the 'Update Quantity' transient model and letting Odoo create
        /// /update the corresponding stock.quant.
        /// </summary>
        private async Task AdjustQuantityUsingWizardAsync(int productId, int productTempId, decimal qty)
        {
            int locationId = await GetDefaultInternalLocationIdAsync();
            if (locationId == 0)
                throw new InvalidOperationException("No internal stock location found in Odoo.");

            /* 1. create the transient wizard record ------------------------- */
            int? wizId = await _odoo.CreateRecordAsync("stock.change.product.qty", new
            {
                product_id = productId,
                //location_id = locationId,
                new_quantity = qty,
                product_tmpl_id = productTempId
            });

            /* 2. run the wizard -------------------------------------------- */
            await _odoo.CallMethodAsync(
                "stock.change.product.qty",
                "change_product_qty",
                new object[] { wizId });
        }

        /* ------------------------------------------------------------------ */
        /* Helper that finds a usable internal location ---------------------- */
        private async Task<int> GetDefaultInternalLocationIdAsync()
        {
            // 1. Try WH/Stock (English) or WH/Bestand (German)
            int locId = await _odoo.SearchFirstIdAsync(
                "stock.location",
                _odoo.Dom(
                    ("usage", "=", "internal"),
                    ("complete_name", "ilike", "WH/Stock")));

            if (locId != 0) return locId;

            locId = await _odoo.SearchFirstIdAsync(
                "stock.location",
                _odoo.Dom(
                    ("usage", "=", "internal"),
                    ("complete_name", "ilike", "WH/Bestand")));

            if (locId != 0) return locId;

            // 2. Fallback: *any* internal location of the current company
            locId = await _odoo.SearchFirstIdAsync(
                "stock.location",
                _odoo.Dom(("usage", "=", "internal")));

            return locId;   // may be 0 => caller will throw
        }


        public async Task<List<ProductDTO>> GetProductsNotInOdooAsync()
        {
           return await _db.GetProductsNotInOdooAsync();
        }


        public async Task UpdateOdooProductIdAsync(string sku, int odooId)
        {
            await _db.UpdateProductOdooIdAsync(sku, odooId);
        }

        public async Task<List<ProductDTO>> GetProductsBatchAsync(int skip, int take)
        {
            return (await _db.GetProductsBatchAsync(skip, take)).ToList();
        }

        public async Task<VariantDto?> FindVariantAsync(int id)
        {
            return await _db.FindVariantAsync(id);
        }



        //private async Task<bool> AdjustQuantityUsingWizardAsync(int productId, decimal newQuantity)
        //{
        //    var authenticated = await _odoo.AuthenticateAsync();
        //    if (!authenticated)
        //        return false;

        //    var wizard = new { product_id = productId, new_quantity = newQuantity, product_tmpl_id = productId };
        //    var wizardId = await _odoo.CreateRecordAsync("stock.change.product.qty", wizard);
        //    if (wizardId <= 0) return false;

        //    var result = await _odoo.CallMethodAsync("stock.change.product.qty", "change_product_qty", new object[] { wizardId });
        //    return true;
        //}
    }
}
