using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class MarketplaceCategoryService
    {
        private readonly MarketplaceCategoryRepository _repository;

        public MarketplaceCategoryService(MarketplaceCategoryRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<MarketplaceCategoryDto> GetAll()
        {
            return  _repository.GetAllAsync();
        }

        public async Task AddCategoryAsync(MarketplaceCategoryDto dto)
        {
            await _repository.AddAsync(dto);
        }

        public async Task UpdateCategoryAsync(MarketplaceCategoryDto dto)
        {
            await _repository.UpdateAsync(dto);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // Optional: you can add a wrapper for GetById later if implemented in the repo
        public async Task<MarketplaceCategoryDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
