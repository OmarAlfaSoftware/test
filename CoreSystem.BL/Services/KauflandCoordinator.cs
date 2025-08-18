using Microsoft.Extensions.Logging;
using OdooMiddleware.Services;
using System.Text.Json;

namespace CoreSystem.BL.Services
{
    public class KauflandCoordinator
    {
        private readonly KauflandService _kauflandService;
        private readonly KauflandAccountService _accountService;
        private readonly ILogger<KauflandCoordinator> _log;

        public KauflandCoordinator(KauflandService kauflandService, KauflandAccountService accountService, ILogger<KauflandCoordinator> log)
        {
            _kauflandService = kauflandService;
            _accountService = accountService;
            _log = log;
        }

        // Get All Categories for All Accounts
        public async Task<List<string>> GetCategoriesAsync()
        {
            var allCategories = new List<string>();

            var accounts = await _accountService.GetAllAsync();
            foreach (var acc in accounts)
            {
                try
                {
                    var categories = await _kauflandService.GetCategoriesAsync(acc.ClientId, acc.ClientSecret);
                    Console.WriteLine("✅ Kaufland {Store}: Categories pulled", acc.ClientId);
                    allCategories.Add(categories); // Add the result from KauflandService
                }
                catch (Exception ex)
                {
                    Console.WriteLine( "❌ {Store}: Category sync failed", acc.ClientId);
                }
            }

            return allCategories;
        }

        // Get All Orders for All Accounts
        public async Task<List<string>> GetAllOrdersAsync()
        {
            var allOrders = new List<string>();

            var accounts = await _accountService.GetAllAsync();
            foreach (var acc in accounts)
            {
                try
                {
                    var orders = await _kauflandService.GetAllOrdersAsync(acc.ClientId, acc.ClientSecret);
                    Console.WriteLine("✅ Kaufland {Store}: Orders pulled", acc.ClientId);
                    allOrders.Add(orders); // Add the result from KauflandService
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ {Store}: Order sync failed", acc.ClientId);
                }
            }

            return allOrders;
        }

        // Get All Customers for All Accounts
        public async Task<List<string>> GetCustomersAsync()
        {
            var allCustomers = new List<string>();

            var accounts = await _accountService.GetAllAsync();
            foreach (var acc in accounts)
            {
                try
                {
                    var customers = await _kauflandService.GetCustomersAsync(acc.ClientId, acc.ClientSecret);
                    Console.WriteLine("✅ {Store}: Customers pulled", acc.ClientId);
                    allCustomers.Add(customers); // Add the result from KauflandService
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ {Store}: Customer sync failed", acc.ClientId);
                }
            }

            return allCustomers;
        }

        // Update Product Stock for All Accounts
        public async Task<List<string>> UpdateProductStockAsync(string sku, int stock)
        {
            var allResponses = new List<string>();

            var accounts = await _accountService.GetAllAsync();
            foreach (var acc in accounts)
            {
                try
                {
                    var response = await _kauflandService.UpdateProductStockAsync(acc.ClientId, acc.ClientSecret, sku, stock);
                    Console.WriteLine("✅ {Store}: Stock updated for product SKU {Sku}", acc.ClientId, sku);
                    allResponses.Add(response); // Add the result from KauflandService
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ {Store}: Stock update failed for SKU {Sku}", acc.ClientId, sku);
                }
            }

            return allResponses;
        }

        // Upload Product File for All Accounts
        public async Task<List<string>> UploadProductFileAsync(string fileUrl)
        {
            var allResponses = new List<string>();

            var accounts = await _accountService.GetAllAsync();
            foreach (var acc in accounts)
            {
                try
                {
                    var response = await _kauflandService.UploadProductFileAsync(acc.ClientId, acc.ClientSecret, fileUrl);
                    _log.LogInformation("✅ {Store}: Product file uploaded", acc.ClientId);
                    allResponses.Add(response); // Add the result from KauflandService
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌ {Store}: Product file upload failed", acc.ClientId);
                }
            }

            return allResponses;
        }

        // Get Units for All Accounts
        // 🛠 GetUnitsAsync now returns ONE JSON array with the units of all accounts
        public async Task<string> GetUnitsAsync()
        {
            var accounts = await _accountService.GetAllAsync();
            var allUnits = new List<KauflandUnitDto>();

            foreach (var acc in accounts)
            {
                try
                {
                    string json = await _kauflandService.GetUnitsAsync(acc.ClientId,
                                                                       acc.ClientSecret);

                    var parsed = JsonSerializer.Deserialize<KauflandUnitResponse>(json,
                                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (parsed?.Data != null)
                        allUnits.AddRange(parsed.Data);

                    _log.LogInformation("✅ {Store}: Units pulled", acc.ClientId);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌ {Store}: Units sync failed", acc.ClientId);
                }
            }

            // Return ONE response object so the importer stays untouched
            var consolidated = new KauflandUnitResponse { Data = allUnits };
            return JsonSerializer.Serialize(consolidated);
        }



        // Get Product by Id for All Accounts
        // KauflandCoordinator.cs
        public async Task<string?> GetProductByIdAsync(string productId)
        {
            var accounts = await _accountService.GetAllAsync();

            foreach (var acc in accounts)
            {
                try
                {
                    string json = await _kauflandService.GetProductByIdAsync(
                                      acc.ClientId,
                                      acc.ClientSecret,
                                      productId);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        // ✅  choose ONE of the following lines …

                        // 1. use the logger (recommended)
                        _log.LogInformation("✅ {Store}: Product pulled for ID {ProductId}",
                                            acc.ClientId, productId);

                        // 2. or plain Console without placeholders
                        // Console.WriteLine($"✅ {acc.ClientId}: Product pulled for ID {productId}");

                        return json;      // hand back ONE document
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex,
                        "❌ {Store}: Product sync failed for ID {ProductId}",
                        acc.ClientId, productId);

                    // or: Console.WriteLine($"❌ {acc.ClientId}: Product sync failed for ID {productId} — {ex}");
                }
            }

            return null;  // nothing found
        }



        // KauflandCoordinator.cs
        public async Task<string> GetOrderUnitsAsync()
        {
            var accounts = await _accountService.GetAllAsync();
            var allUnits = new List<KauflandOrderUnit>();

            foreach (var acc in accounts)
            {
                try
                {
                    string json = await _kauflandService.GetOrderUnitsAsync(
                                      acc.ClientId,
                                      acc.ClientSecret);

                    var parsed = JsonSerializer.Deserialize<RootOrderUnits>(json,
                                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (parsed?.data != null)
                        allUnits.AddRange(parsed.data);

                    // ✅ use ILogger (recommended)
                    _log.LogInformation("✅ {Store}: Order‑units pulled", acc.ClientId);

                    // or, if you really need Console:
                    // Console.WriteLine($"✅ {acc.ClientId}: Order‑units pulled");
                }
                catch (Exception ex)
                {
                    _log.LogError(ex,
                        "❌ {Store}: Order‑units sync failed", acc.ClientId);

                    // or: Console.WriteLine($"❌ {acc.ClientId}: Order‑units sync failed – {ex.Message}");
                }
            }

            return JsonSerializer.Serialize(new RootOrderUnits { data = allUnits });
        }



    }
}


