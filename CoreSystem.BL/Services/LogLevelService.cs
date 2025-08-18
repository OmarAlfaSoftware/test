using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class LogLevelService
    {
        private readonly LogLevelRepository _repository;

        public LogLevelService(LogLevelRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<LogLevelDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<int> AddLogLevelAsync(LogLevelDto dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateLogLevelAsync(LogLevelDto dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteLogLevelAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<LogLevelDto?> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id).FirstOrDefault();
        }
    }
}
