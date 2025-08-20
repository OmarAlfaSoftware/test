using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class StockService
    {

        private readonly StockRepository _repository;
        private readonly IMapper _mapper;

        public StockService(StockRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        public async Task<List<ProductStockDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllWithProductAsync().ToListAsync();

            return entities;
        }

        public async Task<ProductStockDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<ProductStockDTO>(entity);
        }

        public async Task<int> CreateAsync(ProductStockDTO dto)
        {
            var entity = _mapper.Map<tProductStock>(dto);
            return await _repository.CreateAsync(entity);
        }

        public async Task<int> UpdateAsync(ProductStockDTO dto)
        {
            var entity = _mapper.Map<tProductStock>(dto);
            return await _repository.UpdateAsync(entity);
        }

        public Task<int> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }
    }
}
