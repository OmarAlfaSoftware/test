using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShippingMethodController : ControllerBase
    {
        private readonly ShippingMethodService _service;

        public ShippingMethodController(ShippingMethodService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShippingMethodDTO>>> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShippingMethodDTO>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return NotFound($"Shipping method with ID {id} not found.");
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShippingMethodDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            var createdId = await _service.CreateAsync(dto);
            if (createdId > 0)
                return CreatedAtAction(nameof(GetById), new { id = createdId }, dto);

            return BadRequest("Failed to create shipping method.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShippingMethodDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch.");

            var result = await _service.UpdateAsync(dto);
            if (result > 0)
                return Ok("Shipping method updated.");
            return NotFound($"Shipping method with ID {id} not found.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (deleted > 0)
                return Ok("Shipping method deleted.");
            return NotFound($"Shipping method with ID {id} not found.");
        }
    }
}
