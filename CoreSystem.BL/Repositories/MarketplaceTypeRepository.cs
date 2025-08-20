using AutoMapper;
using AutoMapper.QueryableExtensions;
using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Services;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.DTOs;
using CoreSystem.Shared.DTOs.Marketplace;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoreSystem.BL.Repositories
{
    public class MarketplaceTypeRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;  // Injected HTTP client
        private int _requestId = 1;              // Request ID (you can use an auto-incrementing counter)
        private const string JsonRpcVersion = "2.0"; // Define the JSON-RPC version
        private int Uid;
        private readonly IMarketplaceAccountStrategyFactory _strategyFactory;
        public MarketplaceTypeRepository(AppDbContext context, IMapper mapper, HttpClient httpClient,IMarketplaceAccountStrategyFactory strategy)
        {
            _context = context;
            _mapper = mapper;
            _httpClient = httpClient;
            _strategyFactory = strategy;
        }

        public async Task<List<MarketplaceTypeDTO>> GetAllAsync()
        {
            return await _context.tMarketplaceTypes
                .ProjectTo<MarketplaceTypeDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<MarketplaceTypeDTO>> GetAllEnabledAsync()
        {
            return await _context.tMarketplaceTypes
                //.Where(x => x.bEnabled == true)
                .ProjectTo<MarketplaceTypeDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<MarketplaceTypeDTO?> GetByName(string MarketplaceName)
        {
            return await _context.tMarketplaceTypes
                .Where(x => x.sName == MarketplaceName)
                .ProjectTo<MarketplaceTypeDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<List<MarketplaceAccountSelectItem>> GetMarketplaceAccountSelectListAsync()
        {
            List<MarketplaceAccountSelectItem> Accounts = new List<MarketplaceAccountSelectItem>();
            var kauflandItems = await _context.tMarketplaceTypes
                .Where(mt => mt.tKauflandAccounts.Any())
                .SelectMany(mt => mt.tKauflandAccounts.Select(acc => new MarketplaceAccountSelectItem
                {
                    DisplayName = acc.AccountName + " - " + mt.sName,
                    Value = Tuple.Create(mt.kMarketplaceType, acc.Id)
                }))
                .ToListAsync();

            Accounts.AddRange(kauflandItems);
            var shopifyItems = await _context.tMarketplaceTypes
                .Where(mt => mt.tShopifyAccounts.Any())
                .SelectMany(mt => mt.tShopifyAccounts.Select(acc => new MarketplaceAccountSelectItem
                {
                    DisplayName = acc.AccountName + " - " + mt.sName,
                    Value = Tuple.Create(mt.kMarketplaceType, acc.Id)
                }))
                .ToListAsync();

            var OdooItems = await _context.tMarketplaceTypes
                 .Where(mt => mt.tOdooAccounts.Any())
                 .SelectMany(mt => mt.tOdooAccounts.Select(acc => new MarketplaceAccountSelectItem
                 {
                     DisplayName = acc.UserName + " - " + mt.sName,
                     Value = Tuple.Create(mt.kMarketplaceType, acc.Id)
                 }))
                 .ToListAsync();
            var OttoItems = await _context.tMarketplaceTypes
                 .Where(mt => mt.tOttoAccounts.Any())
                 .SelectMany(mt => mt.tOttoAccounts.Select(acc => new MarketplaceAccountSelectItem
                 {
                     DisplayName = acc.AccountName + " - " + mt.sName,
                     Value = Tuple.Create(mt.kMarketplaceType, acc.Id)
                 }))
                 .ToListAsync();

            Accounts.AddRange(shopifyItems);
            return Accounts;
        }


        public async Task<bool> ToggleSyncStatusAsync(ToggleSyncStatusDTO dto)
        {
            var allowedFields = new[] { "SyncProducts", "SyncOrders", "SyncCustomers", "SyncSuppliers" };
            if (!allowedFields.Contains(dto.FieldName))
                throw new ArgumentException($"الحقل {dto.FieldName} غير مدعوم");

            var entity = await _context.tOdooAccounts.FirstOrDefaultAsync();
            var property = entity.GetType().GetProperty(dto.FieldName);
            if (property == null)
                return false;

            bool currentValue = (bool)property.GetValue(entity);
            property.SetValue(entity, !currentValue);

            await _context.SaveChangesAsync();

            return !currentValue;
        }

        public async Task<MarketplaceTypeDTO?> GetByIdAsync(int id)
        {
            var entity = await _context.tMarketplaceTypes.FirstOrDefaultAsync(x => x.kMarketplaceType == id);
            return entity == null ? null : _mapper.Map<MarketplaceTypeDTO>(entity);
        }

        public async Task<int> AddAsync(MarketplaceTypeDTO dto)
        {
            var entity = _mapper.Map<tMarketplaceType>(dto);
            _context.tMarketplaceTypes.Add(entity);
            var affected = await _context.SaveChangesAsync();
            return affected > 0 ? entity.kMarketplaceType : 0;
        }

        public async Task<int> UpdateAsync(MarketplaceTypeDTO dto)
        {
            var entity = await _context.tMarketplaceTypes.FindAsync(dto.kMarketplaceType);
            if (entity != null)
            {
                _mapper.Map(dto, entity);
                _context.tMarketplaceTypes.Update(entity);
                var affected = await _context.SaveChangesAsync();
                return affected > 0 ? entity.kMarketplaceType : 0;
            }
            return 0;
        }

        public async Task<object?> GetAccountsByMarketplaceTypeIdAsync(int marketplaceTypeId)
        {
            // Get the marketplace name
            var marketplace = await _context.tMarketplaceTypes
                .FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);

            if (marketplace == null)
                return null;

            var marketplaceName = marketplace.sName?.ToLower();
            var strategy = _strategyFactory.GetStrategy(marketplaceName ?? string.Empty);

            if (strategy == null)
                return null;

            return await strategy.GetAccountsByMarketplaceTypeId(marketplaceTypeId, marketplace.sName!);
 
        }


        public async Task<object?> GetAccountByMarketplaceTypeIdAndAccountIdAsync(int marketplaceTypeId, int accountId)
        {
            // Get the marketplace type
            var marketplace = await _context.tMarketplaceTypes
                .FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);

            if (marketplace == null)
                return null;

            var marketplaceName = marketplace.sName;
            var strategy = _strategyFactory.GetStrategy(marketplaceName ?? string.Empty);

            if (strategy == null)
                return null;

            return await strategy.GetAccountByMarketplaceTypeIdAndAccountId(marketplaceTypeId, accountId);
          
        }

        public async Task<bool> AuthenticateSync(tOdooAccount odooAccount)
        {
            if (odooAccount == null)
            {
                Console.WriteLine("Odoo account is null.");
                return false;
            }

            var loginPayload = new
            {
                jsonrpc = JsonRpcVersion,
                method = "call",
                @params = new
                {
                    db = odooAccount.DataBaseName,
                    login = odooAccount.UserName,
                    password = odooAccount.Password
                },
                id = _requestId++
            };

            var content = new StringContent(JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(odooAccount.URL + "/web/session/authenticate", content);

                // Check for successful response status code
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Failed to authenticate. HTTP Status: {response.StatusCode}");
                    return false;
                }

                var responseString = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseString);

                // Check if result is present (successful authentication)
                if (jsonDoc.RootElement.TryGetProperty("result", out var result))
                {
                    Uid = result.GetProperty("uid").GetInt32();
                    Console.WriteLine("Authentication successful, UID: " + Uid);
                    return true;
                }

                // If authentication failed, log error message
                if (jsonDoc.RootElement.TryGetProperty("error", out var error))
                {
                    string errorMessage = error.GetProperty("message").GetString();
                    Console.WriteLine("Authentication failed: " + errorMessage);
                }

                return false;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("Error making the HTTP request: " + ex.Message);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Error parsing the response: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
            }

            return false;
        }

        public async Task<int> CreateAccount(ExpandoObject data)
        {
            var dict = data as IDictionary<string, object>;

            if (!dict.TryGetValue("MarketplaceTypeId", out var marketplaceIdObj) ||
                !int.TryParse(marketplaceIdObj?.ToString(), out int marketplaceTypeId))
            {
                return 0;
            }

            var marketplace = await _context.tMarketplaceTypes.FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);
            if (marketplace == null)
                return 0;

            string marketplaceName = marketplace.sName;
            var strategy = _strategyFactory.GetStrategy(marketplaceName ?? string.Empty);

            if (strategy == null)
                return 0;
            return await strategy.CreateAccount(dict, marketplaceTypeId);
           }

        public async Task<bool> UpdateAccount(ExpandoObject data)
        {
            var dict = data as IDictionary<string, object>;

            if (!dict.TryGetValue("MarketplaceTypeId", out var marketplaceIdObj) ||
                !int.TryParse(marketplaceIdObj?.ToString(), out int marketplaceTypeId))
            {
                return false;
            }

            if (!dict.TryGetValue("Id", out var idObj) ||
                !int.TryParse(idObj?.ToString(), out int accountId))
            {
                return false;
            }

            var marketplace = await _context.tMarketplaceTypes.FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);
            if (marketplace == null)
                return false;

            string marketplaceName = marketplace.sName;
            var strategy = _strategyFactory.GetStrategy(marketplaceName ?? string.Empty);

            if (strategy == null)
                return false;
            return await strategy.UpdateAccount(dict, marketplaceTypeId, accountId);                   
        }

        public async Task<bool> DeleteAccount(int marketplaceTypeId, int accountId)
        {
            var marketplace = await _context.tMarketplaceTypes
                .FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);

            if (marketplace == null)
                return false;

            string marketplaceName = marketplace.sName;
            var strategy = _strategyFactory.GetStrategy(marketplaceName ?? string.Empty);

            if (strategy == null)
                return false;
            return await strategy.DeleteAccount(accountId, marketplaceTypeId);
        }

        public async Task<bool> UpdateEnabledAsync(List<MarketplaceTypeDTO> selections)
        {
            var ids = selections.Select(s => s.kMarketplaceType).ToHashSet();

            // Pull only the rows we’ll touch
            var entities = await _context.tMarketplaceTypes
                                     .Where(m => ids.Contains(m.kMarketplaceType))
                                     .ToListAsync();

            // Apply incoming state
            foreach (var entity in entities)
            {
                var dto = selections.First(s => s.kMarketplaceType == entity.kMarketplaceType);
                //entity.bEnabled = dto.Enabled;
            }

            var SavedRows = await _context.SaveChangesAsync();
            return SavedRows > 0 ? true : false;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.tMarketplaceTypes.FindAsync(id);
            if (entity != null)
            {
                _context.tMarketplaceTypes.Remove(entity);
                var affected = await _context.SaveChangesAsync();
                return affected > 0;
            }
            return false;
        }

    }
}
