using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesChannelProductMappingController : ControllerBase
    {
        private readonly SalesChannelProductMappingService _service;

        public SalesChannelProductMappingController(SalesChannelProductMappingService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SalesChannelProductMappingDto>>> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalesChannelProductMappingDto>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return NotFound($"Mapping with ID {id} not found.");
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] SalesChannelProductMappingDto dto)
        {
            var createdId = await _service.CreateAsync(dto);
            if (createdId > 0)
                return CreatedAtAction(nameof(GetById), new { id = createdId }, dto);

            return BadRequest("Failed to create sales channel product mapping.");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SalesChannelProductMappingDto dto)
        {
            if (id != dto.SalesChannelProductMappingId)
                return BadRequest("ID mismatch between route and payload.");

            var updated = await _service.UpdateAsync(dto);
            if (updated > 0)
                return Ok("Mapping updated.");
            return NotFound($"Mapping with ID {id} not found.");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (deleted > 0)
                return Ok("Mapping deleted.");
            return NotFound($"Mapping with ID {id} not found.");
        }
    }
}

