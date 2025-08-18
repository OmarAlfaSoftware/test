using AutoMapper;
using AutoMapper.QueryableExtensions;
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
        public MarketplaceTypeRepository(AppDbContext context, IMapper mapper, HttpClient httpClient)
        {
            _context = context;
            _mapper = mapper;
            _httpClient = httpClient;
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

            switch (marketplaceName)
            {
                case "shopify":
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
                                MarketplaceTypeName = marketplace.sName,
                                StoreName = string.Empty
                            }
                        };
                    }

                    return shopifyAccounts;

                case "kaufland":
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
                                MarketplaceTypeName = marketplace.sName
                            }
                        };
                    }

                    return kauflandAccounts;


                case "odoo":
                    var OdooAccounts = await _context.tOdooAccounts
                        .Where(a => a.kMarketplaceTypeId == marketplaceTypeId)
                        .ProjectTo<OdooAccounts>(_mapper.ConfigurationProvider)
                        .ToListAsync();

                    if (OdooAccounts == null || !OdooAccounts.Any())
                    {
                        OdooAccounts = new List<OdooAccounts>
                        {
                            new OdooAccounts
                            {
                                UserName = string.Empty,
                                URL = string.Empty,
                                DataBaseName = string.Empty,
                                Id = 0,
                                marketplaceTypeId = marketplaceTypeId,
                                Password = string.Empty,
                                marketplaceTypeName = marketplace.sName
                            }
                        };
                    }

                    return OdooAccounts;


                case "otto":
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


                // Add more marketplaces here
                default:
                    return null;
            }
        }



        public async Task<object?> GetAccountByMarketplaceTypeIdAndAccountIdAsync(int marketplaceTypeId, int accountId)
        {
            // Get the marketplace type
            var marketplace = await _context.tMarketplaceTypes
                .FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);

            if (marketplace == null)
                return null;

            var marketplaceName = marketplace.sName?.ToLower();

            switch (marketplaceName)
            {
                case "shopify":
                    var shopifyAccount = await _context.tShopifyAccounts
                        .Where(a => a.MarketplaceTypeId == marketplaceTypeId && a.Id == accountId)
                        .ProjectTo<ShopifyAccountDTO>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    return shopifyAccount;

                case "kaufland":
                    var kauflandAccount = await _context.tKauflandAccounts
                        .Where(a => a.MarketPlaceTypeId == marketplaceTypeId && a.Id == accountId)
                        .ProjectTo<KauflandAccountDTO>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    return kauflandAccount;

                case "odoo":
                    var OdooAccount = await _context.tOdooAccounts
                        .Where(a => a.kMarketplaceTypeId == marketplaceTypeId && a.Id == accountId)
                        .ProjectTo<OdooAccounts>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    return OdooAccount;
                case "otto":
                    var OttoAccount = await _context.tOttoAccounts
                        .Where(a => a.kMarketplaceId == marketplaceTypeId && a.Id == accountId)
                        .ProjectTo<OttoAccountDto>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    return OttoAccount;

                // Add more marketplaces as needed
                default:
                    return null;
            }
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

            string marketplaceName = marketplace.sName?.ToLower();

            switch (marketplaceName)
            {
                case "shopify":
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

                case "kaufland":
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


                case "odoo":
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
                        AccountName = dict.TryGetValue("accountName", out var odooAccountName) ? odooAccountName?.ToString() : ""
                    };

                    var Authenicate =  await AuthenticateSync(Odoo);
                    if (!Authenicate)
                    {
                        return 0;   
                    }

                    _context.tOdooAccounts.Add(Odoo);
                    await _context.SaveChangesAsync();
                    return Odoo.Id;


                case "otto":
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

                // Add more cases for other marketplaces

                default:
                    return 0;
            }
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

            switch (marketplaceName)
            {
                case nameof(MarketplaceType.Shopify):

                    var shopifyAccount = await _context.tShopifyAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketplaceTypeId == marketplaceTypeId);

                    if (shopifyAccount == null) return false;

                    shopifyAccount.AccountName = dict.TryGetValue("accountName", out var an) ? an?.ToString() : shopifyAccount.AccountName;
                    shopifyAccount.ApiToken = dict.TryGetValue("apiToken", out var tk) ? tk?.ToString() : shopifyAccount.ApiToken;
                    shopifyAccount.StoreName = dict.TryGetValue("storeName", out var sn) ? sn?.ToString() : shopifyAccount.StoreName;

                    _context.tShopifyAccounts.Update(shopifyAccount);
                    await _context.SaveChangesAsync();
                    return true;

                case nameof(MarketplaceType.Kaufaland):
                    var kauflandAccount = await _context.tKauflandAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketPlaceTypeId == marketplaceTypeId);

                    if (kauflandAccount == null) return false;

                    kauflandAccount.AccountName = dict.TryGetValue("accountName", out var ka) ? ka?.ToString() : kauflandAccount.AccountName;
                    kauflandAccount.ClientId = dict.TryGetValue("clientId", out var cid) ? cid?.ToString() : kauflandAccount.ClientId;
                    kauflandAccount.ClientSecret = dict.TryGetValue("clientSecret", out var cs) ? cs?.ToString() : kauflandAccount.ClientSecret;

                    _context.tKauflandAccounts.Update(kauflandAccount);
                    await _context.SaveChangesAsync();
                    return true;

                case nameof(MarketplaceType.Odoo):
                    var OdooAccount = await _context.tOdooAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceTypeId == marketplaceTypeId);

                    if (OdooAccount == null) return false;

                    OdooAccount.UserName = dict.TryGetValue("userName", out var userName) ? userName?.ToString() : OdooAccount.UserName;
                    OdooAccount.DataBaseName = dict.TryGetValue("dataBaseName", out var dataBaseName) ? dataBaseName?.ToString() : OdooAccount.DataBaseName;
                    OdooAccount.Password = dict.TryGetValue("password", out var password) ? password?.ToString() : OdooAccount.Password;
                    OdooAccount.URL = dict.TryGetValue("url", out var uRL) ? uRL?.ToString() : OdooAccount.URL;
                    OdooAccount.AccountName = dict.TryGetValue("accountName", out var account) ? account?.ToString() : OdooAccount.AccountName;

                    _context.tOdooAccounts.Update(OdooAccount);
                    await _context.SaveChangesAsync();
                    return true;


                case nameof(MarketplaceType.Otto):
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

                // Add more marketplaces here

                default:
                    return false;
            }
        }

        public async Task<bool> DeleteAccount(int marketplaceTypeId, int accountId)
        {
            var marketplace = await _context.tMarketplaceTypes
                .FirstOrDefaultAsync(m => m.kMarketplaceType == marketplaceTypeId);

            if (marketplace == null)
                return false;

            string marketplaceName = marketplace.sName?.ToLower();

            switch (marketplaceName)
            {
                case "shopify":
                    var shopifyAccount = await _context.tShopifyAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketplaceTypeId == marketplaceTypeId);

                    if (shopifyAccount == null)
                        return false;

                    _context.tShopifyAccounts.Remove(shopifyAccount);
                    await _context.SaveChangesAsync();
                    return true;

                case "kaufland":
                    var kauflandAccount = await _context.tKauflandAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.MarketPlaceTypeId == marketplaceTypeId);

                    if (kauflandAccount == null)
                        return false;

                    _context.tKauflandAccounts.Remove(kauflandAccount);
                    await _context.SaveChangesAsync();
                    return true;


                case "odoo":
                    var OdooAccount = await _context.tOdooAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceTypeId == marketplaceTypeId);

                    if (OdooAccount == null)
                        return false;

                    _context.tOdooAccounts.Remove(OdooAccount);
                    await _context.SaveChangesAsync();
                    return true;

                case "otto":
                    var ottoAccount = await _context.tOttoAccounts
                        .FirstOrDefaultAsync(a => a.Id == accountId && a.kMarketplaceId == marketplaceTypeId);

                    if (ottoAccount == null)
                        return false;

                    _context.tOttoAccounts.Remove(ottoAccount);
                    await _context.SaveChangesAsync();
                    return true;

                // Add more marketplaces here...

                default:
                    return false;
            }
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
