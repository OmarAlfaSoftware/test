using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

    [ApiController]
    [Route("api/odoo/orders")]
    public class OdooOrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OdooOrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Get all orders
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        /// <summary>
        /// Get an order by order number
        /// </summary>
        [HttpGet("{orderNumber}")]
        public async Task<IActionResult> GetOrderByNumber(string orderNumber)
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

        /// <summary>
        /// Create a new order
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDTO order)
        {
            if (order == null)
                return BadRequest("Invalid order payload");

            try
            {
                var id = await _orderService.CreateOrderAsync(order);
                return Ok(new { OrderId = id });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating order: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing order
        /// </summary>
        [HttpPut("update/{orderNumber}")]
        public async Task<IActionResult> UpdateOrder(string orderNumber, [FromBody] OrderDTO order)
        {
            if (order == null || order.OrderNumber != orderNumber)
                return BadRequest("Order number mismatch");

            try
            {
                var success = await _orderService.UpdateOrderAsync(order);
                return success ? Ok("Order updated") : NotFound("Order not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating order: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete an order
        /// </summary>
        [HttpDelete("delete/{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            try
            {
                var deleted = await _orderService.DeleteOrderAsync(orderId);
                return deleted ? Ok("Order deleted") : NotFound("Order not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting order: {ex.Message}");
            }
        }

        /// <summary>
        /// Get orders by marketplace ID
        /// </summary>
        [HttpGet("marketplace/{marketplaceId}")]
        public async Task<IActionResult> GetOrdersByMarketplaceId(int marketplaceId)
        {
            var orders = await _orderService.GetOrdersByMarketplaceIdAsync(marketplaceId);
            return Ok(orders);
        }

        /// <summary>
        /// Get all order numbers
        /// </summary>
        [HttpGet("order-numbers")]
        public IActionResult GetAllOrderNumbers()
        {
            var numbers = _orderService.GetAllOrderNumbers();
            return Ok(numbers);
        }
    }
