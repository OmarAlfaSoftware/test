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
    public class ShopifyAccountRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ShopifyAccountRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ShopifyAccountDTO>> GetAllAsync()
        {
            return await _context.tShopifyAccounts
                .Include(a => a.MarketplaceType)
                //.Where(s => s.MarketplaceType.bEnabled == true)
                .ProjectTo<ShopifyAccountDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<ShopifyAccountDTO?> GetByIdAsync(int id)
        {
            var entity = await _context.tShopifyAccounts
                .Include(a => a.MarketplaceType)
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<ShopifyAccountDTO>(entity);
        }

        public async Task<int> AddAsync(ShopifyAccountDTO dto)
        {
            
            var entity = new tShopifyAccount() { AccountName = dto.AccountName , StoreName = dto.StoreName , ApiToken = dto.ApiToken , MarketplaceTypeId = dto.MarketplaceTypeId };
            _context.tShopifyAccounts.Add(entity);
            var AcceftedRows = await _context.SaveChangesAsync();
            return AcceftedRows > 0 ? entity.Id : 0; // Return the Id if successful, otherwise 0
        }

        public async Task<int> UpdateAsync(ShopifyAccountDTO dto)
        {
            var entity = await _context.tShopifyAccounts.FindAsync(dto.Id);
            if (entity != null)
            {
                _mapper.Map(dto, entity);
                _context.tShopifyAccounts.Update(entity);
                var AffectedRows = await _context.SaveChangesAsync();
                return AffectedRows > 0 ? entity.Id : 0; // Return the Id if successful, otherwise 0
            }
            return 0; // Return 0 if the entity was not found
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tShopifyAccounts.FindAsync(id);
            if (entity != null)
            {
                _context.tShopifyAccounts.Remove(entity);
                var AffectedRows = await _context.SaveChangesAsync();
                return AffectedRows > 0; // Return true if the entity was successfully deleted
            }
            return false; // Return false if the entity was not found
        }
    }
}
