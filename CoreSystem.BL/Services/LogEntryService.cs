using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class LogEntryService
    {
        private readonly LogEntryRepository _repository;

        public LogEntryService(LogEntryRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<LogEntryDTO> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<int?> AddLogEntryAsync(LogEntryDTO dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int> UpdateLogEntryAsync(LogEntryDTO dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteLogEntryAsync(DateTime timestamp)
        {
            return await _repository.DeleteAsync(timestamp);
        }

        public async Task<LogEntryDTO?> GetByTimestamp(DateTime timestamp)
        {
            return await _repository.GetByTimestampAsync(timestamp);
        }
    }
}
