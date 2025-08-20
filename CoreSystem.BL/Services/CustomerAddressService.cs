using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class CustomerAddressService
    {
        private readonly CustomerAddressRepository _repository;

        public CustomerAddressService(CustomerAddressRepository repository)
        {
            _repository = repository;
        }

        public IQueryable<CustomerAddressDto> GetAll()
        {
            return _repository.GetAllAsync();
        }

        public async Task<CustomerAddressDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<CustomerAddressDto?> GetByCustomerIdAsync(int customerId)
        {
            return await _repository.GetByCustomerIdAsync(customerId);
        }

        public async Task<int> AddAddressAsync(CustomerAddressDto dto)
        {
            return await _repository.AddAsync(dto);
        }

        public async Task<int?> UpdateAddressAsync(CustomerAddressDto dto)
        {
           return await _repository.UpdateAsync(dto);
        }
        public async Task<int?> UpdateOdooIdAsync(int AddressId, int OdooId)
        {
            return await _repository.UpdateOdooIdAsync(AddressId , OdooId);
        }

        public async Task<int> DeleteAddressAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
