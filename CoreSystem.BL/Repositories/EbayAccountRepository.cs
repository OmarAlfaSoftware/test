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
    public class EbayAccountRepository
    {
        private readonly AppDbContext _context;

        public EbayAccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EbayAccountDto>> GetAllAsync()
        {
            return await _context.tEbayAccounts
                .Include(e => e.MarketplaceConfiguration)
                .Select(e => new EbayAccountDto
                {
                    Id = e.Id,
                    MarketplaceConfigurationId = e.MarketplaceConfigurationId ?? 0,
                    AccessToken = e.AccessToken,
                    RefreshToken = e.RefreshToken,
                    TokenExpiry = e.TokenExpiry,
                    MarketplaceUserName = e.MarketplaceUserName,
                    MarketplaceConfig = new MarketplaceConfigurationDto
                    {
                        Id = e.MarketplaceConfiguration.MarketplaceConfigurationId,
                        AccountName = e.MarketplaceConfiguration.AccountName,
                        IsActive = e.MarketplaceConfiguration.IsActive ?? false,
                        UseSandbox = e.MarketplaceConfiguration.UseSandbox ?? false
                    }
                })
                .ToListAsync();
        }

        public async Task AddAsync(EbayAccountDto dto)
        {
            var entity = new tEbayAccount
            {
                MarketplaceConfigurationId = dto.MarketplaceConfigurationId,
                AccessToken = dto.AccessToken,
                RefreshToken = dto.RefreshToken,
                TokenExpiry = dto.TokenExpiry,
                MarketplaceUserName = dto.MarketplaceUserName,
                CreatedAt = DateTime.UtcNow
            };

            _context.tEbayAccounts.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EbayAccountDto dto)
        {
            var entity = await _context.tEbayAccounts.FindAsync(dto.Id);
            if (entity == null) return;

            entity.MarketplaceConfigurationId = dto.MarketplaceConfigurationId;
            entity.AccessToken = dto.AccessToken;
            entity.RefreshToken = dto.RefreshToken;
            entity.TokenExpiry = dto.TokenExpiry;
            entity.MarketplaceUserName = dto.MarketplaceUserName;

            _context.tEbayAccounts.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tEbayAccounts.FindAsync(id);
            if (entity != null)
            {
                _context.tEbayAccounts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<EbayAccountDto?> GetByMarketplaceConfigIdAsync(int configId)
        {
            return _context.tEbayAccounts
                .Where(e => e.MarketplaceConfigurationId == configId)
                .Select(e => new EbayAccountDto
                {
                    Id = e.Id,
                    MarketplaceConfigurationId = e.MarketplaceConfigurationId ?? 0,
                    AccessToken = e.AccessToken,
                    RefreshToken = e.RefreshToken,
                    TokenExpiry = e.TokenExpiry,
                    MarketplaceUserName = e.MarketplaceUserName
                })
                .FirstOrDefault();
        }
    }
}
