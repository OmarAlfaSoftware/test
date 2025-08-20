using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class SupplierRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SupplierRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<SupplierDTO> GetAllAsync()
        {
            return _context.tSuppliers.AsNoTracking()
                .ProjectTo<SupplierDTO>(_mapper.ConfigurationProvider);
        }

        public async Task<tSupplier?> FindByIdAsync(int id)
        {
            return await _context.tSuppliers.FirstOrDefaultAsync(s => s.kSupplierId == id);
        }

        public async Task<tSupplier?> FindByNameAsync(string name)
        {
            return await _context.tSuppliers
                .FirstOrDefaultAsync(s => s.sName.ToLower() == name.ToLower());
        }

        public async Task<List<int?>> GetAllOdooIdsAsync()
        {
            return await _context.tSuppliers
                .Where(s => s.kOdooReference > 0)
                .Select(s => s.kOdooReference)
                .ToListAsync();
        }

        public async Task UpdateOdooPartnerIdAsync(int supplierId, int odooPartnerId)
        {
            var supplier = await _context.tSuppliers.FirstOrDefaultAsync(s => s.kSupplierId == supplierId);
            if (supplier == null)
                throw new InvalidOperationException($"Supplier with ID {supplierId} not found");

            supplier.kOdooReference = odooPartnerId;

            _context.tSuppliers.Update(supplier);
            await _context.SaveChangesAsync();
        }


        public async Task<int> CreateAsync(tSupplier supplier)
        {
            _context.tSuppliers.Add(supplier);
            return await _context.SaveChangesAsync();
        }
        public async Task<PaginatedDtoResult<SupplierDTO>> Search(int page, int pageSize, string? searchterm, string? orderBy)
        {
            // ✅ Step 1: Build the filter expression (only if searchTerm is provided)
            Expression<Func<tSupplier, bool>> filter =
                string.IsNullOrWhiteSpace(searchterm)
                    ? null
                    : p => p.sName.ToLower().Contains(searchterm.ToLower());

            // ✅ Step 2: Map orderBy string to expression (manual mapping)
            Expression<Func<tSupplier, object>> orderByExpression = orderBy?.ToLower() switch
            {
                "name" => p => p.sName,
                "id" => p => p.kSupplierId,
                _ => null
            };

            // ✅ Step 3: Call pagination helper
            var result = await new PaginationHelper(_mapper).GetPaginatedDtoAsync<tSupplier, SupplierDTO>(
                _context.tSuppliers.AsQueryable(),
                _mapper,
                page: page,
                pageSize: pageSize,
                filter: filter,
                orderBy: orderByExpression,
                descending: true
            );

            return result;
        }
        public async Task<int> UpdateAsync(tSupplier supplier)
        {
            var existing = await _context.tSuppliers.FindAsync(supplier.kSupplierId);
            if (existing == null) return 0;

            _mapper.Map(supplier, existing);

            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var supplier = await _context.tSuppliers.FindAsync(id);
            if (supplier == null) return 0;

            _context.tSuppliers.Remove(supplier);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<SupplierDTO>> GetSuppliersBatchAsync(int skip, int take)
        {
            return await _context.tSuppliers
                .Where(s => s.kOdooReference == null)
                .Skip(skip)
                .Take(take)
                .ProjectTo<SupplierDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

    }
}