using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/order-positions")]
    [Authorize] // Ensure this controller requires authentication
    public class OrderPositionController : ControllerBase
    {
        private readonly OrderPositionService _service;

        public OrderPositionController(OrderPositionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var positions = await _service.GetAllAsync();
            return Ok(positions);
        }

        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            var positions = await _service.GetByOrderIdAsync(orderId);
            return Ok(positions);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderPositionDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid payload");

            var result = await _service.CreateAsync(dto);
            return result > 0 ? Ok(new { OrderPositionId = result }) : StatusCode(500, "Insert failed");
        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateBatch([FromBody] List<OrderPositionDTO> dtos)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("Empty position list");

            var inserted = await _service.CreateManyAsync(dtos);
            return Ok(new { InsertedCount = inserted });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] OrderPositionDTO dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest("Invalid payload");

            var updated = await _service.UpdateAsync(dto);
            return updated ? Ok("Updated") : NotFound("Position not found or update failed");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? Ok("Deleted") : NotFound("Position not found");
        }
    }
}
