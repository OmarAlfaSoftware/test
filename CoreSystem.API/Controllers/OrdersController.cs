using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = (await _orderService.GetAllOrdersAsync()).ToList();
            return Ok(orders);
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid order data");

            try
            {
                var id = await _orderService.CreateOrderAsync(dto);
                return Ok(new { OrderId = id });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] OrderDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.OrderNumber))
                return BadRequest("Invalid order data");

            try
            {
                var updated = await _orderService.UpdateOrderAsync(dto);
                return updated ? Ok("Order updated") : StatusCode(500, "Update failed");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> Delete(int orderId)
        {
            try
            {
                var deleted = await _orderService.DeleteOrderAsync(orderId);
                return deleted ? Ok("Order deleted") : NotFound("Order not found");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("odoo/sync")]
        public async Task<IActionResult> SyncFromOdoo()
        {
            try
            {
                var orders = await _orderService.SyncOrdersFromOdooAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Odoo sync failed: {ex.Message}");
            }
        }

        [HttpPost("odoo/create")]
        public async Task<IActionResult> CreateInOdoo([FromBody] OrderDTO dto)
        {
            try
            {
                var odooId = await _orderService.CreateOrderInOdooAsync(dto);
                return Ok(new { OdooId = odooId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Odoo creation failed: {ex.Message}");
            }
        }

        [HttpPut("odoo/update/{odooId}")]
        public async Task<IActionResult> UpdateInOdoo(int odooId, [FromBody] OrderDTO dto)
        {
            try
            {
                var result = await _orderService.UpdateOrderInOdooAsync(odooId, dto);
                return result ? Ok("Odoo order updated") : StatusCode(500, "Update failed");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Odoo update failed: {ex.Message}");
            }
        }

        [HttpDelete("odoo/delete/{odooId}")]
        public async Task<IActionResult> DeleteInOdoo(int odooId)
        {
            try
            {
                var result = await _orderService.DeleteOrderInOdooAsync(odooId);
                return result ? Ok("Odoo order deleted") : StatusCode(500, "Delete failed");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Odoo delete failed: {ex.Message}");
            }
        }
    }
}
