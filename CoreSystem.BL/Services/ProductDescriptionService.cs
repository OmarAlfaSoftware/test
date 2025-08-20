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
    public class ProductDescriptionService
    {
        private readonly ProductDescriptionRepository _repository;
        private readonly IMapper _mapper;
        public ProductDescriptionService(ProductDescriptionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductDescriptionDto>> GetAllAsync()
        {
            return await _repository.GetAll().ToListAsync();
        }

        public async Task<ProductDescriptionDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductDescriptionDto>(entity);
        }

        public async Task<ProductDescriptionDto?> FindByProductIdAsync(int productId)
        {
            var entity = await _repository.FindByProductIdAsync(productId);
            return entity == null ? null : _mapper.Map<ProductDescriptionDto>(entity);
        }

        public Task<int> CreateAsync(ProductDescriptionDto dto)
        {
            return _repository.CreateAsync(dto);
        }

        public Task<int> UpdateAsync(ProductDescriptionDto dto)
        {
            return _repository.UpdateAsync(dto);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

    }

}
