using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class LogTypeService
    {
        private readonly LogTypeRepository _repository;

        public LogTypeService(LogTypeRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<LogTypeDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<int> AddLogTypeAsync(LogTypeDto dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateLogTypeAsync(LogTypeDto dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteLogTypeAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<LogTypeDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
