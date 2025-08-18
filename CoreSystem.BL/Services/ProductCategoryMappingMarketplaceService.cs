using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ProductCategoryMappingMarketplaceService
    {
        private readonly ProductCategoryMappingMarketplaceRepository _repository;
        private readonly IMapper _mapper;
        public ProductCategoryMappingMarketplaceService(ProductCategoryMappingMarketplaceRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductCategoryMappingMarketplaceDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync().ToListAsync();
            return entities;
        }

        public async Task<ProductCategoryMappingMarketplaceDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductCategoryMappingMarketplaceDto>(entity);
        }

        public Task<int> CreateAsync(ProductCategoryMappingMarketplaceDto dto)
        {
            return _repository.CreateAsync(dto);
        }

        public Task<bool> UpdateAsync(ProductCategoryMappingMarketplaceDto dto)
        {
            return _repository.UpdateAsync(dto);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

    }
}
