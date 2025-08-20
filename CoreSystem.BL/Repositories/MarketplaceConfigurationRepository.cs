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
    public class MarketplaceConfigurationRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public MarketplaceConfigurationRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<MarketplaceConfigurationDto> GetAllAsync()
        {
            return _context.tMarketplaceConfigurations
                .OrderBy(c => c.CreatedAt)
                .ProjectTo<MarketplaceConfigurationDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task AddAsync(MarketplaceConfigurationDto dto)
        {
            var entity = _mapper.Map<tMarketplaceConfiguration>(dto);
            _context.tMarketplaceConfigurations.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MarketplaceConfigurationDto dto)
        {
            var entity = await _context.tMarketplaceConfigurations.FindAsync(dto.Id);
            if (entity == null) return;

            _mapper.Map(dto, entity); // updates values
            _context.tMarketplaceConfigurations.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tMarketplaceConfigurations.FindAsync(id);
            if (entity != null)
            {
                _context.tMarketplaceConfigurations.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
