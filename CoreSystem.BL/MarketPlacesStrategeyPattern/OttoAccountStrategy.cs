using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Interfaces;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Config;
using CoreSystem.Shared.DTOs.Marketplace;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.MarketPlacesStrategeyPattern
{
    public class OttoAccountStrategy : IMarketPlaceTypeStrategy
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        
        public OttoAccountStrategy(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateAccount(IDictionary<string, object> dict, int marketplaceTypeId)
        {
            var otto = new tOttoAccount
            {
                kMarketplaceId = marketplaceTypeId,
                AccountName = dict.TryGetValue("accountName", out var accountName) ? accountName?.ToString() : "",
                ClientId = dict.TryGetValue("clientId", out var clientId) ? clientId?.ToString() : "",
                ClientSecret = dict.TryGetValue("clientSecret", out var clientSecret) ? clientSecret?.ToString() : "",
            };


            _context.tOttoAccounts.Add(otto);
            await _context.SaveChangesAsync();
            return otto.Id;
        }

       
        public async Task<bool> DeleteAccount(int accountId, int marketplacetypeId)
        {
            var ottoAccount = await _context.tOttoAccounts
                       .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceId == marketplacetypeId);

            if (ottoAccount == null)
                return false;

            _context.tOttoAccounts.Remove(ottoAccount);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<object> GetAccountByMarketplaceTypeIdAndAccountId(int marketplaceTypeId, int accountId)
        {
            var OttoAccount = await _context.tOttoAccounts
                       .Where(a => a.kMarketplaceId == marketplaceTypeId && a.Id == accountId)
                       .ProjectTo<OttoAccountDto>(_mapper.ConfigurationProvider)
                       .FirstOrDefaultAsync();
            return OttoAccount;
        }

        public async Task<object> GetAccountsByMarketplaceTypeId(int marketplaceTypeId, string marketplacename)
        {
            var ottoAccounts = await _context.tOttoAccounts
                        .Where(a => a.kMarketplaceId == marketplaceTypeId)
                        .ProjectTo<OttoAccountDto>(_mapper.ConfigurationProvider)
                        .ToListAsync();

            if (ottoAccounts == null || !ottoAccounts.Any())
            {
                ottoAccounts = new List<OttoAccountDto>
                        {
                            new OttoAccountDto
                            {
                                AccountName = string.Empty,
                                ClientId = string.Empty,
                                ClientSecret = string.Empty,
                                Id = 0,
                            }
                        };
            }

            return ottoAccounts;

        }

        public async Task<bool> UpdateAccount(IDictionary<string, object> dict, int marketplaceTypeId, int accountId)
        {
            var ottoAccount = await _context.tOttoAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceId == marketplaceTypeId);

            if (ottoAccount == null) return false;

            ottoAccount.AccountName = dict.TryGetValue("accountName", out var accountNameValue) ? accountNameValue?.ToString() : ottoAccount.AccountName;
            ottoAccount.ClientId = dict.TryGetValue("clientId", out var clientIdValue) ? clientIdValue?.ToString() : ottoAccount.ClientId;
            ottoAccount.ClientSecret = dict.TryGetValue("clientSecret", out var clientSecretValue) ? clientSecretValue?.ToString() : ottoAccount.ClientSecret;
            ottoAccount.LastSyncOrders = dict.TryGetValue("lastSyncOrders", out var lastSyncOrders) ? (DateTime)lastSyncOrders : ottoAccount.LastSyncOrders;


            _context.tOttoAccounts.Update(ottoAccount);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
