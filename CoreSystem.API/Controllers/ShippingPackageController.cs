using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShippingPackageController : ControllerBase
    {
        private readonly ShippingPackageService _service;

        public ShippingPackageController(ShippingPackageService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShippingPackageDTO>>> GetAll()
        {
            var packages = await _service.GetAllAsync();
            return Ok(packages);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShippingPackageDTO>> GetById(int id)
        {
            var pkg = await _service.GetByIdAsync(id);
            if (pkg == null)
                return NotFound($"Shipping package with ID {id} not found.");
            return Ok(pkg);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShippingPackageDTO dto)
        {
            if (dto.OrderId == 0 || dto.ShippingMethodId == 0)
                return BadRequest("OrderId and ShippingMethodId are required.");

            var id = await _service.CreateAsync(dto);
            if (id > 0)
                return CreatedAtAction(nameof(GetById), new { id }, dto);

            return BadRequest("Failed to create shipping package.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (deleted > 0)
                return Ok($"Shipping package with ID {id} deleted.");
            return NotFound($"Shipping package with ID {id} not found.");
        }
    }
}
