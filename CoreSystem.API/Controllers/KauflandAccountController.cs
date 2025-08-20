using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KauflandAccountController : ControllerBase
    {
        private readonly KauflandAccountService _kauflandAccountService;

        public KauflandAccountController(KauflandAccountService kauflandAccountService)
        {
            _kauflandAccountService = kauflandAccountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accounts = await _kauflandAccountService.GetAllAsync();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var account = await _kauflandAccountService.GetByIdAsync(id);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KauflandAccountDTO dto)
        {
            var result = await _kauflandAccountService.AddAsync(dto);
            return result > 0 ? Ok("Kaufland account created") : StatusCode(500, "Failed to create Kaufland account");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] KauflandAccountDTO dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            var result = await _kauflandAccountService.UpdateAsync(dto);
            return result > 0 ? Ok("Kaufland account updated") : StatusCode(500, "Failed to update Kaufland account");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _kauflandAccountService.DeleteAsync(id);
            return result ? Ok("Kaufland account deleted") : StatusCode(500, "Failed to delete Kaufland account");
        }
    }
}
