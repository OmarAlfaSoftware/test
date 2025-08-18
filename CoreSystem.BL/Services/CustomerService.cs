using AutoMapper;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository;
        private readonly CustomerAddressService _addressService;
        private readonly OdooMiddlewareService _odooService;
        private readonly IMapper _mapper;
        public CustomerService(CustomerRepository repository,
                               CustomerAddressService addressService,
                               OdooMiddlewareService odooService,
                               IMapper mapper)
        {
            _repository = repository;
            _addressService = addressService;
            _odooService = odooService;
            _mapper = mapper;
        }

        public IQueryable<CustomerDTO> GetAllCustomers()
        {
            return _repository.GetAllAsync();
        }

        public IQueryable<CustomerDTO> GetAllMpCustomersNotInOdoo()
        {
            return _repository.GetAllMpCustomer();
        }

        public async Task<CustomerDTO?> GetCustomerById(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<int> CreateCustomerAsync(CustomerDTO customer)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                //var odooAuthenticated = await _odooService.AuthenticateAsync();
                //if (!odooAuthenticated)
                //    throw new Exception("Failed to authenticate with Odoo");

                //var odooFields = new Dictionary<string, object>
                //{
                //    { "name", customer.CompanyName },
                //    { "is_company", true },
                //    { "customer_rank", 1 }
                //};
                //if(customer.OdooId == 0)
                //{
                //    odooId = await _odooService.CreateRecordAsync("res.partner", odooFields);
                //    if (!odooId.HasValue)
                //        throw new Exception("Failed to create customer in Odoo");
                //}


                //customer.OdooId = odooId ?? customer.OdooId;

                var customerNameExist = await _repository.CustomerExistAsync(customer.CustomerName, customer.CustomerNumber);
                if (customerNameExist != null)
                {
                    return customerNameExist.CustomerId;
                }
                localId = await _repository.AddAsync(customer);
                if (localId <= 0)
                    throw new Exception("Failed to create customer in local DB");

                var address = _mapper.Map<CustomerAddressDto>(customer);

                var addressResult = await _addressService.AddAddressAsync(address);
                if (addressResult <= 0)
                    throw new Exception("Failed to create customer address");

                return localId;
            }
            catch (Exception ex)
            {
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("res.partner", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                throw new Exception($"Customer creation failed: {ex.Message}");
            }
        }

        public async Task<int> CreateCustomerInOdooAndDatabaseAsync(CustomerDTO customer)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                var odooAuthenticated = await _odooService.AuthenticateAsync();
                if (!odooAuthenticated)
                    throw new Exception("Failed to authenticate with Odoo");

                var odooFields = new Dictionary<string, object>
                {
                    { "name", customer.CustomerName },
                    { "is_company", true },
                    { "customer_rank", 1 }
                };
                if (customer.OdooId == 0)
                {
                    odooId = await _odooService.CreateRecordAsync("res.partner", odooFields);
                    if (!odooId.HasValue)
                        throw new Exception("Failed to create customer in Odoo");
                }


                customer.OdooId = odooId ?? customer.OdooId;

                localId = await _repository.AddAsync(customer);
                if (localId <= 0)
                    throw new Exception("Failed to create customer in local DB");

                var address = _mapper.Map<CustomerAddressDto>(customer);

                var addressResult = await _addressService.AddAddressAsync(address);
                if (addressResult <= 0)
                    throw new Exception("Failed to create customer address");

                return localId;
            }
            catch (Exception ex)
            {
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("res.partner", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                throw new Exception($"Customer creation failed: {ex.Message}");
            }
        }

        public async Task<int> CreateCustomerWithoutOdooAsync(CustomerDTO customer)
        {
            int localId = 0;
            int? odooId = null;

            try
            {
                var odooAuthenticated = await _odooService.AuthenticateAsync();
                if (!odooAuthenticated)
                    throw new Exception("Failed to authenticate with Odoo");

                //var odooFields = new Dictionary<string, object>
                //{
                //    { "name", customer.CompanyName },
                //    { "is_company", true },
                //    { "customer_rank", 1 }
                //};
                //if (customer.OdooId == 0)
                //{
                //    odooId = await _odooService.CreateRecordAsync("res.partner", odooFields);
                //    if (!odooId.HasValue)
                //        throw new Exception("Failed to create customer in Odoo");
                //}


                //customer.OdooId = odooId ?? customer.OdooId;

                localId = await _repository.AddAsync(customer);
                if (localId <= 0)
                    throw new Exception("Failed to create customer in local DB");

                var address = _mapper.Map<CustomerAddressDto>(customer);

                var addressResult = await _addressService.AddAddressAsync(address);
                if (addressResult <= 0)
                    throw new Exception("Failed to create customer address");

                return localId;
            }
            catch (Exception ex)
            {
                if (odooId.HasValue)
                    await _odooService.DeleteRecordAsync("res.partner", odooId.Value);

                if (localId > 0)
                    await _repository.DeleteAsync(localId);

                throw new Exception($"Customer creation failed: {ex.Message}");
            }
        }

        public async Task<PaginatedDtoResult<CustomerDTO>> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            return await _repository.Search(page, pagesize, searchterm, OrderBy);
        }

        public async Task<bool> UpdateCustomerAsync(CustomerDTO customer)
        {
            try
            {
                var existing = GetCustomerById(customer.CustomerId);
                if (existing == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(customer.CustomerId);
                if (address != null)
                {
                    _mapper.Map(customer, address);

                    var addressUpdated = await _addressService.UpdateAddressAsync(address);
                    if (addressUpdated <= 0)
                        throw new Exception("Failed to update customer address");
                }

                var dbUpdated = await _repository.UpdateAsync(customer);
                if (dbUpdated <= 0)
                    throw new Exception("Failed to update customer locally");

                //if (customer.OdooId > 0)
                //{
                //    var odooAuthenticated = await _odooService.AuthenticateAsync();
                //    if (!odooAuthenticated)
                //        throw new Exception("Failed to authenticate with Odoo");

                //    var fields = new Dictionary<string, object>
                //    {
                //        { "name", customer.CompanyName }
                //    };

                //    var success = await _odooService.UpdateRecordAsync("res.partner", customer.OdooId, fields);
                //    if (!success)
                //        throw new Exception("Failed to update customer in Odoo");
                //}

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer update failed: {ex.Message}");
            }
        }

        public async Task<bool> UpdateCustomerInOdooAndDatabaseAsync(CustomerDTO customer)
        {
            try
            {
                var existing = GetCustomerById(customer.CustomerId);
                if (existing == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(customer.CustomerId);
                if (address != null)
                {
                    _mapper.Map(customer, address);

                    var addressUpdated = await _addressService.UpdateAddressAsync(address);
                    if (addressUpdated <= 0)
                        throw new Exception("Failed to update customer address");
                }

                var dbUpdated = await _repository.UpdateAsync(customer);
                if (dbUpdated <= 0)
                    throw new Exception("Failed to update customer locally");

                if (customer.OdooId > 0)
                {
                    var odooAuthenticated = await _odooService.AuthenticateAsync();
                    if (!odooAuthenticated)
                        throw new Exception("Failed to authenticate with Odoo");

                    var fields = new Dictionary<string, object>
                    {
                        { "name", customer.CustomerName }
                    };

                    var success = await _odooService.UpdateRecordAsync("res.partner", customer.OdooId, fields);
                    if (!success)
                        throw new Exception("Failed to update customer in Odoo");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer update failed: {ex.Message}");
            }
        }


        public async Task<bool> UpdateCustomerWithoutOdooAsync(CustomerDTO customer)
        {
            try
            {
                var existing = GetCustomerById(customer.CustomerId);
                if (existing == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(customer.CustomerId);
                if (address != null)
                {
                    _mapper.Map(customer, address);

                    var addressUpdated = await _addressService.UpdateAddressAsync(address);
                    if (addressUpdated <= 0)
                        throw new Exception("Failed to update customer address");
                }

                var dbUpdated = await _repository.UpdateAsync(customer);
                if (dbUpdated <= 0)
                    throw new Exception("Failed to update customer locally");

                //if (customer.OdooId > 0)
                //{
                //    var odooAuthenticated = await _odooService.AuthenticateAsync();
                //    if (!odooAuthenticated)
                //        throw new Exception("Failed to authenticate with Odoo");

                //    var fields = new Dictionary<string, object>
                //    {
                //        { "name", customer.CompanyName }
                //    };

                //    var success = await _odooService.UpdateRecordAsync("res.partner", customer.OdooId, fields);
                //    if (!success)
                //        throw new Exception("Failed to update customer in Odoo");
                //}

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer update failed: {ex.Message}");
            }
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            try
            {
                var customer = await GetCustomerById(id);
                if (customer == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(id);
                if (address != null)
                    await _addressService.DeleteAddressAsync(address.CustomerAddressId);

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                    throw new Exception("Failed to delete customer from local DB");

                //if (customer.OdooId > 0)
                //{
                //    var odooAuthenticated = await _odooService.AuthenticateAsync();
                //    if (!odooAuthenticated)
                //        throw new Exception("Failed to authenticate with Odoo");

                //    var success = await _odooService.DeleteRecordAsync("res.partner", customer.OdooId);
                //    if (!success)
                //        throw new Exception("Failed to delete customer in Odoo");
                //}

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer deletion failed: {ex.Message}");
            }
        }

        public async Task<bool> DeleteCustomerInOdooAndDBAsync(int id)
        {
            try
            {
                var customer = await GetCustomerById(id);
                if (customer == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(id);
                if (address != null)
                    await _addressService.DeleteAddressAsync(address.CustomerAddressId);

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                    throw new Exception("Failed to delete customer from local DB");

                if (customer.OdooId > 0)
                {
                    var odooAuthenticated = await _odooService.AuthenticateAsync();
                    if (!odooAuthenticated)
                        throw new Exception("Failed to authenticate with Odoo");

                    var success = await _odooService.DeleteRecordAsync("res.partner", customer.OdooId);
                    if (!success)
                        throw new Exception("Failed to delete customer in Odoo");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer deletion failed: {ex.Message}");
            }
        }
        public async Task<bool> DeleteCustomerWithoutOdooAsync(int id)
        {
            try
            {
                var customer = await GetCustomerById(id);
                if (customer == null)
                    return false;

                var address = await _addressService.GetByCustomerIdAsync(id);
                if (address != null)
                    await _addressService.DeleteAddressAsync(address.CustomerAddressId);

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                    throw new Exception("Failed to delete customer from local DB");

                //if (customer.OdooId > 0)
                //{
                //    var odooAuthenticated = await _odooService.AuthenticateAsync();
                //    if (!odooAuthenticated)
                //        throw new Exception("Failed to authenticate with Odoo");

                //    var success = await _odooService.DeleteRecordAsync("res.partner", customer.OdooId);
                //    if (!success)
                //        throw new Exception("Failed to delete customer in Odoo");
                //}

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Customer deletion failed: {ex.Message}");
            }
        }

        public async Task<List<CustomerDTO>> GetCustomersByMarketplaceIdAsync(int marketplaceId)
        {
            return await _repository.GetByMarketplaceIdAsync(marketplaceId);
        }
        public async Task<List<CustomerDTO>> GetCustomersByGroupIdAsync(int groupId)
        {
            return await _repository.GetByCustomerGroupAsync(groupId);
        }

        public async Task<CustomerDTO> GetCustomerByOdooId(int odooId)
        {
            return await _repository.GetCustomerByOdooId(odooId);
        }

        public async Task<List<string?>> GetAllCustomerNumbersAsync()
        {
            return await _repository.GetAllCustomerNumberAsync();
        }
        public async Task<List<CustomerDTO>> SyncCustomersFromOdooAsync()
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                throw new Exception("Authentication to Odoo failed");
            var result = await _odooService.CallMethodAsync("res.partner", "search_read", new object[]
            {
                new object[] {}, // No filter
                new string[] { "id", "name", "customer_rank", "is_company" }
            });
            if (!result.HasValue)
                throw new Exception("Failed to sync customers from Odoo");
            var customers = new List<CustomerDTO>();
            foreach (var item in result.Value.EnumerateArray())
            {
                customers.Add(new CustomerDTO
                {
                    OdooId = item.GetProperty("id").GetInt32(),
                    //CompanyName = item.GetProperty("name").GetString(),
                    CustomerGroupName = item.GetProperty("customer_rank").GetInt32() > 0 ? "Customer" : "Lead",
                    MarketplaceAccountName = item.GetProperty("is_company").GetBoolean() ? "Company" : "Individual"
                });
            }
            return customers;
        }

        public async Task<CustomerDTO?> GetCustomerByNumber(string CustomerNumber)
        {
            return await _repository.GetByCustomerNumber(CustomerNumber);
        }

        public async Task<bool> CustomerExist(string CustomerNumber)
        {
            return await _repository.ExistsAsync(CustomerNumber);
        }
        public List<int> GetAllOdooIds() {
            return _repository.GetAllOdooIds();
        }
        public async Task UpdateOdooPartnerIdAsync(int customerId, int odooPartnerId)
        {
            await _repository.UpdateOdooPartnerIdAsync(customerId, odooPartnerId);
        }

        public async Task<List<CustomerDTO>> GetCustomersBatchAsync(int skip, int take)
        {
            return await _repository.GetCustomersBatchAsync(skip, take);
        }


    }
}
