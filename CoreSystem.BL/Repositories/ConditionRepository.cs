using AutoMapper;
using AutoMapper.QueryableExtensions;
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
    public class ConditionRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ConditionRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ConditionDto> GetAllAsync()
        {
            return _context.tConditions
                .AsNoTracking()
                .ProjectTo<ConditionDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<ConditionDto?> GetByIdAsync(int id)
        {
            return await _context.tConditions
                .Where(c => c.kConditionId == id)
                .ProjectTo<ConditionDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(ConditionDto dto)
        {
            var entity = _mapper.Map<tCondition>(dto);
            _context.tConditions.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kConditionId;
        }

        public async Task<int> UpdateAsync(ConditionDto dto)
        {
            var entity = await _context.tConditions.FindAsync(dto.ConditionId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);
            _context.tConditions.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kConditionId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tConditions.FindAsync(id);
            if (entity != null)
            {
                _context.tConditions.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
