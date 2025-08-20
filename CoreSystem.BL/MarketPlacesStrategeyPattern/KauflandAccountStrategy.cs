using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Interfaces;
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
    public class KauflandAccountStrategy : IMarketPlaceTypeStrategy
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public KauflandAccountStrategy(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateAccount(IDictionary<string, object> dict, int marketplaceTypeId)
        {
            var kaufland = new tKauflandAccount
            {
                MarketPlaceTypeId = marketplaceTypeId,
                AccountName = dict.TryGetValue("accountName", out var ka) ? ka?.ToString() : "",
                ClientId = dict.TryGetValue("clientId", out var cid) ? cid?.ToString() : "",
                ClientSecret = dict.TryGetValue("clientSecret", out var cs) ? cs?.ToString() : "",
                CreatedAt = DateTime.Now
            };

            _context.tKauflandAccounts.Add(kaufland);
            await _context.SaveChangesAsync();
            return kaufland.Id;
        }

        public async Task<bool> DeleteAccount(int accountId, int marketplacetypeId)
        {
            var kauflandAccount = await _context.tKauflandAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketPlaceTypeId == marketplacetypeId);

            if (kauflandAccount == null)
                return false;

            _context.tKauflandAccounts.Remove(kauflandAccount);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<object> GetAccountByMarketplaceTypeIdAndAccountId(int marketplaceTypeId, int accountId)
        {
            var kauflandAccount = await _context.tKauflandAccounts
                         .Where(a => a.MarketPlaceTypeId == marketplaceTypeId && a.Id == accountId)
                         .ProjectTo<KauflandAccountDTO>(_mapper.ConfigurationProvider)
                         .FirstOrDefaultAsync();
            return kauflandAccount;
        }

        public async Task<object> GetAccountsByMarketplaceTypeId(int marketplaceTypeId, string marketplacename)
        {
            var kauflandAccounts = await _context.tKauflandAccounts
                       .Where(a => a.MarketPlaceTypeId == marketplaceTypeId)
                       .ProjectTo<KauflandAccountDTO>(_mapper.ConfigurationProvider)
                       .ToListAsync();

            if (kauflandAccounts == null || !kauflandAccounts.Any())
            {
                kauflandAccounts = new List<KauflandAccountDTO>
                        {
                            new KauflandAccountDTO
                            {
                                AccountName = string.Empty,
                                ClientId = string.Empty,
                                ClientSecret = string.Empty,
                                Id = 0,
                                MarketplaceTypeId = marketplaceTypeId,
                                MarketplaceTypeName = marketplacename
                            }
                        };
            }

            return kauflandAccounts;
        }

        public async Task<bool> UpdateAccount(IDictionary<string, object> dict, int marketplaceTypeId, int accountId)
        {
            var kauflandAccount = await _context.tKauflandAccounts
                       .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketPlaceTypeId == marketplaceTypeId);

            if (kauflandAccount == null) return false;

            kauflandAccount.AccountName = dict.TryGetValue("accountName", out var ka) ? ka?.ToString() : kauflandAccount.AccountName;
            kauflandAccount.ClientId = dict.TryGetValue("clientId", out var cid) ? cid?.ToString() : kauflandAccount.ClientId;
            kauflandAccount.ClientSecret = dict.TryGetValue("clientSecret", out var cs) ? cs?.ToString() : kauflandAccount.ClientSecret;

            _context.tKauflandAccounts.Update(kauflandAccount);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
