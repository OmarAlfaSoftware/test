using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class LogEntryRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public LogEntryRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<LogEntryDTO> GetAllAsync()
        {
            return _context.tLogEntries
                .AsNoTracking()
                .ProjectTo<LogEntryDTO>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<int?> AddAsync(LogEntryDTO dto)
        {
            var entity = _mapper.Map<tLogEntry>(dto);
            _context.tLogEntries.Add(entity);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? entity.kLogTypeId : 0;
        }

        public async Task<int> UpdateAsync(LogEntryDTO dto)
        {
            var entity = await _context.tLogEntries.FindAsync(dto.Timestamp);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);
            _context.tLogEntries.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<LogEntryDTO?> GetByTimestampAsync(DateTime timestamp)
        {
            return await _context.tLogEntries
                .AsNoTracking()
                .Where(e => e.dTimestamp == timestamp)
                .ProjectTo<LogEntryDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(DateTime timestamp)
        {
            var entity = await _context.tLogEntries.FindAsync(timestamp);
            if (entity != null)
            {
                _context.tLogEntries.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
