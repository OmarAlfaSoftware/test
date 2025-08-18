
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class SalesChannelProductMappingService
    {
        private readonly SalesChannelProductMappingRepository _repository;

        public SalesChannelProductMappingService(SalesChannelProductMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<SalesChannelProductMappingDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ToListAsync();
        }

        public async Task<SalesChannelProductMappingDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : entity;
        }

        public Task<int> CreateAsync(SalesChannelProductMappingDto dto)
        {
            return _repository.CreateAsync(dto);
        }

        public Task<int> UpdateAsync(SalesChannelProductMappingDto dto)
        {
            return _repository.UpdateAsync(dto);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

    }

}