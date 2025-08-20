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
    public class ProductDescriptionRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductDescriptionRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ProductDescriptionDto> GetAll()
        {
            return _context.tProductDescriptions
                .AsNoTracking()
                .Include(d => d.kLanguage)
                .ProjectTo<ProductDescriptionDto>(_mapper.ConfigurationProvider);
        }


        public async Task<tProductDescription?> GetByIdAsync(int id)
        {
            return await _context.tProductDescriptions.FindAsync(id);
        }

        public async Task<tProductDescription?> FindByProductIdAsync(int productId)
        {
            return await _context.tProductDescriptions.FirstOrDefaultAsync(d => d.kProductId == productId);
        }

        public async Task<int> CreateAsync(ProductDescriptionDto entity)
        {
            
            var NewEntity = _mapper.Map<tProductDescription>(entity);
            NewEntity.kLanguageId = 1;
            _context.tProductDescriptions.Add(NewEntity);
            await _context.SaveChangesAsync();
            return entity.ProductDescriptionId;
        }

        public async Task<int> UpdateAsync(ProductDescriptionDto entity)
        {
            var existingEntity = await _context.tProductDescriptions.FindAsync(entity.ProductDescriptionId);
            if (existingEntity == null)
            {
                return 0; // or throw an exception if preferred
            }
            _mapper.Map(entity, existingEntity);

            _context.tProductDescriptions.Update(existingEntity);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? existingEntity.kProductDescriptionId : 0; // Return the ID of the updated entity
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.tProductDescriptions.FindAsync(id);
            if (entity != null)
            {
                _context.tProductDescriptions.Remove(entity);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }
    }

}