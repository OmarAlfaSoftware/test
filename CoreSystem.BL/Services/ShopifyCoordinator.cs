using CoreSystem.BL.Repositories;
using CoreSystem.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services
{
    public class ShopifyCoordinator
    {
        private readonly ShopifyAccountRepository _accountsRepo;
        private readonly ShopifyService _shopify;   // store‑agnostic
        private readonly ILogger<ShopifyCoordinator> _log;
        //private readonly DbContext _dbContext; // Assuming you have a DbContext for EF Core
        public ShopifyCoordinator(ShopifyAccountRepository repo,
                                  ShopifyService shopify,
                                  ILogger<ShopifyCoordinator> log
                                  )
        {
            _accountsRepo = repo;
            _shopify = shopify;
            _log = log;
            //_dbContext = dbContext;
        }

        /* ------------------------------------------------------------------
           PRODUCTS
        ------------------------------------------------------------------*/
        public async Task<(List<ShopifyProductDto> Products, List<string> Vendors)>
            GetAllProductsAsync(int pageLimit = 250)
        {
            var products = new List<ShopifyProductDto>();
            var vendors = new HashSet<string>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    var (storeProducts, storeVendors) =
                        await _shopify.GetAllProductsAsync(acc, pageLimit);

                    products.AddRange(storeProducts);
                    foreach (var v in storeVendors) vendors.Add(v);

                    _log.LogInformation("✅  {Store}: {Count} products pulled",
                                        acc.StoreName, storeProducts.Count);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: product sync failed", acc.StoreName);
                }
            }

            return (products, vendors.ToList());
        }

        /* ------------------------------------------------------------------
           ORDERS
        ------------------------------------------------------------------*/
        public async Task<List<shopfiyOrderDto>> GetAllOrdersAsync(int pageLimit = 250)
        {
            var orders = new List<shopfiyOrderDto>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    var storeOrders = await _shopify.GetAllOrdersAsync(acc, pageLimit);
                    orders.AddRange(storeOrders);

                    _log.LogInformation("✅  {Store}: {Count} orders pulled",
                                        acc.StoreName, storeOrders.Count);
                }
                 catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: order sync failed", acc.StoreName);
                }
            }

            return orders;
        }

        public int GetCombinedOrderStatus(shopfiyOrderDto so)
        {
            if (so == null)
                return ConvertStateToInt("other");

            // If the order was cancelled in Shopify
            if (so.CancelledAt != null)
                return ConvertStateToInt("cancel");

            var status = so.FinancialStatus?.ToLowerInvariant();

            return status switch
            {
                "refunded" => ConvertStateToInt("refunded"),
                "paid" => ConvertStateToInt("paid"),
                "pending" or "payment_pending" => ConvertStateToInt("payment_pending"),
                _ => ConvertStateToInt("other")
            };
        }

        public string GetCombinedOrderStatusName(shopfiyOrderDto so)
        {
            if (so == null)
                return "other";

            // If the order was cancelled in Shopify
            if (so.CancelledAt != null)
                return "cancel";

            var status = so.FinancialStatus?.ToLowerInvariant();

            return status switch
            {
                "refunded" => "refunded",
                "paid" => "paid",
                "pending" or "payment_pending" => "payment_pending",
                _ => "other"
            };
        }


        public enum ShopifyOrderState
        {
            Other = 0,
            PaymentPending = 1,
            Paid = 2,
            Cancelled = 3,
            Refunded = 4
        }
        public int ConvertStateToInt(string state)
        {
            if (string.IsNullOrWhiteSpace(state))
                return (int)ShopifyOrderState.Other;

            return state.ToLower() switch
            {
                "pending" or "payment_pending" => (int)ShopifyOrderState.PaymentPending,
                "paid" => (int)ShopifyOrderState.Paid,
                "cancel" or "cancelled" => (int)ShopifyOrderState.Cancelled,
                "refunded" => (int)ShopifyOrderState.Refunded,
                _ => (int)ShopifyOrderState.Other
            };
        }


        /* ------------------------------------------------------------------
           CUSTOMERS
        ------------------------------------------------------------------*/
        public async Task<List<ShopfiyCustomer>> GetAllCustomersAsync(int pageLimit = 250)
        {
            var customers = new List<ShopfiyCustomer>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    using var client = new HttpClient();
                    _shopify.ConfigureHttpForNewClient(client, acc);
                    var storeCustomers = await _shopify.GetAllCustomersAsync(acc, pageLimit);
                    customers.AddRange(storeCustomers);

                    _log.LogInformation("✅  {Store}: {Count} customers pulled",
                                        acc.StoreName, storeCustomers.Count);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: customer sync failed", acc.StoreName);
                }
            }

            return customers;
        }

        public async Task FetchAndSaveDefaultLocationForAccountsAsync()
        {
            // Get all Shopify accounts from your database
            var accounts = await _accountsRepo.GetAllAsync();

            foreach (var account in accounts)
            {
                try
                {
                    // Fetch the default location for this account
                    var defaultLocation = await _shopify.GetDefaultLocationAsync(account);

                    // Save the default location ID in the database
                    await SaveDefaultLocationIdToDbAsync(account, defaultLocation);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error while processing store {account.StoreName}: {ex.Message}");
                }
            }
        }
        public async Task SaveDefaultLocationIdToDbAsync(ShopifyAccountDTO account, ShopifyLocation defaultLocation)
        {
            // Assuming _dbContext is your EF Core DbContext
            var existingAccount = await _accountsRepo.GetByIdAsync(account.Id);

            if (existingAccount != null && defaultLocation != null)
            {
                // Update the LocationId with the default location
                await _accountsRepo.UpdateAsync(account);
                Console.WriteLine($"Default location ID {defaultLocation.Id} saved for store {account.StoreName}");
            }
        }



        /* ------------------------------------------------------------------
           COLLECTION TITLES (example of simple concat)
        ------------------------------------------------------------------*/
        public async Task<List<string>> GetAllCollectionsAsync()
        {
            var allTitles = new HashSet<string>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    var titles = await _shopify.FetchShopifyCollectionsAsync(acc);
                    foreach (var t in titles) allTitles.Add(t);

                    _log.LogInformation("✅  {Store}: {Count} collections pulled",
                                        acc.StoreName, titles.Count);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: collection sync failed", acc.StoreName);
                }
            }

            return allTitles.ToList();
        }

        /* ------------------------------------------------------------------
           CREATE / UPDATE helpers – return results per‑store
        ------------------------------------------------------------------*/

        public async Task<Dictionary<string, bool>> CreateProductInEveryStoreAsync(ShopifyProductDto dto)
        {
            var result = new Dictionary<string, bool>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    var ok = await _shopify.CreateProductAsync(acc, dto);
                    result[acc.StoreName] = ok;
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: create product failed", acc.StoreName);
                    result[acc.StoreName] = false;
                }
            }
            return result;
        }

        public async Task<Dictionary<string, bool>> UpdateProductInEveryStoreAsync(long shopifyId,
                                                                                   ProductDTO dto)
        {
            var result = new Dictionary<string, bool>();

            foreach (var acc in await _accountsRepo.GetAllAsync())
            {
                try
                {
                    var (ok, _, _) = await _shopify.UpdateShopifyProductAsync(acc, shopifyId, dto);
                    result[acc.StoreName] = ok;
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "❌  {Store}: update product failed", acc.StoreName);
                    result[acc.StoreName] = false;
                }
            }
            return result;
        }

        //private int ConvertShopifyStatusToInternal(string financialStatus, string fulfillmentStatus)
        //{
        //    // Handle payment statuses
        //    switch (financialStatus)
        //    {
        //        case "Paid":
        //            return ConvertStateToInt("paid");  // Map to internal "paid" status
        //        case "Pending":
        //        case "Authorization":
        //            return ConvertStateToInt("payment_pending"); // Map to "payment_pending"
        //        case "Refunded":
        //            return ConvertStateToInt("refunded");  // Map to "refunded"
        //        case "Voided":
        //            return ConvertStateToInt("cancel"); // Map to "cancel" if voided
        //        default:
        //            return ConvertStateToInt("payment_pending"); // Default to pending if unknown
        //    }

        //    // Handle fulfillment statuses
        //    if (fulfillmentStatus == "Unfulfilled")
        //    {
        //        return ConvertStateToInt("unfulfilled"); // Unfulfilled orders
        //    }

        //    if (fulfillmentStatus == "Partially Fulfilled")
        //    {
        //        return ConvertStateToInt("attention_incomplete"); // Handle partially fulfilled as Attention Incomplete
        //    }

        //    if (fulfillmentStatus == "Fulfilled")
        //    {
        //        return ConvertStateToInt("fulfilled");  // Fully fulfilled orders
        //    }

        //    // Handle specific cases like Canceled, Warning, Archived, etc.
        //    if (financialStatus == "Cancelled" || fulfillmentStatus == "Cancelled")
        //    {
        //        return ConvertStateToInt("cancel");  // Canceled orders
        //    }

        //    if (financialStatus == "Payment Pending")
        //    {
        //        return ConvertStateToInt("payment_pending"); // Payment pending orders
        //    }

        //    if (fulfillmentStatus == "Warning" || fulfillmentStatus == "Attention Incomplete")
        //    {
        //        return ConvertStateToInt("attention_incomplete");  // Handle warnings or incomplete orders
        //    }

        //    return ConvertStateToInt("unfulfilled"); // Default to unfulfilled if no match
        //}

        /* Similar wrappers can be added for CreateCustomer / UpdateCustomer / DeleteCustomer */
    }
}
