using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class VatTypeRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VatTypeRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<VatTypeDto> GetAllAsync()
        {
            return _context.tVatTypes.AsNoTracking()
                .OrderBy(v => v.sVatName)
                .ProjectTo<VatTypeDto>(_mapper.ConfigurationProvider);
        }

        public async Task<tVatType?> GetByIdAsync(int id)
        {
            return await _context.tVatTypes
                .FirstOrDefaultAsync(v => v.kVatType == id);
        }

        public async Task<int> CreateAsync(tVatType vat)
        {
            _context.tVatTypes.Add(vat);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(tVatType vat)
        {
            var existing = await _context.tVatTypes.FindAsync(vat.kVatType);
            if (existing == null) return 0;

            _mapper.Map(vat, existing);

            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var vat = await _context.tVatTypes.FindAsync(id);
            if (vat == null) return 0;

            _context.tVatTypes.Remove(vat);
            return await _context.SaveChangesAsync();
        }
    }
}