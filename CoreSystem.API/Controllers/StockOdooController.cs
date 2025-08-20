using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockOdooController : ControllerBase
    {
        private readonly OdooMiddlewareService _odooService;
        private readonly StockService _stockService;

        public StockOdooController(OdooMiddlewareService odooService, StockService stockService)
        {
            _odooService = odooService;
            _stockService = stockService;
        }

        /// <summary>
        /// Retrieves stock-related data from Odoo for reference or sync.
        /// </summary>
        [HttpGet("odoo-stocks")]
        public async Task<IActionResult> GetAllStocksFromOdoo()
        {
            var authenticated = await _odooService.AuthenticateAsync();
            if (!authenticated)
                return Unauthorized("Authentication with Odoo failed.");

            var result = await _odooService.CallMethodAsync("product.category", "search_read", new object[]
            {
                new object[] { }, // domain
                new string[] { "id", "name", "parent_id" }
            });

            if (!result.HasValue)
                return StatusCode(500, "Failed to fetch category data from Odoo.");

            var categories = new List<CategoryDto>();

            foreach (var item in result.Value.EnumerateArray())
            {
                categories.Add(new CategoryDto
                {
                    OdooId = item.TryGetProperty("id", out var odooId) && odooId.ValueKind == JsonValueKind.Number ? odooId.GetInt32() : 0,
                    Name = item.GetProperty("name").GetString(),
                    UpperCategoryId = item.TryGetProperty("parent_id", out var parentId) && parentId.ValueKind == JsonValueKind.Number ? parentId.GetInt32() : 0
                });
            }

            return Ok(categories);
        }
    }
}
