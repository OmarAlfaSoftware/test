using CoreSystem.BL.Services;
using CoreSystem.Shared.enums;
using CoreSystem.Shared.MarketplacesDtos;
using Microsoft.AspNetCore.Mvc;

namespace CoreSystem.API.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly OttoServices ottoServices;
        private readonly MarketplacesServices marketplacesServices;
        private readonly OrderService _orderService;
        private readonly OdooService _odooService;
        private readonly MediaMarktService mediaMarktService;

        public TestController(OttoServices ottoServices, MarketplacesServices marketplacesServices,OrderService orderService , OdooService odooService, MediaMarktService mediaMarktService)
        {
            this.ottoServices = ottoServices;
            this.marketplacesServices = marketplacesServices;
            this._orderService = orderService;
            this._odooService = odooService;
            this.mediaMarktService = mediaMarktService;
        }
        [HttpGet("test")]
        public async Task<IActionResult> GetOttoData()
        {
            try
            {
                var result = await mediaMarktService.ProcessOrderResponsesAsync();
                if (result.IsSuccess)
                {
                    return Ok("Order responses processed successfully.");
                }
                else
                {
                    return BadRequest($"Error processing orders: {result.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("test1")]
        public async Task<IActionResult> OrdersTest()
        {
            //var orders = await _orderService.GetOdooIdsForOrdersByStatusAsync(MediaMarktOrderMessageStatus.SentToOdoo);
            //await _odooService.EnsureConfiguredAsync();
            //if (orders != null && orders.Count != 0)  // Fixing the logic here to check correctly
            //{
            //    await _odooService.AuthenticateAsync(); // Ensure authentication is done before fetching orders
            //    // Ensure you're passing List<int> to the method
            //    var odooOrders = await _odooService.GetOrdersByNumberAsync(orders);
            //    //var odooConfirmedOrders = await _odooService.GetConfirmedOrdersAsync(odooIds);
            //    //var odooInvoiceOrders = await _odooService.GetOrdersWithInvoicesAsync(odooIds);
            //    // Return results
            //    return Ok(new { Orders = orders, OdooIds = odooOrders });
            //}

            //// In case no orders are found
            //return BadRequest("No orders found.");
            await _odooService.EnsureConfiguredAsync(); // Ensure Odoo is configured before calling the service
            var invoiceIds = new[] { 1 }; // Example invoice IDs
            var pdfMap = await _odooService.GetInvoicesBase64Async(invoiceIds);

            foreach (var entry in pdfMap)
            {
                Console.WriteLine($"Invoice ID {entry.Key}: Base64 Content (first 100 chars) {entry.Value.Substring(0, 100)}...");
            }
            return Ok("Invoices fetched successfully. Check console for details.");
        }
    }
}
