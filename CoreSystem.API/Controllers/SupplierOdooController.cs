// CONTROLLER
using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/OdooSupplier")]
    public class SupplierOdooController : ControllerBase
    {
        private readonly SupplierServices _supplierOdooService;

        public SupplierOdooController(SupplierServices supplierOdooService)
        {
            _supplierOdooService = supplierOdooService;
        }

        [HttpGet("odoo-suppliers")]
        public async Task<IActionResult> GetAllSuppliersFromOdoo()
        {
            var result = await _supplierOdooService.GetAllOdooIdsAsync();
            if (result == null) return StatusCode(500, "Failed to fetch suppliers from Odoo");
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierDTO supplier)
        {
            var response = await _supplierOdooService.CreateSupplierInOdooAsync(supplier);
            if (!response.Success) return StatusCode(500, response.Message);
            return Ok(response.Message);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] SupplierDTO supplier)
        {
            var response = await _supplierOdooService.UpdateSupplierInOdooAsync(id,supplier);
            if (!response.Success) return StatusCode(500, response.Message);
            return Ok(response.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var response = await _supplierOdooService.DeleteSupplierInOdooAsync(id);
            if (!response.Success) return StatusCode(500, response.Message);
            return Ok(response.Message);
        }
    }
}