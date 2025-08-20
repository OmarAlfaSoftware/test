using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductAttributeMappingController : ControllerBase
    {
        private readonly ProductAttributeMappingService _service;

        public ProductAttributeMappingController(ProductAttributeMappingService service)
        {
            _service = service;
        }

        // GET: api/ProductAttributeMapping
        [HttpGet]
        public async Task<ActionResult<List<ProductAttributeMappingDTO>>> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        // GET: api/ProductAttributeMapping/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductAttributeMappingDTO>> GetById(int id)
        {
            var mapping = await _service.GetByIdAsync(id);
            if (mapping == null)
                return NotFound($"Mapping with ID {id} not found.");

            return Ok(mapping);
        }

        // POST: api/ProductAttributeMapping
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductAttributeMappingDTO dto)
        {
            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        // DELETE: api/ProductAttributeMapping/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound($"Mapping with ID {id} not found.");

            return NoContent();
        }
    }
}
