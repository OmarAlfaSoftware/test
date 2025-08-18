using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly OrderPositionService _orderPositionService;

        public OrderController(OrderService orderService, OrderPositionService orderPositionService)
        {
            _orderService = orderService;
            _orderPositionService = orderPositionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = (await _orderService.GetAllOrdersAsync()).ToList();
            return Ok(orders);
        }

        [HttpGet("{orderNumber}")]
        public async Task<IActionResult> GetByNumber(string orderNumber)
        {
            try
            {
                var order = await _orderService.GetOrderByNumberAsync(orderNumber);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("Search")]
        public async Task<IActionResult> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            var Data = await _orderService.Search(page, pagesize, searchterm, OrderBy);
            return Ok(Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDTO order)
        {
            if (order == null)
                return BadRequest("Invalid order payload");

            try
            {
                var id = await _orderService.CreateOrderAsync(order);
                return Ok(new { OrderId = id });
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] OrderDTO order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.OrderNumber))
                return BadRequest("Invalid order payload");

            try
            {
                var updated = await _orderService.UpdateOrderAsync(order);
                return updated ? Ok("Order updated") : NotFound("Order not found");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _orderService.DeleteOrderAsync(id);
                return deleted ? Ok("Order deleted") : NotFound("Order not found");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("composite")]
        public async Task<IActionResult> CreateComposite([FromBody] OrderInsertDto dto)
        {
            if (dto == null || dto.Order == null || dto.Positions == null)
                return BadRequest("Invalid composite order payload");

            try
            {
                var orderId = await _orderService.CreateOrderAsync(dto.Order);

                foreach (var pos in dto.Positions)
                {
                    pos.OrderId = orderId;
                    await _orderPositionService.CreateAsync(pos);
                }

                return Ok(new { OrderId = orderId });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Composite order creation failed: {ex.Message}");
            }
        }

        [HttpGet("marketplace/{marketplaceId}")]
        public async Task<IActionResult> GetByMarketplace(int marketplaceId)
        {
            var orders = (await _orderService.GetOrdersByMarketplaceIdAsync(marketplaceId)).ToList();
            return Ok(orders);
        }

        [HttpGet("numbers")]
        public async Task<IActionResult> GetAllOrderNumbers()
        {
            var numbers = (await _orderService.GetAllOrderNumbers()).ToList();
            return Ok(numbers);
        }

        [HttpPost("odoo-sync")]
        public async Task<IActionResult> SyncFromOdoo()
        {
            try
            {
                var odooOrders = await _orderService.SyncOrdersFromOdooAsync();
                return Ok(odooOrders);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Odoo sync failed: {ex.Message}");
            }
        }

        [HttpPost("odoo-create")]
        public async Task<IActionResult> CreateInOdoo([FromBody] OrderDTO order)
        {
            try
            {
                var odooId = await _orderService.CreateOrderInOdooAsync(order);
                return Ok(new { OdooId = odooId });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Failed to create order in Odoo: {ex.Message}");
            }
        }

        [HttpPut("odoo-update/{odooId}")]
        public async Task<IActionResult> UpdateInOdoo(int odooId, [FromBody] OrderDTO order)
        {
            try
            {
                var success = await _orderService.UpdateOrderInOdooAsync(odooId, order);
                return success ? Ok("Order updated in Odoo") : StatusCode(500, "Update failed in Odoo");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Odoo update failed: {ex.Message}");
            }
        }

        [HttpDelete("odoo-delete/{odooId}")]
        public async Task<IActionResult> DeleteInOdoo(int odooId)
        {
            try
            {
                var success = await _orderService.DeleteOrderInOdooAsync(odooId);
                return success ? Ok("Order deleted in Odoo") : StatusCode(500, "Delete failed in Odoo");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Odoo deletion failed: {ex.Message}");
            }
        }
    }
}
