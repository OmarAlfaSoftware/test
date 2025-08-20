using CoreSystem.BL.Repositories;
using CoreSystem.DAL.Context.Context;
using CoreSystem.Shared.enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CoreSystem.BL.Services.Odoo
{
    public class OrdersServices
    {
        private readonly OdooService _OdooServices;
        private readonly OrderService _OrderServices;
        private readonly OrderPositionService _OrderPositionServices;
        private readonly MarketplaceTypeService _MarketplacesServices;
        private readonly ProductService _ProductServices;
        private readonly CustomerService _CustomerServices;
        private readonly IConfiguration _config;
        private readonly OdooAccountsRepository _odooAccountsRepository;


        public OrdersServices(OdooService odooServices, OrderService orderServices, OdooAccountsRepository odooAccountsRepository, IConfiguration config, OrderPositionService orderPositionServices, MarketplaceTypeService marketplacesServices, ProductService productServices, CustomerService customerServices)
        {
            _OdooServices = odooServices;
            _OrderServices = orderServices;
            _OrderPositionServices = orderPositionServices;
            _MarketplacesServices = marketplacesServices;
            _ProductServices = productServices;
            _CustomerServices = customerServices;
            _config = config;
            _odooAccountsRepository = odooAccountsRepository;
        }
        public async Task<bool> SyncDatabaseOrdersToOdooAsync()
        {
            licenseServices.LoadConfiguration(_config);
            var validLicense = licenseServices.pruefeProductKey(
                _config["WawiHost:LicenseKey"],
                _config["WawiHost:Email"]
            );
            if (!validLicense)
            {
                return false;
            }
            var odooAccount = (await _odooAccountsRepository.GetAllAsync()).FirstOrDefault();
            try
            {
                if (odooAccount == null)
                {
                    return false;
                }
                else
                {
                    await _OdooServices.EnsureConfiguredAsync();
                    var unsyncedOrders = await _OrderServices.GetOrdersWithoutOdooIdAsync(); // you should implement this method

                    foreach (var localOrder in unsyncedOrders)
                    {
                        var positions = await _OrderPositionServices.GetByOrderIdAsync(localOrder.Id); // you should implement this method
                        var marketplace = await _MarketplacesServices.GetByIdAsync(localOrder.kMarketplaceId ?? 0);
                        //localOrder.OrderStatusName = Enum.GetName(typeof(OrderStatus), localOrder.OrderStatus);
                        var odooId = await CreateOdooOrderAsync(localOrder, positions, $"MediaMarket");
                        Console.WriteLine(odooId != null
                            ? $"✅ Order {localOrder.OrderNumber} synced to Odoo with Odoo ID {odooId}"
                            : $"❌ Failed to sync order {localOrder.OrderNumber} to Odoo");

                        if (odooId is > 0)
                        {
                            await _OrderServices.UpdateOrderStatusAndOdooIdAsync(localOrder.OrderNumber, MediaMarktOrderMessageStatus.SentToOdoo, (int)odooId); // update the local order with the new OdooId
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error syncing orders to Odoo: {ex.Message}");
                return false;
            }
        }


        public async Task<int?> CreateOdooOrderAsync(OrderDTO order, List<OrderPositionDTO> lineItems, string PaymentMethod)
        {
            await _OdooServices.EnsureConfiguredAsync();
            if (!await _OdooServices.AuthenticateAsync())
                return null;

            // 1) Check if an order with the same name already exists in Odoo
            var searchResult = await _OdooServices.CallMethodAsync(
                "sale.order",
                "search_read",
                new object[] { new object[] { new object[] { "name", "=", order.OrderNumber } } },
                new { fields = new[] { "id", "state" } }
            );
            var customer = await _CustomerServices.GetCustomerById(order.CustomerId);

            int? existingOrderId = null;

            if (searchResult.HasValue && searchResult.Value.ValueKind == JsonValueKind.Array)
            {
                var array = searchResult.Value;
                if (array.GetArrayLength() > 0)
                {
                    existingOrderId = array[0].GetProperty("id").GetInt32();
                    var status = order.OrderStatusName;

                    //var invoiceLineTasks = lineItems.Select(async x =>
                    //{
                    //    Console.WriteLine($"🔍 Looking up variant for ID: {x.VariantId}");
                    //    var variant = await _db.FindVariantAsync(x.VariantId);
                    //    if (variant == null || variant.OdooId == null)
                    //    {
                    //        Console.WriteLine($"⚠️ Variant with ID {x.VariantId} not found. Skipping.");
                    //        return null;
                    //    }

                    //    return new InvoiceLineDto
                    //    {
                    //        Description = "Order Line",
                    //        Quantity = x.Quantity,
                    //        UnitPrice = (decimal)x.PriceWithTax,
                    //        AccountId = 1,
                    //        ProductId = variant.OdooId.Value
                    //    };
                    //});

                    //var resolvedLines = await Task.WhenAll(invoiceLineTasks);
                    //var invoiceLinesExist = resolvedLines.Where(x => x != null).Cast<InvoiceLineDto>().ToList();

                    var invoiceLinesExist = new List<InvoiceLineDto>();

                    foreach (var x in lineItems)
                    {
                        Console.WriteLine($"🔍 Looking up variant for ID: {x.VariantId}");

                        // Perform the database query one by one sequentially
                        var variant = await _ProductServices.FindVariantAsync(x.VariantId);

                        if (variant == null || variant.OdooId == null)
                        {
                            Console.WriteLine($"⚠️ Variant with ID {x.VariantId} not found. Skipping.");
                            continue;  // Skip to next item in lineItems
                        }

                        // Add the successfully created invoice line to the list
                        invoiceLinesExist.Add(new InvoiceLineDto
                        {
                            Description = "Order Line",
                            Quantity = x.Quantity,
                            UnitPrice = (decimal)x.NetPrice,
                            AccountId = 1,
                            ProductId = variant.OdooId.Value
                        });
                    }


                    //if (invoiceLinesExist.Any())
                    //{
                    //    await HandleOrderStatusChange(existingOrderId.Value, status, _odoo, customer.OdooId, invoiceLinesExist, PaymentMethod);

                    //}

                    return existingOrderId;
                }
            }


            // 2) Create order because it does not exist yet

            var orderFields = new Dictionary<string, object>
            {
                ["partner_id"] = order.Address.OdooId,
                //["partner_shipping_id"] = order.OdooId,
                ["date_order"] = order.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ["name"] = order.OrderNumber,
                ["payment_term_id"] = order.PaymentMethodId,
                ["state"] = "draft",  // Default to 'quotations'
                ["order_line"] = new object[0] // No lines yet
            };

            var orderId = await _OdooServices.CreateRecordAsync("sale.order", orderFields);
            if (orderId == null || orderId.Value == 0)
                return null;
            List<InvoiceLineDto> invoiceLines = new List<InvoiceLineDto>();
            // 3) Create order lines
            foreach (var line in lineItems)
            {
                var odooProduct = await _ProductServices.FindVariantAsync(line.VariantId);
                if (odooProduct is null || odooProduct.OdooId == null || odooProduct.OdooId == 0)
                {
                    Console.WriteLine($"❌ Could not find Odoo product ID for local ProductId {line.VariantId}");
                    continue;
                }

                var lineFields = new Dictionary<string, object>
                {
                    ["order_id"] = orderId.Value,
                    ["product_id"] = odooProduct.OdooId,
                    ["product_uom_qty"] = line.Quantity,
                    ["price_unit"] = line.NetPrice,
                    ["sequence"] = int.Parse(line.LineItemNumber)
                };

                invoiceLines.Add(new InvoiceLineDto
                {
                    Description = "Order Line",
                    Quantity = line.Quantity,
                    UnitPrice = (decimal)line.NetPrice,
                    AccountId = 1, // Use dynamic if needed
                    ProductId = odooProduct.OdooId.Value
                });
                var lineId = await _OdooServices.CreateRecordAsync("sale.order.line", lineFields);
                if (lineId == null || lineId.Value == 0)
                    Console.WriteLine($"❌ Failed to create order line for product {line.VariantId}");
            }

            // 4) Update order status based on the order's status
            //await HandleOrderStatusChange(orderId.Value, order.OrderStatusName, _odoo, customer.OdooId, invoiceLines, PaymentMethod);

            return orderId.Value;
        }


        public async Task HandleOrderStatusChange(int orderId, string orderStatusName, int customerId, List<InvoiceLineDto> orderLines, string PaymentMethod)
        {
            await _OdooServices.EnsureConfiguredAsync();
            switch (orderStatusName)
            {

                case "draft":
                    await _OdooServices.UpdateRecordAsync("sale.order", orderId, new { state = "draft" });
                    break;

                case "payment_pending":
                    await _OdooServices.UpdateRecordAsync("sale.order", orderId, new { state = "sale" });
                    break;

                //case "paid":
                //    await _odooService.MarkInvoiceAsPaid(orderId, customerId, orderLines, PaymentMethod);
                //    break;

                case "cancel":
                    await _OdooServices.UpdateRecordAsync("sale.order", orderId, new { state = "cancel" });
                    break;

                case "refunded":
                    await _OdooServices.UpdateRecordAsync("sale.order", orderId, new { state = "refunded" });
                    break;

                default:
                    break;
            }
        }







        public async Task ExportAllOrdersToOdooAsync()
        {

            await _OdooServices.EnsureConfiguredAsync();
            if (!await _OdooServices.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            // Load all orders and related lines
            var orders = await _OrderServices.GetAllOrdersAsync();

            foreach (var order in orders)
            {
                try
                {
                    // 1. Create sale.order
                    var saleOrderVals = new Dictionary<string, object>
                    {
                        { "partner_id", order.CustomerId }, // Must be existing Odoo customer ID
                        { "client_order_ref", order.OrderNumber },
                        { "date_order", order.CreationTime.ToString("yyyy-MM-dd HH:mm:ss") },
                    };

                    var orderId = await _OdooServices.CreateRecordAsync("sale.order", saleOrderVals);

                    // 2. Create sale.order.line items
                    foreach (var line in order.Positions)
                    {
                        var orderLineVals = new Dictionary<string, object>
                        {
                            { "order_id", orderId },
                            { "product_id", line.VariantId }, // existing Odoo product
                            { "product_uom_qty", line.Quantity },
                            { "price_unit", line.NetPrice },
                        };

                        await _OdooServices.CreateRecordAsync("sale.order.line", orderLineVals);
                    }

                    Console.WriteLine($"✅ Order {order.OrderNumber} exported to Odoo");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to export order {order.OrderNumber}: {ex.Message}");
                }
            }
        }
    }
}
