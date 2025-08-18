using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ProductStockService
    {
        private readonly ProductStockRepository _repository;

        public ProductStockService(ProductStockRepository repository)
        {
            _repository = repository;
        }

        // Update product stock
        public async Task<bool> UpdateProductStockAsync(ProductStockDTO productStock)
        {
            return await _repository.UpdateProductStockAsync(productStock);
        }

        // Find product stock by ID
        public async Task<ProductStockDTO?> FindProductStockAsync(int id)
        {
            return await _repository.FindProductStockAsync(id);
        }

        // Delete product stock by ID
        public async Task<bool> DeleteProductStockAsync(int stockId)
        {
            return await _repository.DeleteProductStockAsync(stockId);
        }

        // Create a new product stock
        public async Task<int> CreateProductStockAsync(ProductStockDTO productStockDTO)
        {
            return await _repository.CreateProductStockAsync(productStockDTO); // Call repository to create in DB
        }
        public async Task SyncStockFromOdooAsync()
        {
           await _repository.SyncStockFromOdooAsync(); // Call repository to create in DB
        }
        



    }
}
