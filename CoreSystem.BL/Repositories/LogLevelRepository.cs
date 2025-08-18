using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class LogLevelRepository
    {
        private readonly AppDbContext _context;

        public LogLevelRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<LogLevelDto> GetAllAsync()
        {
            return _context.tLogLevels.AsNoTracking().Select(l => new LogLevelDto
            {
                LogLevelId = l.kLogLevelId,
                Name = l.sName
            }).AsSplitQuery();
        }

        public IQueryable<LogLevelDto?> GetByIdAsync(int Id)
        {
            return _context.tLogLevels.AsNoTracking().Where(p => p.kLogLevelId == Id).Select(l => new LogLevelDto
            {
                LogLevelId = l.kLogLevelId,
                Name = l.sName
            }).AsSplitQuery();
        }

        public async Task<int> AddAsync(LogLevelDto dto)
        {
            var entity = new tLogLevel
            {
                sName = dto.Name
            };

            _context.tLogLevels.Add(entity);
            var rowAffected = await _context.SaveChangesAsync();
            dto.LogLevelId = entity.kLogLevelId;
            return rowAffected > 0 ? entity.kLogLevelId : 0;
        }

        public async Task<int> UpdateAsync(LogLevelDto dto)
        {
            var entity = await _context.tLogLevels.FindAsync(dto.LogLevelId);
            if (entity == null) return 0;

            entity.sName = dto.Name;
            _context.tLogLevels.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kLogLevelId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tLogLevels.FindAsync(id);
            if (entity != null)
            {
                _context.tLogLevels.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
