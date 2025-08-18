using AutoMapper;
using AutoMapper.QueryableExtensions;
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
    public class CustomerAddressRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CustomerAddressRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public IQueryable<CustomerAddressDto> GetAllAsync()
        {
            return _context.tCustomerAddresses
                .AsNoTracking()
                .ProjectTo<CustomerAddressDto>(_mapper.ConfigurationProvider)
                .AsSplitQuery();
        }

        public async Task<CustomerAddressDto?> GetByIdAsync(int id)
        {
            return await _context.tCustomerAddresses
                .Where(a => a.kCustomerAddressId == id)
                .ProjectTo<CustomerAddressDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<CustomerAddressDto?> GetByCustomerIdAsync(int customerId)
        {
            return await _context.tCustomerAddresses
                .Where(a => a.kCustomerId == customerId)
                .ProjectTo<CustomerAddressDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(CustomerAddressDto dto)
        {
            var entity = _mapper.Map<tCustomerAddress>(dto);
            _context.tCustomerAddresses.Add(entity);
            await _context.SaveChangesAsync();
            return entity.kCustomerAddressId;
        }

        public async Task<int?> UpdateAsync(CustomerAddressDto dto)
        {
            var entity = await _context.tCustomerAddresses.FindAsync(dto.CustomerAddressId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);
            _context.tCustomerAddresses.Update(entity);
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kCustomerId : 0;
        }

        public async Task<int?> UpdateOdooIdAsync(int AddressId , int OdooId)
        {
            var entity = await _context.tCustomerAddresses.FindAsync(AddressId);
            if (entity == null) return 0;

            entity.OdooId = OdooId;
            var rowAffected = await _context.SaveChangesAsync();
            return rowAffected > 0 ? entity.kCustomerId : 0;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.tCustomerAddresses.FindAsync(id);
            if (entity != null)
            {
                _context.tCustomerAddresses.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0 ? entity.kCustomerAddressId : 0;
            }
            return 0;
        }
    }
}
