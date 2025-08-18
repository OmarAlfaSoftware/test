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
    public class CustomerGroupRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CustomerGroupRepository(AppDbContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<CustomerGroupDto> GetAllAsync()
        {
            return _context.tCustomerGroups
                .AsNoTracking()
                .ProjectTo<CustomerGroupDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<CustomerGroupDto?> GetByIdAsync(int id)
        {
            return await _context.tCustomerGroups
                .AsNoTracking()
                .Where(g => g.kCustomerGroupId == id)
                .ProjectTo<CustomerGroupDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(CustomerGroupDto dto)
        {
            var entity = _mapper.Map<tCustomerGroup>(dto);
            _context.tCustomerGroups.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kCustomerGroupId;
        }

        public async Task<int> UpdateAsync(CustomerGroupDto dto)
        {
            var entity = await _context.tCustomerGroups.FindAsync(dto.CustomerGroupId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);
            _context.tCustomerGroups.Update(entity);
            var rows = await _context.SaveChangesAsync();
            return rows > 0 ? entity.kCustomerGroupId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tCustomerGroups.FindAsync(id);
            if (entity != null)
            {
                _context.tCustomerGroups.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }
    }
}
