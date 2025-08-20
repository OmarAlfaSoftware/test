using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Interfaces;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Config;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.MarketPlacesStrategeyPattern
{
    public class ShopifyAccountStrategy : IMarketPlaceTypeStrategy
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ShopifyAccountStrategy(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateAccount(IDictionary<string, object> dict, int marketplaceTypeId)
        {
            var shopify = new tShopifyAccount
            {
                MarketplaceTypeId = marketplaceTypeId,
                AccountName = dict.TryGetValue("accountName", out var an) ? an?.ToString() : "",
                ApiToken = dict.TryGetValue("apiToken", out var tk) ? tk?.ToString() : "",
                StoreName = dict.TryGetValue("storeName", out var sn) ? sn?.ToString() : ""
            };

            _context.tShopifyAccounts.Add(shopify);
            await _context.SaveChangesAsync();
            return shopify.Id;
        }

        public async Task<bool> DeleteAccount(int accountId, int marketplacetypeId)
        {
            var shopifyAccount = await _context.tShopifyAccounts
                      .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketplaceTypeId == marketplacetypeId);

            if (shopifyAccount == null)
                return false;

            _context.tShopifyAccounts.Remove(shopifyAccount);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetAccountByMarketplaceTypeIdAndAccountId(int marketplaceTypeId, int accountId)
        {
            var shopifyAccount = await _context.tShopifyAccounts
                         .Where(a => a.MarketplaceTypeId == marketplaceTypeId && a.Id == accountId)
                         .ProjectTo<ShopifyAccountDTO>(_mapper.ConfigurationProvider)
                         .FirstOrDefaultAsync();
            return shopifyAccount;
        }

       

        public async Task<object> GetAccountsByMarketplaceTypeId(int marketplaceTypeId, string marketplacename)
        {
            var shopifyAccounts = await _context.tShopifyAccounts
                       .Where(a => a.MarketplaceTypeId == marketplaceTypeId)
                       .ProjectTo<ShopifyAccountDTO>(_mapper.ConfigurationProvider)
                       .ToListAsync();

            if (shopifyAccounts == null || !shopifyAccounts.Any())
            {
                shopifyAccounts = new List<ShopifyAccountDTO>
                        {
                            new ShopifyAccountDTO
                            {
                                AccountName = string.Empty,
                                ApiToken = string.Empty,
                                Id = 0,
                                MarketplaceTypeId = marketplaceTypeId,
                                MarketplaceTypeName = marketplacename,
                                StoreName = string.Empty
                            }
                        };
            }

            return shopifyAccounts;
        }

        public async Task<bool> UpdateAccount(IDictionary<string, object> dict, int marketplaceTypeId, int accountId)
        {
            var shopifyAccount = await _context.tShopifyAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketplaceTypeId == marketplaceTypeId);

            if (shopifyAccount == null) return false;

            shopifyAccount.AccountName = dict.TryGetValue("accountName", out var an) ? an?.ToString() : shopifyAccount.AccountName;
            shopifyAccount.ApiToken = dict.TryGetValue("apiToken", out var tk) ? tk?.ToString() : shopifyAccount.ApiToken;
            shopifyAccount.StoreName = dict.TryGetValue("storeName", out var sn) ? sn?.ToString() : shopifyAccount.StoreName;

            _context.tShopifyAccounts.Update(shopifyAccount);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
