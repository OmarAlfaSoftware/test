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
    public class SalesChannelProductMappingRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SalesChannelProductMappingRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<SalesChannelProductMappingDto> GetAllAsync()
        {
            return _context.tSalesChannelProductMappings.AsNoTracking()
                .OrderBy(m => m.kSalesChannelProductMappingId)
                .ProjectTo<SalesChannelProductMappingDto>(_mapper.ConfigurationProvider);
        }

        public async Task<SalesChannelProductMappingDto?> GetByIdAsync(int id)
        {
            var entity = await _context.tSalesChannelProductMappings.FindAsync(id);
            return entity == null ? null : _mapper.Map<SalesChannelProductMappingDto>(entity);
        }

        public async Task<int> CreateAsync(SalesChannelProductMappingDto mapping)
        {
            //var existingMapping = await _context.tSalesChannelProductMappings
            //    .FirstOrDefaultAsync(m => m.iSurchargeType == mapping.SurchargeType);
            //if (existingMapping != null)
            //    {
            //    // If a mapping already exists for this marketplace, return 0 or handle as needed
            //    return 0;
            //}
            var newMapping = _mapper.Map<tSalesChannelProductMapping>(mapping);
            _context.tSalesChannelProductMappings.Add(newMapping);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? newMapping.kSalesChannelProductMappingId : 0;
        }

        public async Task<int> UpdateAsync(SalesChannelProductMappingDto mapping)
        {
            var existing = await _context.tSalesChannelProductMappings.FindAsync(mapping.SalesChannelProductMappingId);
            if (existing == null) return 0;

            _mapper.Map(mapping, existing);

            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? existing.kSalesChannelProductMappingId : 0;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var mapping = await _context.tSalesChannelProductMappings.FindAsync(id);
            if (mapping == null) return 0;

            _context.tSalesChannelProductMappings.Remove(mapping);
            return await _context.SaveChangesAsync();
        }
    }
}