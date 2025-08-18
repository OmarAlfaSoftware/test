using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class ProductAttributeMappingRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductAttributeMappingRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductAttributeMappingDTO> GetAllAsync()
        {
            return _context.tProductAttributeMappings
                .AsNoTracking()
                .ProjectTo<ProductAttributeMappingDTO>(_mapper.ConfigurationProvider);
        }

        public async Task<tProductAttributeMapping?> GetByIdAsync(int id)
        {
            return await _context.tProductAttributeMappings.FindAsync(id);
        }

        public async Task<int> CreateAsync(ProductAttributeMappingDTO dto)
        {
            var entity = _mapper.Map<tProductAttributeMapping>(dto);
            _context.tProductAttributeMappings.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kProductAttributeMappingId;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tProductAttributeMappings.FindAsync(id);
            if (entity == null) return false;
            _context.tProductAttributeMappings.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}