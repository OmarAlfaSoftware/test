using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class ProductImageMappingRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductImageMappingRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductImageMappingDto> GetAllAsync()
        {
            return _context.tProductImageMappings
                .AsNoTracking()
                .ProjectTo<ProductImageMappingDto>(_mapper.ConfigurationProvider);
        }

        public async Task<tProductImageMapping?> GetByIdAsync(int id)
        {
            return await _context.tProductImageMappings.FindAsync(id);
        }

        public async Task<int> CreateAsync(tProductImageMapping entity)
        {
            _context.tProductImageMappings.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kProductImageMappingId;
        }

        public async Task<bool> ExistsAsync(int productId, string imageUrl)
        {
            return await _context.tProductImageMappings
                .AnyAsync(pim => pim.kProductId == productId &&
                    _context.tProductImages.Any(pi => pi.kProductImageId == pim.kProductImageId && pi.sImage == imageUrl));
        }

        public async Task<bool> UpdateAsync(tProductImageMapping entity)
        {
            _context.tProductImageMappings.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<ProductImageDto?> GetByImageUrlAsync(string imageUrl)
        {
            var entity = await _context.tProductImages
                .AsNoTracking()
                .FirstOrDefaultAsync(img => img.sImage == imageUrl);

            return entity == null ? null : _mapper.Map<ProductImageDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tProductImageMappings.FindAsync(id);
            if (entity == null) return false;
            _context.tProductImageMappings.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }

}