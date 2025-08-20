using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static CoreSystem.Shared.Config.MarketplaceAuthSettings;

namespace CoreSystem.BL.Repositories
{
    public class CustomerRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CustomerRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public IQueryable<CustomerDTO> GetAllAsync()
        {
            return _mapper.ProjectTo<CustomerDTO>(_context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking());
        }



        public IQueryable<CustomerDTO> GetAllMpCustomer()
        {
            return _mapper.ProjectTo<CustomerDTO>(_context.tCustomers
                .Where(c => c.kOdooReference == null || c.kOdooReference == 0) // Only those not yet synced
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking());
        }


        //public async Task<CustomerDTO?> GetByCustomerNumberAsync(string customerNumber)
        //{
        //    return await GetAllAsync().FirstOrDefaultAsync(c => c.CustomerNumber == customerNumber);
        //}

        public async Task<CustomerDTO?> GetByIdAsync(int customerId)
        {
            var customer = await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.kCustomerId == customerId);

            return _mapper.Map<CustomerDTO?>(customer);
        }

        public async Task<PaginatedDtoResult<CustomerDTO>> Search(int page, int pageSize, string? searchterm, string? orderBy)
        {
            // ✅ Step 1: Build the filter expression (only if searchTerm is provided)
            Expression<Func<tCustomer, bool>> filter =
                string.IsNullOrWhiteSpace(searchterm)
                    ? null
                    : p => p.tCustomerAddresses.FirstOrDefault().sCompanyName.ToLower().Contains(searchterm.ToLower());

            // ✅ Step 2: Map orderBy string to expression (manual mapping)
            Expression<Func<tCustomer, object>> orderByExpression = orderBy?.ToLower() switch
            {
                "name" => p => p.sCustomerNumber,
                "id" => p => p.kCustomerId,
                _ => null
            };

            // ✅ Step 3: Call pagination helper
            var result = await new PaginationHelper(_mapper).GetPaginatedDtoAsync<tCustomer, CustomerDTO>(
                _context.tCustomers.AsQueryable(),
                _mapper,
                page: page,
                pageSize: pageSize,
                filter: filter,
                orderBy: orderByExpression,
                descending: true
            );

            return result;
        }

        public async Task<List<CustomerDTO>> GetByCustomerGroupAsync(int customerGroupId)
        {
            var customers = await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .Where(c => c.kCustomerGroupId == customerGroupId)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<CustomerDTO>>(customers);
        }


        public async Task<CustomerDTO> GetCustomerByOdooId(int odooId)
        {
            var customers = await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .FirstOrDefaultAsync(c => c.kOdooReference == odooId);

            return _mapper.Map<CustomerDTO>(customers);
        }




        public async Task<CustomerDTO?> GetByShopifyIdAsync(string shopifyId)
        {
            return await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking()
                .Where(c => c.sCustomerNumber == shopifyId)
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(CustomerDTO dto)
        {
            var entity = _mapper.Map<tCustomer>(dto);

            _context.tCustomers.Add(entity);
            await _context.SaveChangesAsync();

            dto.CustomerId = entity.kCustomerId;
            return entity.kCustomerId;
        }

        public async Task<int> UpdateAsync(CustomerDTO dto)
        {
            var entity = await _context.tCustomers.FindAsync(dto.CustomerId);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);

            _context.tCustomers.Update(entity);
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0 ? entity.kCustomerId : 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tCustomers.FindAsync(id);
            if (entity != null)
            {
                _context.tCustomers.Remove(entity);
                var rowAffected = await _context.SaveChangesAsync();
                return rowAffected > 0;
            }
            return false;
        }

        public async Task<bool> ExistsAsync(string customerNumber)
        {
            return await _context.tCustomers.AnyAsync(c => c.sCustomerNumber == customerNumber);
        }
        public Task<List<string?>> GetAllCustomerNumberAsync()
        {
            return _context.tCustomers
                .AsNoTracking()
                .Select(c => c.sCustomerNumber)
                .Where(number => !string.IsNullOrEmpty(number))
                .Distinct()
                .ToListAsync();
        }

        public async Task<CustomerDTO> CustomerExistAsync(string customerName, string customerNumber)
        {
            return await _context.tCustomers
                .Where(c => c.sCustomerNumber == customerNumber &&
                            c.tCustomerAddresses.Any(a => a.sCompanyName == customerName))
                .Include(c => c.tCustomerAddresses) // Include addresses
                .AsNoTracking() // To avoid tracking in EF
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider) // Use AutoMapper to project to DTO
                .FirstOrDefaultAsync();
        }




        public async Task<CustomerDTO?> GetByCustomerNumber(string customerNumber)
        {
            return await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking()
                .Where(c => c.sCustomerNumber == customerNumber)
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<List<CustomerDTO>> GetByMarketplaceIdAsync(int marketplaceId)
        {
            return await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking()
                .Where(c => c.kMarketplaceAccountId == marketplaceId)
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        public async Task<CustomerDTO?> GetByCustomerNumberAsync(string customerNumber)
        {
            return await _context.tCustomers
                .Include(c => c.kCustomerGroup)
                .Include(c => c.tCustomerAddresses)
                .AsNoTracking()
                .Where(c => c.sCustomerNumber == customerNumber)
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }


        public List<int> GetAllOdooIds()
        {
            return _context.tCustomers
                .Where(c => c.kOdooReference != null)
                .Select(c => c.kOdooReference.Value)
                .ToList();
        }

        public async Task UpdateOdooPartnerIdAsync(int customerId, int odooPartnerId)
        {
            var customer = await _context.tCustomers.FirstOrDefaultAsync(c => c.kCustomerId == customerId);
            if (customer == null)
                throw new InvalidOperationException($"Customer with ID {customerId} not found");

            customer.kOdooReference = odooPartnerId;

            _context.tCustomers.Update(customer);
            await _context.SaveChangesAsync();
        }
        public async Task<List<CustomerDTO>> GetCustomersBatchAsync(int skip, int take)
        {
            return await _context.tCustomers
                .Where(c => c.kOdooReference == null) // only those not yet synced
                .Skip(skip)
                .Take(take)
                .ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }


    }
}
