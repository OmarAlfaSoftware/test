using AutoMapper;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class ProductStockRepository 
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly OdooMiddlewareService _odooService;

        public ProductStockRepository(AppDbContext context, IMapper mapper, OdooMiddlewareService odooService)
        {
            _context = context;
            _mapper = mapper;
            _odooService = odooService;
        }

        // Update the product stock asynchronously
        public async Task<bool> UpdateProductStockAsync(ProductStockDTO productStock)
        {
            var stock = await _context.tProductStocks
                                      .FirstOrDefaultAsync(s => s.kProductStockId == productStock.ProductStockId);
            if (stock == null) return false;

            _mapper.Map(productStock, stock);

            _context.tProductStocks.Update(stock);
            return await _context.SaveChangesAsync() > 0;
        }

        // Find the product stock by ID
        public async Task<ProductStockDTO?> FindProductStockAsync(int id)
        {
            var stock = await _context.tProductStocks
                                      .Include(p => p.kProductVariant)
                                      .FirstOrDefaultAsync(s => s.kProductStockId == id);

            if (stock == null) return null;

            var dto = _mapper.Map<ProductStockDTO>(stock);
            dto.ProductName = stock.kProductVariant.SKU;

            return dto;
        }

        // Delete product stock by ID
        public async Task<bool> DeleteProductStockAsync(int stockId)
        {
            var stock = await _context.tProductStocks
                                      .FirstOrDefaultAsync(s => s.kProductStockId == stockId);
            if (stock == null) return false;

            _context.tProductStocks.Remove(stock);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<int> CreateProductStockAsync(ProductStockDTO productStock)
        {
            var entity = _mapper.Map<tProductStock>(productStock);
            entity.kWarehouseId = null;
            entity.kProductVariantId = productStock.ProductVariantId;
            _context.tProductStocks.Add(entity);
            await _context.SaveChangesAsync();

            return entity.kProductStockId; 
        }

        public async Task SyncStockFromOdooAsync()
        {
            var stockList = await GetOdooStockBySkuAsync();

            foreach (var (sku, quantity) in stockList)
            {

                // Find your variant by SKU
                var stockItem = await _context.tProductStocks
                    .FirstOrDefaultAsync(x => x.kProductVariant.SKU == sku);

                if (stockItem != null)
                {
                    stockItem.iStockAvailable = (int)quantity; // cast to int or keep as decimal if needed
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<(string Sku, double Quantity)>> GetOdooStockBySkuAsync()
        {
            var result = new List<(string Sku, double Quantity)>();

            var variantResult = await _odooService.CallMethodAsync("product.product", "search_read", new object[]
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



    }

}
