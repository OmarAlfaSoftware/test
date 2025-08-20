using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Config;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.MarketPlacesStrategeyPattern
{
    public class OdooAccountStrategy : IMarketPlaceTypeStrategy
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private MarketplaceTypeRepository _repository;
        
        public OdooAccountStrategy(AppDbContext context, IMapper mapper, MarketplaceTypeRepository repository) 
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateAccount(IDictionary<string, object> dict, int marketplaceTypeId)
        {
            var accountExist = await _context.tOdooAccounts.FirstOrDefaultAsync();
            if (accountExist != null)
            {
                return 0;
            }
            var Odoo = new tOdooAccount
            {
                kMarketplaceTypeId = marketplaceTypeId,
                UserName = dict.TryGetValue("userName", out var user) ? user?.ToString() : "",
                URL = dict.TryGetValue("url", out var url) ? url?.ToString() : "",
                DataBaseName = dict.TryGetValue("dataBaseName", out var db) ? db?.ToString() : "",
                Password = dict.TryGetValue("password", out var password) ? password?.ToString() : "",
                AccountName = dict.TryGetValue("accountName", out var odooAccountName) ? odooAccountName?.ToString() : "",
                SyncCustomers = true,
                SyncOrders = true,
                SyncProducts = true,
                SyncSuppliers = true
            };
            
            var Authenicate = await _repository.AuthenticateSync(Odoo);
            if (!Authenicate)
            {
                return 0;
            }

            _context.tOdooAccounts.Add(Odoo);
            await _context.SaveChangesAsync();
            return Odoo.Id;
        }

        public async Task<bool> DeleteAccount(int accountId, int marketplacetypeId)
        {
            var OdooAccount = await _context.tOdooAccounts
                       .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceTypeId == marketplacetypeId);

            if (OdooAccount == null)
                return false;

            _context.tOdooAccounts.Remove(OdooAccount);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetAccountByMarketplaceTypeIdAndAccountId(int marketplaceTypeId, int accountId)
        {
            var OdooAccount = await _context.tOdooAccounts
                       .Where(a => a.kMarketplaceTypeId == marketplaceTypeId && a.Id == accountId)
                       .ProjectTo<OdooAccounts>(_mapper.ConfigurationProvider)
                       .FirstOrDefaultAsync();
            return OdooAccount;
        }


        public async Task<object> GetAccountsByMarketplaceTypeId(int marketplaceTypeId, string marketplacename)
        {
            var odooAccounts = await _context.tOdooAccounts
                       .Where(a => a.kMarketplaceTypeId == marketplaceTypeId)
                       .ProjectTo<OdooAccounts>(_mapper.ConfigurationProvider)
                       .ToListAsync();

            if (odooAccounts == null || !odooAccounts.Any())
            {
                odooAccounts = new List<OdooAccounts>
                        {
                            new OdooAccounts
                            {
                                UserName = string.Empty,
                                URL = string.Empty,
                                DataBaseName = string.Empty,
                                Id = 0,
                                marketplaceTypeId = marketplaceTypeId,
                                Password = string.Empty,
                                marketplaceTypeName = marketplacename
                            }
                        };
            }

            return odooAccounts;
        }

        public async Task<bool> UpdateAccount(IDictionary<string, object> dict, int marketplaceTypeId, int accountId)
        {
            var OdooAccount = await _context.tOdooAccounts
                         .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceTypeId == marketplaceTypeId);

            if (OdooAccount == null) return false;

            OdooAccount.UserName = dict.TryGetValue("userName", out var userName) ? userName?.ToString() : OdooAccount.UserName;
            OdooAccount.DataBaseName = dict.TryGetValue("dataBaseName", out var dataBaseName) ? dataBaseName?.ToString() : OdooAccount.DataBaseName;
            OdooAccount.Password = dict.TryGetValue("password", out var password) ? password?.ToString() : OdooAccount.Password;
            OdooAccount.URL = dict.TryGetValue("url", out var uRL) ? uRL?.ToString() : OdooAccount.URL;
            OdooAccount.AccountName = dict.TryGetValue("accountName", out var account) ? account?.ToString() : OdooAccount.AccountName;
            OdooAccount.SyncCustomers = true;
            OdooAccount.SyncSuppliers = true;
            OdooAccount.SyncProducts = true;
            OdooAccount.SyncOrders = true;
            _context.tOdooAccounts.Update(OdooAccount);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
