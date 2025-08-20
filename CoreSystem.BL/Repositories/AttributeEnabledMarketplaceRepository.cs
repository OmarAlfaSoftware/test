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
    public class AttributeEnabledMarketplaceRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public AttributeEnabledMarketplaceRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<AttributeEnabledMarketplaceDto> GetAllAsync()
        {
            return _context.tAttributeEnabledMarketplaces
                .AsNoTracking()
                .ProjectTo<AttributeEnabledMarketplaceDto>(_mapper.ConfigurationProvider);
        }

        public async Task AddAsync(AttributeEnabledMarketplaceDto dto)
        {
            var entity = _mapper.Map<tAttributeEnabledMarketplace>(dto);
            _context.tAttributeEnabledMarketplaces.Add(entity);
            await _context.SaveChangesAsync();

            // Update the DTO with the generated ID
            dto.AttributeEnabledMarketplacesId = entity.kAttributeEnabledMarketplacesId;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tAttributeEnabledMarketplaces.FindAsync(id);
            if (entity != null)
            {
                _context.tAttributeEnabledMarketplaces.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
