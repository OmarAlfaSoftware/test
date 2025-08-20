using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class OrderPositionService
    {
        private readonly OrderPositionRepository _repository;
        private readonly IMapper _mapper;
        public OrderPositionService(OrderPositionRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Get all order positions
        public async Task<List<OrderPositionDTO>> GetAllAsync()
        {
            var orderPositions = _repository.GetAllAsync();
            return orderPositions.ToList();
        }

        // Get order positions by order ID
        public async Task<List<OrderPositionDTO>> GetByOrderIdAsync(int orderId)
        {
            var orderPositions = await _repository.GetByOrderIdAsync(orderId);
            return orderPositions.ToList();
        }

        // Create a new order position
        public async Task<int> CreateAsync(OrderPositionDTO dto)
        {
            var entity = _mapper.Map<tOrderPosition>(dto);
            return await _repository.InsertAsync(entity);
        }

        public async Task DeleteByOrderId(int OrderId)
        {
            await _repository.DeleteOrderPositionByOrderId(OrderId);
        }

        public async Task<int> CreateManyAsync(List<OrderPositionDTO> dtos)
        {
            int count = 0;
            foreach (var dto in dtos)
            {
                var entity = _mapper.Map<tOrderPosition>(dto);
                count += await _repository.InsertAsync(entity);
            }
            return count;
        }


        // Update an existing order position
        public async Task<bool> UpdateAsync(OrderPositionDTO dto)
        {
            var entity = _mapper.Map<tOrderPosition>(dto);
            return await _repository.UpdateAsync(entity);
        }

        // Delete an order position
        public async Task<bool> DeleteAsync(int orderPositionId)
        {
            return await _repository.DeleteAsync(orderPositionId);
        }

    }
}
