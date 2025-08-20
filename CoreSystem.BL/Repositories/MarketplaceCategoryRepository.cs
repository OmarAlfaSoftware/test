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
    public class MarketplaceCategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public MarketplaceCategoryRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<MarketplaceCategoryDto> GetAllAsync()
        {
            return _context.tMarketplaceCategories
                .AsNoTracking()
                .ProjectTo<MarketplaceCategoryDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery(); 
        }

        public async Task<MarketplaceCategoryDto?> GetByIdAsync(int id)
        {
            var entity = await _context.tMarketplaceCategories.FindAsync(id);
            return entity != null ? _mapper.Map<MarketplaceCategoryDto>(entity) : null;
        }


        public async Task AddAsync(MarketplaceCategoryDto dto)
        {
            var entity = _mapper.Map<tMarketplaceCategory>(dto);
            _context.tMarketplaceCategories.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MarketplaceCategoryDto dto)
        {
            var entity = await _context.tMarketplaceCategories.FindAsync(dto.MarketplaceCategoryId);
            if (entity == null) return;

            _mapper.Map(dto, entity); // update entity properties
            _context.tMarketplaceCategories.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tMarketplaceCategories.FindAsync(id);
            if (entity != null)
            {
                _context.tMarketplaceCategories.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
