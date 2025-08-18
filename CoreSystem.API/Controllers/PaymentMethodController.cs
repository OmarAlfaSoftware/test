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
    public class PaymentMethodController : ControllerBase
    {
        private readonly PaymentMethodService _paymentMethodService;

        public PaymentMethodController(PaymentMethodService paymentMethodService)
        {
            _paymentMethodService = paymentMethodService;
        }

        // GET: api/PaymentMethod
        [HttpGet]
        public async Task<ActionResult<List<PaymentMethodDTO>>> GetAll()
        {
            var methods = await _paymentMethodService.GetAllAsync();
            return Ok(methods);
        }

        // GET: api/PaymentMethod/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentMethodDTO>> Get(int id)
        {
            var method = await _paymentMethodService.GetByIdAsync(id);
            if (method == null)
                return NotFound($"Payment method with ID {id} not found.");
            return Ok(method);
        }

        // POST: api/PaymentMethod
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PaymentMethodDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            var newId = await _paymentMethodService.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = newId }, new { id = newId });
        }

        // PUT: api/PaymentMethod/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PaymentMethodDTO dto)
        {
            var exists = await _paymentMethodService.GetByIdAsync(id);
            if (exists == null)
                return NotFound($"Payment method with ID {id} not found.");

            dto.Id = id;
            var success = await _paymentMethodService.UpdateAsync(dto);
            if (!success)
                return StatusCode(500, "Update failed.");

            return NoContent();
        }

        // DELETE: api/PaymentMethod/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _paymentMethodService.GetByIdAsync(id);
            if (exists == null)
                return NotFound($"Payment method with ID {id} not found.");

            var deleted = await _paymentMethodService.DeleteAsync(id);
            if (!deleted)
                return StatusCode(500, "Delete failed.");

            return NoContent();
        }
    }
}
