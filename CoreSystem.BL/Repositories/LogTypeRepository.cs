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
    public class LogTypeRepository
    {
        private readonly AppDbContext _context;

        public LogTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<LogTypeDto> GetAllAsync()
        {
            return _context.tLogTypes
                .AsNoTracking()
                .Select(x => new LogTypeDto
                {
                    LogTypeId = x.kLogTypeId,
                    Name = x.sName
                })
                .AsSplitQuery();
        }

        public async Task<int> AddAsync(LogTypeDto dto)
        {
            var entity = new tLogType
            {
                sName = dto.Name
            };

            _context.tLogTypes.Add(entity);
            await _context.SaveChangesAsync();

            dto.LogTypeId = entity.kLogTypeId;
            return entity.kLogTypeId;
        }

        public async Task<int> UpdateAsync(LogTypeDto dto)
        {
            var entity = await _context.tLogTypes.FindAsync(dto.LogTypeId);
            if (entity == null) return 0;

            entity.sName = dto.Name;
            _context.tLogTypes.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kLogTypeId : 0;
        }

        public async Task<LogTypeDto?> GetByIdAsync(int id)
        {
            return await _context.tLogTypes
                .AsNoTracking()
                .Where(x => x.kLogTypeId == id)
                .Select(x => new LogTypeDto
                {
                    LogTypeId = x.kLogTypeId,
                    Name = x.sName
                })
                .FirstOrDefaultAsync();
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tLogTypes.FindAsync(id);
            if (entity != null)
            {
                _context.tLogTypes.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
