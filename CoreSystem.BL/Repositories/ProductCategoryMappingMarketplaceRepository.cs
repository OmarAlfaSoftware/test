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
    public class ProductCategoryMappingMarketplaceRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductCategoryMappingMarketplaceRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductCategoryMappingMarketplaceDto> GetAllAsync()
        {
            return _context.tProductCategoryMappingMarketplaces
                .AsNoTracking()
                .ProjectTo<ProductCategoryMappingMarketplaceDto>(_mapper.ConfigurationProvider);
        }

        public async Task<tProductCategoryMappingMarketplace?> GetByIdAsync(int id)
        {
            return await _context.tProductCategoryMappingMarketplaces.FindAsync(id);
        }

        public async Task<int> CreateAsync(ProductCategoryMappingMarketplaceDto dto)
        {
            var entity = _mapper.Map<tProductCategoryMappingMarketplace>(dto);
            _context.tProductCategoryMappingMarketplaces.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kProductCategoryMappingMarketplacesId;
        }

        public async Task<bool> UpdateAsync(ProductCategoryMappingMarketplaceDto dto)
        {
            var entity = await _context.tProductCategoryMappingMarketplaces.FindAsync(dto.ProductCategoryMappingMarketplacesId);
            if (entity == null) return false;

            _mapper.Map(dto, entity);
            _context.tProductCategoryMappingMarketplaces.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tProductCategoryMappingMarketplaces.FindAsync(id);
            if (entity == null) return false;
            _context.tProductCategoryMappingMarketplaces.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}