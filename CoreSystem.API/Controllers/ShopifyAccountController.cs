using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopifyAccountController : ControllerBase
    {
        private readonly ShopifyAccountService _shopifyAccountService;

        public ShopifyAccountController(ShopifyAccountService shopifyAccountService)
        {
            _shopifyAccountService = shopifyAccountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accounts = await _shopifyAccountService.GetAllAsync();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var account = await _shopifyAccountService.GetByIdAsync(id);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShopifyAccountDTO dto)
        {
            var result = await _shopifyAccountService.AddAsync(dto);
            return result > 0 ? Ok("Shopify account created") : StatusCode(500, "Failed to create Shopify account");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShopifyAccountDTO dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            var result = await _shopifyAccountService.UpdateAsync(dto);
            return result > 0 ? Ok("Shopify account updated") : StatusCode(500, "Failed to update Shopify account");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _shopifyAccountService.DeleteAsync(id);
            return result ? Ok("Shopify account deleted") : StatusCode(500, "Failed to delete Shopify account");
        }
    }
}
