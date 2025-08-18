using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ProductImageMappingService
    {
        private readonly ProductImageMappingRepository _repository;
        private readonly IMapper _mapper;
        public ProductImageMappingService(ProductImageMappingRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductImageMappingDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync().ToListAsync();
            return entities;
        }

        public async Task<ProductImageMappingDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductImageMappingDto>(entity);
        }

        public async Task<int> CreateAsync(ProductImageMappingDto dto)
        {
            var entity = _mapper.Map<tProductImageMapping>(dto);
            return await _repository.CreateAsync(entity);
        }

        public async Task<bool> ExistsAsync(int productId, string imageUrl)
        {
            return await _repository.ExistsAsync(productId, imageUrl);
        }

        public async Task<bool> UpdateAsync(ProductImageMappingDto dto)
        {
            var entity = _mapper.Map<tProductImageMapping>(dto);
            return await _repository.UpdateAsync(entity);
        }
        public async Task<ProductImageDto?> GetByImageUrlAsync(string imageUrl)
        {
            return await _repository.GetByImageUrlAsync(imageUrl);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }
    }

}
