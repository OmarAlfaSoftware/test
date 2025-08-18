using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;

namespace CoreSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MarketplaceTypeController : ControllerBase
    {
        private readonly MarketplaceTypeService _service;

        public MarketplaceTypeController(MarketplaceTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("GetAllEnabledMarketplaces")]
        public async Task<IActionResult> GetAllEnabledMarketplaces()
        {
            var result = await _service.GetAllEnabledAsync();
            return Ok(result);
        }

        [HttpGet("GetMarketplaceAccountSelectListAsync")]
        public async Task<IActionResult> GetMarketplaceAccountSelectListAsync()
        {
            var result = await _service.GetMarketplaceAccountSelectListAsync();
            return Ok(result);
        }

        [HttpPut("toggle")]
        public async Task<IActionResult> ToggleSyncStatus([FromBody] ToggleSyncStatusDTO dto)
        {
            try
            {
                bool newStatus = await _service.ToggleSyncStatusAsync(dto);
                return Ok(new
                {
                    Field = dto.FieldName,
                    NewStatus = newStatus
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("marketplace/{MarketplaceId}")]
        public async Task<IActionResult> GetByMarketplaceId(int MarketplaceId)
        {
            var result = await _service.GetAccountsByMarketplaceTypeIdAsync(MarketplaceId);
            return result == null ? NotFound() : Ok(result);
        }


        [HttpGet("GetByAccountIdAndMarketplaceId")]
        public async Task<IActionResult> GetAccountByMarketplaceTypeIdAndAccountIdAsync(int MarketplaceId, int AccountId)
        {
            var result = await _service.GetAccountByMarketplaceTypeIdAndAccountIdAsync(MarketplaceId, AccountId);
            return result == null ? NotFound() : Ok(result);
        }


        [HttpPost("CreateAccount")]
        public async Task<IActionResult> CreateAccount([FromBody] ExpandoObject data)
        {
            var id = await _service.CreateAccount(data);
            return id > 0 ? Ok("Account created") : StatusCode(500, "Failed to create Account");
        }

        [HttpPut("UpdateAccount")]
        public async Task<IActionResult> UpdateAccount([FromBody] ExpandoObject data)
        {
            var result = await _service.UpdateAccount(data);
            return result ? Ok("Account Updated") : StatusCode(500, "Failed to Update Account");
        }

        [HttpDelete("DeleteAccount")]
        public async Task<IActionResult> DeleteAccount(int marketplaceTypeId, int accountId)
        {
            var result = await _service.DeleteAccount(marketplaceTypeId , accountId);
            return result ? Ok("Account Deleted") : StatusCode(500, "Failed to Delete Account");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MarketplaceTypeDTO dto)
        {
            var id = await _service.AddAsync(dto);
            return id > 0 ? Ok("MarketplaceType created") : StatusCode(500, "Failed to create MarketplaceType");
        }

        [HttpPost("UpdateEnabledAsync")]
        public async Task<IActionResult> UpdateEnabledAsync(List<MarketplaceTypeDTO> selections)
        {
            var result = await _service.UpdateEnabledAsync(selections);
            return !result ? BadRequest("Marketplaces Doesn't Updated") : Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MarketplaceTypeDTO dto)
        {
            if (id != dto.kMarketplaceType) return BadRequest("ID mismatch");
            var updatedId = await _service.UpdateAsync(dto);
            return updatedId > 0 ? Ok("MarketplaceType updated") : StatusCode(500, "Failed to update MarketplaceType");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result ? Ok("MarketplaceType deleted") : StatusCode(500, "Failed to delete MarketplaceType");
        }

    }
}
