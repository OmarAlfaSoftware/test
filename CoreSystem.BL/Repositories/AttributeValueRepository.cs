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
    public class AttributeValueRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public AttributeValueRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<AttributeValueDto> GetAll()
        {
            return _context.tAttributeValues
                .AsNoTracking()
                .ProjectTo<AttributeValueDto>(_mapper.ConfigurationProvider);
        }

        public async Task<AttributeValueDto?> GetByIdAsync(int id)
        {
            return await _context.tAttributeValues
                .Where(a => a.kAttributeValueId == id)  // Use Where to filter by ID
                .ProjectTo<AttributeValueDto>(_mapper.ConfigurationProvider)  // Map the result to DTO
                .FirstOrDefaultAsync();
        }


        public async Task AddAsync(AttributeValueDto dto)
        {
            var entity = _mapper.Map<tAttributeValue>(dto);
            _context.tAttributeValues.Add(entity);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(AttributeValueDto dto)
        {
            var entity = await _context.tAttributeValues.FindAsync(dto.AttributeValueId);
            if (entity == null) return;

            _mapper.Map(dto, entity); // Maps only changed fields
            _context.tAttributeValues.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tAttributeValues.FindAsync(id);
            if (entity != null)
            {
                _context.tAttributeValues.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
