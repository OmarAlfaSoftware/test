using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ConditionService
    {
        private readonly ConditionRepository _repository;

        public ConditionService(ConditionRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<ConditionDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<ConditionDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<int> AddAsync(ConditionDto dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateAsync(ConditionDto dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
