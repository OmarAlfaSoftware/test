using AutoMapper;
using CoreSystem.BL.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ProductAttributeMappingService
    {
        private readonly ProductAttributeMappingRepository _repository;
        private readonly IMapper _mapper;
        public ProductAttributeMappingService(ProductAttributeMappingRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductAttributeMappingDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync().ToListAsync();
            return entities;
        }

        public async Task<ProductAttributeMappingDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductAttributeMappingDTO>(entity);
        }

        public Task<int> CreateAsync(ProductAttributeMappingDTO dto)
        {
            return _repository.CreateAsync(dto);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

    }

}
