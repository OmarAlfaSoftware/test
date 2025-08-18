using AutoMapper;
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
    public class ShippingPackageRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ShippingPackageRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<ShippingPackageDTO> GetAllAsync()
        {
            return _context.tShippingPackages.AsNoTracking().Select(entity => _mapper.Map<ShippingPackageDTO>(entity));
        }

        public async Task<tShippingPackage?> GetByIdAsync(int id)
        {
            return await _context.tShippingPackages
                .FirstOrDefaultAsync(p => p.kShippingPackageId == id);
        }

        public async Task<int> CreateAsync(tShippingPackage package)
        {
            _context.tShippingPackages.Add(package);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var package = await _context.tShippingPackages.FindAsync(id);
            if (package == null) return 0;

            _context.tShippingPackages.Remove(package);
            return await _context.SaveChangesAsync();
        }
    }
}