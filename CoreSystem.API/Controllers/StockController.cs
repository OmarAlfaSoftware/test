using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly StockService _stockService;

        public StockController(StockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductStockDTO>>> GetAll()
        {
            var stocks = await _stockService.GetAllAsync();
            return Ok(stocks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductStockDTO>> GetById(int id)
        {
            var stock = await _stockService.GetByIdAsync(id);
            if (stock == null)
                return NotFound($"Stock with ID {id} not found.");

            return Ok(stock);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductStockDTO dto)
        {
            var createdId = await _stockService.CreateAsync(dto);
            if (createdId > 0)
                return CreatedAtAction(nameof(GetById), new { id = createdId }, dto);

            return StatusCode(500, "Failed to create stock record.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductStockDTO dto)
        {
            if (id != dto.ProductStockId)
                return BadRequest("ID mismatch between route and body.");

            var updated = await _stockService.UpdateAsync(dto);
            if (updated > 0)
                return Ok("Stock updated successfully.");

            return StatusCode(500, "Failed to update stock.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _stockService.DeleteAsync(id);
            if (deleted > 0)
                return Ok("Stock deleted successfully.");

            return NotFound("Stock record not found.");
        }
    }
}
