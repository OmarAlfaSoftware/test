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
    public class AttributeGroupRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public AttributeGroupRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<AttributeGroupDto> GetAllAsync()
        {
            return _context.tAttributeGroups
                .AsNoTracking()
                .ProjectTo<AttributeGroupDto>(_mapper.ConfigurationProvider);
        }

        public async Task<AttributeGroupDto?> GetByIdAsync(int id)
        {
            return await _context.tAttributeGroups
                .Where(g => g.kAttributeGroupId == id)
                .ProjectTo<AttributeGroupDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(AttributeGroupDto dto)
        {
            var entity = _mapper.Map<tAttributeGroup>(dto);
            _context.tAttributeGroups.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kAttributeGroupId;
        }

        public async Task<int> UpdateAsync(AttributeGroupDto dto)
        {
            var entity = await _context.tAttributeGroups.FindAsync(dto.AttributeGroupId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity); // Map the changes
            _context.tAttributeGroups.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kAttributeGroupId : 0;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tAttributeGroups.FindAsync(id);
            if (entity != null)
            {
                _context.tAttributeGroups.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
