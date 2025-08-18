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
    public class ShippingMethodRepository
    {
        private readonly AppDbContext _context;

        public ShippingMethodRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<ShippingMethodDTO> GetAllAsync()
        {
            return _context.tShippingMethods.AsNoTracking()
                .Select(entity => new ShippingMethodDTO
                {
                    Id = entity.kShippingMethodId,
                    Name = entity.sName,
                    Price = entity.dPrice ?? 0.00
                });
        }

        public async Task<tShippingMethod?> GetByIdAsync(int id)
        {
            return await _context.tShippingMethods
                .FirstOrDefaultAsync(m => m.kShippingMethodId == id);
        }

        public async Task<int> CreateAsync(tShippingMethod method)
        {
            _context.tShippingMethods.Add(method);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(tShippingMethod method)
        {
            var existing = await _context.tShippingMethods.FindAsync(method.kShippingMethodId);
            if (existing == null) return 0;

            existing.sName = method.sName;
            existing.dPrice = method.dPrice;

            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var method = await _context.tShippingMethods.FindAsync(id);
            if (method == null) return 0;

            _context.tShippingMethods.Remove(method);
            return await _context.SaveChangesAsync();
        }
    }
}