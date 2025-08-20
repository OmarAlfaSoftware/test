using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VatTypeController : ControllerBase
    {
        private readonly VatTypeService _vatTypeService;

        public VatTypeController(VatTypeService vatTypeService)
        {
            _vatTypeService = vatTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<VatTypeDto>>> GetAll()
        {
            var vatTypes = await _vatTypeService.GetAllAsync();
            return Ok(vatTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VatTypeDto>> GetById(int id)
        {
            var vatType = await _vatTypeService.GetByIdAsync(id);
            if (vatType == null)
                return NotFound("VAT type not found.");
            return Ok(vatType);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VatTypeDto vatDto)
        {
            var result = await _vatTypeService.CreateAsync(vatDto);
            return result > 0 ? Ok("VAT type created.") : StatusCode(500, "Failed to create VAT type.");
        }

        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, [FromBody] VatTypeDto vatDto)
        //{
            ////if (id != vatDto.Id) return BadRequest("ID mismatch.");

            ////var result = await _vatTypeService.up(vatDto);
            ////return result > 0 ? Ok("VAT type updated.") : NotFound("Update failed.");
        //}

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _vatTypeService.DeleteAsync(id);
            return result > 0 ? Ok("VAT type deleted.") : NotFound("VAT type not found.");
        }
    }
}
