using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OdooIntegrationMiddleware.Api
{
    [ApiController]
    [Route("api/shopify/webhook")]
    public class ShopifyWebhookController : ControllerBase
    {
        private readonly OdooShopifyService _odoo; // your Odoo connector
        private readonly ProductService _repo; // your DB repo
        private readonly IConfiguration _config; // for secrets
        private readonly CustomerService _customerService;
        private readonly OrderService _orderService;
        private readonly OrderPositionService _orderPositionService;

        public ShopifyWebhookController(OdooShopifyService odoo, ProductService repo, IConfiguration config, OrderPositionService orderPositionService, CustomerService customerService, OrderService orderService)
        {
            _odoo = odoo;
            _repo = repo;
            _config = config;
            _customerService = customerService;
            _orderService = orderService;
            _orderPositionService = orderPositionService;
        }

        [HttpPost("product-update")]
        public async Task<IActionResult> ProductUpdate()
        {
            // 1️⃣ Read raw body & verify HMAC
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
            var secret = _config["ShopifyWebhookSecret"];
            if (!VerifyWebhook(body, hmacHeader, secret))
            {
                return Unauthorized("Invalid HMAC");
            }

            // 2️⃣ Parse
            var product = JsonConvert.DeserializeObject<ShopifyProductDto>(body);
            var localProduct = await _repo.GetProductDataBySKU(product.Id.ToString());
            // 3️⃣ Update Odoo
            var odooProduct = await _odoo.SearchProductByShopifyIdAsync(product.Id);
            if (odooProduct != null)
            {
                await _odoo.UpdateRecordAsync(
                    "product.product",
                    odooProduct.OdooId ?? 0,
                    new
                    {
                        name = product.Title,
                        list_price = double.TryParse(product.Variants.FirstOrDefault()?.Price, out var p) ? p : 0.00,
                        barcode = product.Variants.FirstOrDefault()?.Sku ?? ""
                    });
            }

            // 4️⃣ Update local DB

            if (localProduct != null)
            {
                localProduct.Name = product.Title;
                var priceStr = product.Variants.FirstOrDefault()?.Price;
                localProduct.NetPrice = string.IsNullOrWhiteSpace(priceStr) ? 0.00 : double.Parse(priceStr);
                await _repo.UpdateProductWithDetailsAsync(localProduct);
            }

            return Ok();
        }

        //[HttpPost("product-delete")]
        //public async Task<IActionResult> ProductDelete()
        //{
        //    var body = await new StreamReader(Request.Body).ReadToEndAsync();
        //    var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
        //    var secret = _config["ShopifyWebhookSecret"];
        //    if (!VerifyWebhook(body, hmacHeader, secret))
        //    {
        //        return Unauthorized("Invalid HMAC");
        //    }

        //    var deletedProduct = JsonConvert.DeserializeObject<ShopifyProductDeletedDto>(body);

        //    // ✅ Find local product by Shopify ID
        //    var localProduct = await _repo.GetByShopifyIdAsync(deletedProduct.Id);
        //    if (localProduct != null)
        //    {
        //        // ✅ Call your existing delete API for full cleanup
        //        using var client = new HttpClient();
        //        var apiUrl = $"{Request.Scheme}://{Request.Host}/api/odooProduct/deleteWithDetails/{localProduct.ProductId}";
        //        var response = await client.DeleteAsync(apiUrl);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var content = await response.Content.ReadAsStringAsync();
        //            return StatusCode((int)response.StatusCode, $"Failed to delete product: {content}");
        //        }
        //    }

        //    return Ok();
        //}


        [HttpPost("customer-update")]
        public async Task<IActionResult> CustomerUpdate()
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
            var secret = _config["ShopifyWebhookSecret"];
            if (!VerifyWebhook(body, hmacHeader, secret))
                return Unauthorized("Invalid HMAC");

            // ✅ Use System.Text.Json with case-insensitive for safety
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var shopifyCustomer = System.Text.Json.JsonSerializer.Deserialize<ShopfiyCustomer>(body, options);

            if (shopifyCustomer == null || shopifyCustomer.Id == 0)
                return BadRequest("Invalid Shopify customer payload.");

            var localCustomer = await _customerService.GetCustomerByNumber(shopifyCustomer.Id.ToString());
            var fullName = $"{shopifyCustomer.FirstName} {shopifyCustomer.LastName}".Trim();

            if (localCustomer != null)
            {
                localCustomer.CustomerName = fullName;
                //localCustomer.EmailAddress = shopifyCustomer.Email;
                //localCustomer.PhoneNumber = shopifyCustomer.Phone ?? string.Empty;

                // ✅ Update in your local DB
                await _customerService.UpdateCustomerAsync(localCustomer);

                // ✅ Also update in Odoo if OdooId is set
                if (localCustomer.OdooId > 0)
                {
                    var reasult = await _odoo.CallMethodAsync(
                            "res.partner",
                            "write",
                            new object[]
                            {
                                new int[] { localCustomer.OdooId },
                                new Dictionary<string, object>
                                {
                                    ["name"] = localCustomer.CustomerName,
                                    //["email"] = localCustomer.EmailAddress,
                                    //["phone"] = localCustomer.PhoneNumber
                                }
                            },
                            new { });

                }
            }

            return Ok();
        }


        [HttpPost("customer-delete")]
        public async Task<IActionResult> CustomerDelete()
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
            var secret = _config["ShopifyWebhookSecret"];
            if (!VerifyWebhook(body, hmacHeader, secret))
                return Unauthorized("Invalid HMAC");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var shopifyCustomer = System.Text.Json.JsonSerializer.Deserialize<ShopfiyCustomer>(body, options);

            if (shopifyCustomer == null || shopifyCustomer.Id == 0)
                return BadRequest("Invalid Shopify customer payload.");

            var localCustomer = await _customerService.GetCustomerByNumber(shopifyCustomer.Id.ToString());

            if (localCustomer != null)
            {
                // ✅ 1) Delete in Odoo if it exists there
                if (localCustomer.OdooId > 0)
                {
                    await _odoo.CallMethodAsync(
                        "res.partner",
                        "unlink",
                        new object[] { new object[] { localCustomer.OdooId } },
                        new { });
                }

                localCustomer.OdooId = 0;
                // ✅ 2) Delete in your local DB via your API
                using var client = new HttpClient();
                var apiUrl = $"{Request.Scheme}://{Request.Host}/api/customers/{localCustomer.CustomerId}";
                var response = await client.DeleteAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, $"Failed to delete customer: {content}");
                }
            }

            return Ok();
        }


        [HttpPost("order-update")]
        public async Task<IActionResult> OrderUpdate()
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
            var secret = _config["ShopifyWebhookSecret"];
            if (!VerifyWebhook(body, hmacHeader, secret))
                return Unauthorized("Invalid HMAC");

            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var shopifyOrder = System.Text.Json.JsonSerializer.Deserialize<shopfiyOrderDto>(body, options);


            if (shopifyOrder?.Id == 0)
            {
                return BadRequest("Invalid Shopify payload");
            }


            // Find local order by Shopify order number
            var localOrder = await _orderService.GetOrderByNumberAsync(shopifyOrder.Name);

            if (localOrder != null)
            {
                localOrder.OrderStatus = ConvertStateToInt(shopifyOrder.FinancialStatus);
                localOrder.MarketplaceOrderNumber = localOrder.OrderNumber;
                localOrder.kMarketplaceAccountId  = 1;
                await _orderService.UpdateOrderAsync(localOrder);

                // ✅ 2) Replace positions in DB
                await _orderPositionService.DeleteByOrderId(localOrder.Id);
                var (_, newPositions) = await MapShopifyOrderToInternal(shopifyOrder);
                foreach (var pos in newPositions)
                {
                    if (pos.FulfillableQuantity == 0)
                    {
                        pos.OrderId = localOrder.Id;
                        await _orderPositionService.CreateAsync(pos);
                    }
                }


                if (localOrder.OdooId > 0)
                {
                    await _odoo.UpdateRecordAsync(
                        "sale.order",
                        localOrder.OdooId,
                        new
                        {
                            state = shopifyOrder.FinancialStatus
                        });


                    var lineIdsElement = await _odoo.CallMethodAsync(
                        "sale.order.line",
                        "search_read",
                        new object[]
                        {
                            new object[]
                            {
                                new object[] { "order_id", "=", localOrder.OdooId }
                            }
                        },
                        new { fields = new[] { "id", "product_id" } }
                    );

                    var currentLines = new Dictionary<int, int>();
                    if (lineIdsElement.HasValue && lineIdsElement.Value.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in lineIdsElement.Value.EnumerateArray())
                        {
                            var id = item.GetProperty("id").GetInt32();
                            var productId = item.GetProperty("product_id").GetArrayLength() > 0
                                ? item.GetProperty("product_id")[0].GetInt32()
                                : 0;
                            if (productId > 0)
                                currentLines[productId] = id;
                        }
                    }

                    foreach (var pos in newPositions)
                    {
                        var odooProductId = (await _repo.GetProductByIdAsync(pos.VariantId))?.OdooId ?? 0;
                        if (odooProductId == 0)
                            continue;

                        bool existsInOdoo = currentLines.TryGetValue(odooProductId, out var lineId);

                        if (pos.FulfillableQuantity > 0)
                        {
                            if (existsInOdoo)
                            {
                                await _odoo.UpdateRecordAsync("sale.order.line", lineId, new
                                {
                                    product_uom_qty = pos.Quantity,
                                    price_unit = pos.NetPrice
                                });
                            }
                            else
                            {
                                await _odoo.CreateRecordAsync("sale.order.line", new
                                {
                                    order_id = localOrder.OdooId,
                                    product_id = odooProductId,
                                    product_uom_qty = pos.Quantity,
                                    price_unit = pos.NetPrice
                                });
                            }
                        }
                        else
                        {
                            if (existsInOdoo)
                            {
                                await _odoo.CallMethodAsync(
                                    "sale.order.line",
                                    "unlink",
                                    new object[] { new[] { lineId } },
                                    new { }
                                );
                            }
                        }
                    }

                }

            }

            return Ok();
        }




        [HttpPost("order-delete")]
        public async Task<IActionResult> OrderDelete()
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();
            var hmacHeader = Request.Headers["X-Shopify-Hmac-Sha256"];
            var secret = _config["ShopifyWebhookSecret"];
            if (!VerifyWebhook(body, hmacHeader, secret))
                return Unauthorized("Invalid HMAC");

            var shopifyOrder = JsonConvert.DeserializeObject<shopfiyOrderDto>(body);
            var localOrder = await _orderService.GetOrderByNumberAsync(shopifyOrder.Name);

            if (localOrder != null)
            {

                var odooOrderElement = await _odoo.CallMethodAsync(
                    "sale.order",
                    "search_read",
                    new object[]
                    {
                        new object[]
                        {
                            new object[] { "name", "=", shopifyOrder.Name }
                        },
                        new object[] { "id", "name" },  // fields to return
                        0,  // offset
                        1   // limit
                    },
                    new { }
                );

                int odooOrderId = 0;

                if (odooOrderElement.HasValue && odooOrderElement.Value.ValueKind == JsonValueKind.Array)
                {
                    var array = odooOrderElement.Value;
                    if (array.GetArrayLength() > 0)
                    {
                        var orderObj = array[0];
                        if (orderObj.TryGetProperty("id", out var idElement))
                        {
                            odooOrderId = idElement.GetInt32();
                        }
                    }
                }
                localOrder.OdooId = odooOrderId;

                Console.WriteLine($"✅ Found Odoo order ID: {odooOrderId} for Shopify Name: {shopifyOrder.Name}");
                // ✅ 1) Delete order lines in Odoo
                if (localOrder.OdooId > 0)
                {
                    var lineIdsElement = await _odoo.CallMethodAsync(
                        "sale.order.line",
                        "search",
                        new object[]
                        {
                    new object[]
                    {
                        new object[] { "order_id", "=", localOrder.OdooId }
                    }
                        },
                        new { });

                    int[] lineIds = Array.Empty<int>();

                    if (lineIdsElement.HasValue && lineIdsElement.Value.ValueKind == JsonValueKind.Array)
                    {
                        var array = lineIdsElement.Value;
                        if (array.GetArrayLength() > 0)
                        {
                            var ids = new List<int>();
                            foreach (var item in array.EnumerateArray())
                            {
                                ids.Add(item.GetInt32());
                            }
                            lineIds = ids.ToArray();
                        }
                    }

                    if (lineIds.Length > 0)
                    {
                        await _odoo.CallMethodAsync(
                            "sale.order.line",
                            "unlink",
                            new object[] { lineIds },
                            new { });
                    }

                    // ✅ 2) Delete order in Odoo
                    await _odoo.CallMethodAsync(
                        "sale.order",
                        "unlink",
                        new object[] { new object[] { localOrder.OdooId } },
                        new { });
                }

                // ✅ 3) Delete order positions in local DB
                await _orderPositionService.DeleteByOrderId(localOrder.Id);

                // ✅ 4) Delete order in local DB via your existing API
                using var client = new HttpClient();
                var apiUrl = $"{Request.Scheme}://{Request.Host}/api/orders/{localOrder.Id}";
                var response = await client.DeleteAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, $"Failed to delete order: {content}");
                }
            }

            return Ok();
        }



        private int ConvertStateToInt(string state)
        {
            return state switch
            {
                "draft" => 0,
                "sent" => 1,
                "sale" => 2,
                "done" => 3,
                "cancel" => -1,
                _ => 0
            };
        }
        private async Task<(OrderDTO Order, List<OrderPositionDTO> Positions)> MapShopifyOrderToInternal(shopfiyOrderDto so)
        {
            var order = new OrderDTO
            {
                Id = (int)so.Id,
                OrderNumber = so.Name,
                CreationTime = so.CreatedAt,
                OrderStatus = ConvertStateToInt(so.FinancialStatus),
                CustomerId = so.Customer != null ? (int)so.Customer.Id : 2,
                PaymentMethodId = 1,
                OdooId = 0,
                kMarketplaceAccountId = 1
            };

            var positions = new List<OrderPositionDTO>();

            if (so.LineItems != null && so.LineItems.Any())
            {
                foreach (var line in so.LineItems)
                {
                    var productId = await _repo.GetProductIdBySKUAsync(line.ProductId.ToString()) ?? 0;

                    positions.Add(new OrderPositionDTO
                    {
                        VariantId = productId,
                        Quantity = line.Quantity,
                        NetPrice = double.Parse(line.Price),
                        FulfillableQuantity = line.FulfillableQuantity
                    });
                }
            }


            return (order, positions.ToList());
        }

        private bool VerifyWebhook(string body, string hmacHeader, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
            var calcHmac = Convert.ToBase64String(hash);
            return calcHmac.Equals(hmacHeader, StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
