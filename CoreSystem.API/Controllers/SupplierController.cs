using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SupplierController : ControllerBase
    {
        private readonly SupplierServices _supplierService;

        public SupplierController(SupplierServices supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _supplierService.GetAllAsync();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplier = await _supplierService.GetByIdAsync(id);
            if (supplier == null) return NotFound();
            return Ok(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SupplierDTO dto)
        {
            var result = await _supplierService.CreateAsync(dto);
            return result > 0 ? Ok("Supplier created") : StatusCode(500, "Failed to create supplier");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SupplierDTO dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            var result = await _supplierService.UpdateAsync(dto);
            return result > 0 ? Ok("Supplier updated") : StatusCode(500, "Failed to update supplier");
        }
        [HttpGet("Search")]
        public async Task<IActionResult> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            var Data = await _supplierService.Search(page, pagesize, searchterm, OrderBy);
            return Ok(Data);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _supplierService.DeleteAsync(id);
            return result > 0 ? Ok("Supplier deleted") : StatusCode(500, "Failed to delete supplier");
        }
    }
}
