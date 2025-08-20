using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs.Marketplace;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class OttoAccountRepository
    {
        private readonly AppDbContext _context;

        public OttoAccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<OttoAccountDto> GetAllAsync()
        {
            return _context.tOttoAccounts
                .AsNoTracking()
                .Select(oa => new OttoAccountDto
                {
                    Id = oa.Id,
                    //MarketplaceConfigurationId = oa.MarketplaceConfigurationId,
                    AccessToken = oa.AccessToken,
                    RefreshToken = oa.RefreshToken,
                    TokenExpiry = oa.TokenExpiry,
                    ClientEmail = oa.ClientEmail,
                    LastSyncProducts = oa.LastSyncProducts,
                    LastSyncOrders = oa.LastSyncOrders,
                    LastSyncShipments = oa.LastSyncShipments,
                    
                });
        }

        public async Task<int> AddAsync(OttoAccountDto dto)
        {
            var entity = new tOttoAccount
            {
                AccessToken = dto.AccessToken,
                RefreshToken = dto.RefreshToken,
                TokenExpiry = dto.TokenExpiry,
                ClientEmail = dto.ClientEmail,
                LastSyncProducts = dto.LastSyncProducts,
                LastSyncOrders = dto.LastSyncOrders,
                LastSyncShipments = dto.LastSyncShipments,
                CreatedAt = DateTime.UtcNow
            };

            _context.tOttoAccounts.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task UpdateAsync(OttoAccountDto dto)
        {
            var entity = await _context.tOttoAccounts.FindAsync(dto.Id);
            if (entity == null) return;

            entity.AccessToken = dto.AccessToken;
            entity.RefreshToken = dto.RefreshToken;
            entity.TokenExpiry = dto.TokenExpiry;
            entity.ClientEmail = dto.ClientEmail;
            entity.LastSyncProducts = dto.LastSyncProducts;
            entity.LastSyncOrders = dto.LastSyncOrders;
            entity.LastSyncShipments = dto.LastSyncShipments;

            _context.tOttoAccounts.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.tOttoAccounts.FindAsync(id);
            if (entity != null)
            {
                _context.tOttoAccounts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<OttoAccountDto?> GetByMarketplaceConfigIdAsync()
        {
            return await _context.tOttoAccounts
                .AsNoTracking()
                .Select(oa => new OttoAccountDto
                {
                    Id = oa.Id,
                    AccessToken = oa.AccessToken,
                    RefreshToken = oa.RefreshToken,
                    TokenExpiry = oa.TokenExpiry,
                    ClientEmail = oa.ClientEmail,
                    LastSyncProducts = oa.LastSyncProducts,
                    LastSyncOrders = oa.LastSyncOrders,
                    LastSyncShipments = oa.LastSyncShipments
                })
                .FirstOrDefaultAsync();
        }
    }
}

