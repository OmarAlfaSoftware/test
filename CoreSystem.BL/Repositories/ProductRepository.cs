using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CoreSystem.BL.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly AttributeRepository _attributeRepository;
        public ProductRepository(AppDbContext context , IMapper mapper, AttributeRepository attributeRepository)
        {
            _context = context;
            _mapper = mapper;
            _attributeRepository = attributeRepository;
        }

        public List<ProductDTO> GetAllProductsAsync()
        {
            var data = _context.tProducts.AsNoTracking()
                .Include(p => p.tProductVariants)
                .Include(p => p.kManufacturer)
                .Include(p => p.kCondition)
                .Include(p => p.kResponsiblePersonGPSR)
                .Include(p => p.kSalesChannelProductMapping)
                .Include(p => p.Category)
                .Include(p => p.tProductVariants)
                .AsSplitQuery();
            return _mapper.Map<List<ProductDTO>>(data);
        }

        public IQueryable<ProductDTO> GetAll()
        {
            var list = _context.tProducts.AsNoTracking()
                .Include(p => p.tProductVariants)
                .Include(p => p.kManufacturer)
                .Include(p => p.kCondition)
                .Include(p => p.kResponsiblePersonGPSR)
                .Include(p => p.kSalesChannelProductMapping)
                .Include(p => p.Category)
                .AsSplitQuery();
                            //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider); ;
            return _mapper.Map<IQueryable<ProductDTO>>(list);
        }

        public async Task<ProductDTO?> FindProductAsync(int id)
        {
            var data =  await _context.tProducts
                .Include(p => p.tProductVariants)
                .Include(p => p.kManufacturer)
                .Include(p => p.kCondition)
                .Include(p => p.kResponsiblePersonGPSR)
                .Include(p => p.kSalesChannelProductMapping)
                .Include(p => p.Category)
                .Where(p => p.kProductId == id)
                .FirstOrDefaultAsync();
            //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
            return _mapper.Map<ProductDTO>(data);

        }
        public async Task<ProductDTO?> GetProductDataBySKU(string SKU)
        {
            //return await _context.tProducts
            //                .Include(p => p.tProductVariants)
            //                .Include(p => p.kManufacturer)
            //                .Include(p => p.kCondition)
            //                .Include(p => p.KAttribute)
            //                .Include(p => p.kResponsiblePersonGPSR)
            //                .Include(p => p.kSalesChannelProductMapping)
            //                .Include(p => p.Category)
            //                .ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
            //                .FirstOrDefaultAsync(p => p.Sku == SKU);
            var data = await _context.tProducts.AsNoTracking()
                            .Include(p => p.tProductVariants)
                            .Include(p => p.kManufacturer)
                            .Include(p => p.kCondition)
                            .Include(p => p.kResponsiblePersonGPSR)
                            .Include(p => p.kSalesChannelProductMapping)
                            .Include(p => p.Category)
                            .Include(p => p.tProductVariants)
                            .FirstOrDefaultAsync(p => p.sSku == SKU);
            return _mapper.Map<ProductDTO>(data);
        }


        public async Task<VariantDto?> GetVariantDataBySKU(string SKU)
        {
            var data = await _context.tProductVariants.AsNoTracking()
                            .Include(v => v.tVariant_Attributes)
                                .ThenInclude(va => va.AttributeValue)
                                    .ThenInclude(av => av.kAttribue)
                            .Include(v => v.tProductStocks)
                            .FirstOrDefaultAsync(p => p.SKU == SKU);
            return _mapper.Map<VariantDto>(data);
        }
        public Task<IQueryable<ProductDTO>> GetProductsBatchAsync(int skip, int take)
        {
            var data = _context.tProducts
                .Where(p => p.kOdooReference == null)
                .Skip(skip)
                .Take(take);
            return Task.FromResult(_mapper.Map<IQueryable<ProductDTO>>(data));
        }

        public async Task<VariantDto?> FindVariantAsync(int id)
        {
            var data = await _context.tProductVariants
                .Include(v => v.tVariant_Attributes)
                    .ThenInclude(va => va.AttributeValue)
                        .ThenInclude(av => av.kAttribue)
                .Include(v => v.tProductStocks)
                .Where(p => p.Id == id)
                .FirstOrDefaultAsync();
            //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
            return _mapper.Map<VariantDto>(data);

        }

        public async Task<ProductDTO?> FindProductAsyncM(int id)
        {
            var data =  await _context.tProducts
                .Where(p => p.kProductId == id)
                .Include(p => p.tProductVariants)
                .Include(p => p.kManufacturer)
                .Include(p => p.kCondition)
                .Include(p => p.kResponsiblePersonGPSR)
                .Include(p => p.kSalesChannelProductMapping)
                .Include(p => p.Category)
                //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return _mapper.Map<ProductDTO>(data);
        }

        public async Task<PaginatedDtoResult<ProductDTO>> Search(int page, int pageSize, string? searchterm, string? orderBy)
        {
            // ✅ Step 1: Build the filter expression (only if searchTerm is provided)
            Expression<Func<tProduct, bool>> filter =
                string.IsNullOrWhiteSpace(searchterm)
                    ? null
                    : p => p.sName.ToLower().Contains(searchterm.ToLower());

            // ✅ Step 2: Map orderBy string to expression (manual mapping)
            Expression<Func<tProduct, object>> orderByExpression = orderBy?.ToLower() switch
            {
                "name" => p => p.sName,
                "id" => p => p.kProductId,
                "price" => p => p.dNetprice,
                _ => null
            };

            // ✅ Step 3: If pageSize is -1 or 0, fetch all data without pagination
            if (pageSize == -1 || pageSize == 0)
            {
                var allProducts = await _context.tProducts
                    .Where(filter ?? (_ => true))  // Apply filter if exists
                    .OrderBy(orderByExpression ?? (p => p.kProductId))  // Apply sorting if exists
                    .ToListAsync();  // Fetch all products without pagination

                var result = _mapper.Map<List<ProductDTO>>(allProducts);

                return new PaginatedDtoResult<ProductDTO>
                {
                    TotalCount = result.Count,  // Total items count for "all"
                    TotalItems = result.Count,  // Same for total all items count
                    PageSize = result.Count,    // Page size is the count of items
                    CurrentPage = 1,            // Current page is 1 as we are not paginating
                    TotalPages = 1,             // Only one page
                    Items = result              // Return the result
                };
            }

            // ✅ Step 4: Call pagination helper for paginated results
            var resultPaginated = await new PaginationHelper(_mapper).GetPaginatedDtoAsync<tProduct, ProductDTO>(
                _context.tProducts,
                _mapper,
                page: page,
                pageSize: pageSize,
                filter: filter,
                orderBy: orderByExpression,
                descending: true
            );

            return resultPaginated;
        }

        public IQueryable<ProductDTO> GetAllProductsByMarketplaceAsync(int marketplaceId)
        {
            return _context.tProducts
                                 .Where(p => p.kMarketplaceAccountId == marketplaceId).ProjectTo<ProductDTO>(_mapper.ConfigurationProvider);
        }

        public async Task<int?> FindProductBySKUAsync(string sku)
        {
            return (await _context.tProducts
                .FirstOrDefaultAsync(p => p.sSku.ToLower() == sku.ToLower()))?.kProductId;
        }

        public async Task<ProductDTO?> GetByShopifyIdAsync(long shopifyId)
        {
            string sku = shopifyId.ToString();
            var data =  await _context.tProducts.FirstOrDefaultAsync(p => p.sSku == sku);
            return _mapper.Map<ProductDTO>(data);
        }

        public async Task<bool> IsSkuUniqueAsync(string sku)
        {
            return !await _context.tProducts.AnyAsync(p => p.sSku == sku);
        }


        public async Task<int?> InsertProductAsync(ProductDTO product)
        {


            if (!await IsSkuUniqueAsync(product.Sku))
            {
                throw new Exception("SKU must be unique.");
            }


            // Map to entity
            var entity = _mapper.Map<tProduct>(product);
            _context.tProducts.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kProductId > 0 ? entity.kProductId :  null;
        }


        public async Task<int> InsertVariantAsync(tProductVariant variant, IDictionary<string, string>? attributes = null)
        {
            // 1) add the variant
            _context.tProductVariants.Add(variant);
            await _context.SaveChangesAsync();     // generates variant.Id

            // 2) attributes (if any)
            //if (attributes is not null)
            //{
            //    foreach (var kv in attributes)
            //    {
            //        _context.Add(new tVariant_Attribute
            //        {
            //            variant_id = variant.Id,
            //            s = kv.Key,
            //            value = kv.Value
            //        });
            //    }
            //    await _context.SaveChangesAsync();
            //}

            return variant.Id;
        }

        public async Task UpdateVariants(ProductDTO product)
        {
            foreach (var variant in product.Variants)
            {
                // -------------------------------------------------------
                // 1️⃣  Find existing variant by SKU (unique)
                // -------------------------------------------------------
                var varRow = await _context.tProductVariants
                                      .Include(v => v.tVariant_Attributes)       // VariantAttributes
                                      .FirstOrDefaultAsync(v => v.SKU == variant.Sku);

                bool isNew = varRow == null;
                if (isNew)
                {
                    varRow = new tProductVariant { SKU = variant.Sku, Product_Id = product.Id };
                    _context.tProductVariants.Add(varRow);
                }

                // -------------------------------------------------------
                // 2️⃣  Update core fields
                // -------------------------------------------------------
                string displayName = $"{product.Name} " +
                                     string.Join(" ", variant.Attributes.Values);

                varRow.Barcode = variant.Barcode;
                varRow.Price = variant.NetPrice;
                varRow.Quantity = variant.Quantity;
                varRow.Name = displayName.TrimEnd();

                // -------------------------------------------------------
                // 3️⃣  Sync stock (warehouse 1)
                // -------------------------------------------------------
                var stock = await _context.tProductStocks
                                     .FirstOrDefaultAsync(s => s.kProductVariantId == varRow.Id);

                if (stock == null)
                {
                    stock = new tProductStock
                    {
                        kProductVariantId = varRow.Id,
                    };
                    _context.tProductStocks.Add(stock);
                }

                stock.iStockAvailable = variant.Quantity;
                stock.iStockInDelivery = 0;
                stock.iStockInOrders = 0;

                // -------------------------------------------------------
                // 4️⃣  Sync attributes (add missing, drop removed)
                // -------------------------------------------------------
                var currentLinks = varRow.tVariant_Attributes.ToDictionary(l => l.AttributeValueId);

                foreach (var (attrName, attrValue) in variant.Attributes)
                {
                    int attrId = await _attributeRepository.GetOrCreateAttributeAsync(attrName);
                    int valueId = await _attributeRepository.GetOrCreateValueAsync(attrId, attrValue);

                    // link missing?
                    if (!currentLinks.ContainsKey(valueId))
                    {
                        _context.tVariant_Attributes.Add(new tVariant_Attribute
                        {
                            variant_id = varRow.Id,
                            AttributeValueId = valueId
                        });
                    }

                    // mark as still valid
                    currentLinks.Remove(valueId);
                }

                // links left in currentLinks are obsolete → remove
                if (currentLinks.Count > 0)
                    _context.tVariant_Attributes.RemoveRange(currentLinks.Values);
            }

            // -------------------------------------------------------
            // save all changes once
            // -------------------------------------------------------
            await _context.SaveChangesAsync();

        }

        public async Task<int> UpdateProductAsync(ProductDTO updatedProduct)
        {
            var existingProduct = await _context.tProducts.AsNoTracking()
                .FirstOrDefaultAsync(p => p.kProductId == updatedProduct.Id);
            if (existingProduct == null) return 0;
            else if (updatedProduct.ConditionId <= 0)
                updatedProduct.ConditionId = 1;
            else
                if (updatedProduct.ManufacturerId <= 0)
                updatedProduct.ManufacturerId = 1;
            else if (updatedProduct.SupplierId <= 0)
                updatedProduct.SupplierId = 1;
            else if (updatedProduct.ResponsiblePersonGPSRId <= 0)
                updatedProduct.ResponsiblePersonGPSRId = 1;
            else if (updatedProduct.ProductStockId <= 0)
                updatedProduct.ProductStockId = 1;
            else if (updatedProduct.AttributeId <= 0)
                updatedProduct.AttributeId = 1;
            else if (updatedProduct.CategoryId <= 0)
                updatedProduct.CategoryId = 1;
            else
                if (updatedProduct.SalesChannelProductMappingId <= 0)
                updatedProduct.SalesChannelProductMappingId = 1;
            else
                if (updatedProduct.VatTypeId <= 0)
                updatedProduct.VatTypeId = 1;
            else
                if (updatedProduct.Id <= 0)
                updatedProduct.Id = existingProduct.kProductId;
            else
                if (updatedProduct.NetPrice <= 0)
                updatedProduct.NetPrice = existingProduct.dNetprice ?? 0.00;

            else
                if (string.IsNullOrEmpty(updatedProduct.Sku))
                updatedProduct.Sku = existingProduct.sSku ?? string.Empty;

            else
                if (string.IsNullOrEmpty(updatedProduct.Name))
                updatedProduct.Name = existingProduct.sName ?? string.Empty;


            var updatedEntity = _mapper.Map(updatedProduct, existingProduct);

            // Preserve navigation properties (optional but safe)
            updatedEntity.Category = existingProduct.Category;
            updatedEntity.kVatTypeNavigation = existingProduct.kVatTypeNavigation;
            updatedEntity.kResponsiblePersonGPSR = existingProduct.kResponsiblePersonGPSR;
            //updatedEntity.kProductStock = existingProduct.kProductStock;
            updatedEntity.kManufacturer = existingProduct.kManufacturer;
            updatedEntity.kSalesChannelProductMapping = existingProduct.kSalesChannelProductMapping;
            updatedEntity.kCondition = existingProduct.kCondition;
            updatedEntity.kSupplier = existingProduct.kSupplier;
            _context.tProducts.Update(updatedEntity);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? affectedRows : 0;
        }
        public async Task UpdateProductOdooIdAsync(string sku, int odooId)
        {
            var product = await _context.tProducts
                .FirstOrDefaultAsync(p => p.sSku == sku);

            if (product != null)
            {
                product.kOdooReference = odooId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.tProducts.FindAsync(productId);
            if (product == null) return false;

            _context.tProducts.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProductExistsBySKUAsync(string sku)
        {
            return await _context.tProducts.AnyAsync(p => p.sSku == sku);
        }

        public async Task<List<string>> GetAllSKUsAsync()
        {
            return await _context.tProducts
                .Where(p => !string.IsNullOrEmpty(p.sSku))
                .Select(p => p.sSku!)
                .ToListAsync();
        }

        public async Task<int?> GetProductIdByOdooReferenceAsync(int kOdooReference)
        {
            return await _context.tProducts
                .Where(p => p.kOdooReference == kOdooReference)
                .Select(p => (int?)p.kProductId)
                .FirstOrDefaultAsync();
        }


        public async Task<int?> GetVariantByOdooReferenceAsync(int kOdooReference)
        {
            return await _context.tProductVariants
                .Where(p => p.OdooId == kOdooReference)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ProductDTO>> GetByCategoryAsync(int categoryId)
        {
            var data =  await _context.tProducts
                                 .Where(p => p.CategoryId == categoryId)
                                 //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
                                 .ToListAsync();
            return _mapper.Map<List<ProductDTO>>(data);
        }

        // Get products by condition
        public async Task<List<ProductDTO>> GetByConditionAsync(int conditionId)
        {
            var data =  await _context.tProducts
                                 .Where(p => p.kConditionId == conditionId)
                                 //.ProjectTo<ProductDTO>(_mapper.ConfigurationProvider)
                                 .ToListAsync();
            return _mapper.Map<List<ProductDTO>>(data);
        }

        public async Task<int?> GetOdooProductIdByLocalProductIdAsync(int productId)
        {
            var odooProductId = await _context.tProducts
                .Where(p => p.kProductId == productId)
                .Select(p => p.kOdooReference)
                .FirstOrDefaultAsync();

            return odooProductId;
        }
        public async Task<List<ProductDTO>> GetProductsNotInOdooAsync()
        {
            var products = await _context.tProducts
                .AsNoTracking()
                .Where(p => p.kOdooReference == null)
                .Include(p => p.kManufacturer)
                .Include(p => p.kCondition)
                .Include(p => p.kResponsiblePersonGPSR)
                .Include(p => p.kSalesChannelProductMapping)
                .Include(p => p.Category)
                .Include(p => p.tProductVariants)
                    .ThenInclude(v => v.tVariant_Attributes)
                        .ThenInclude(va => va.AttributeValue)
                            .ThenInclude(av => av.kAttribue)
                .ToListAsync();

            var result = products.Select(p =>
            {
                var dto = _mapper.Map<ProductDTO>(p);

                dto.Variants = p.tProductVariants?.Select(v => new VariantDto
                {
                    Sku = v.SKU,
                    Barcode = v.Barcode,
                    NetPrice = v.Price,
                    Quantity = v.Quantity,
                    Name = v.Name,
                    Attributes = v.tVariant_Attributes?
                        .Where(a => a.AttributeValue != null && a.AttributeValue.kAttribue != null)
                        .ToDictionary(
                            a => a.AttributeValue.kAttribue.sName,
                            a => a.AttributeValue.sValue)
                }).ToList();

                return dto;
            }).ToList();

            return result;
        }


        public async Task UpdateOdooProductVariantIdAsync(string sku, int odooVariantId)
        {
            // Fetch the product variant by SKU from your local database
            var productVariant = await _context.tProductVariants
                                               .Where(p => p.SKU == sku)
                                               .FirstOrDefaultAsync();

            // Check if the product variant exists in the database
            if (productVariant == null)
            {
                return; // Exit if the product variant doesn't exist
            }

            // Update the OdooId field with the Odoo variant ID
            productVariant.OdooId = odooVariantId;

            // Save the changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating Odoo variant ID for SKU {sku}: {ex.Message}");
            }
        }


    }
}
