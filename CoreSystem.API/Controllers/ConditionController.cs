using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConditionController : ControllerBase
    {
        private readonly ConditionService _service;

        public ConditionController(ConditionService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<ConditionDto>>> GetAll()
        {
            var list = _service.GetAll();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ConditionDto?>> Get(int id)
        {
            var condition = await _service.GetByIdAsync(id);
            if (condition == null) return NotFound();
            return Ok(condition);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConditionDto condition)
        {
            var rows = await _service.AddAsync(condition);
            if (rows > 0)
                return CreatedAtAction(nameof(Get), new { id = condition.ConditionId }, condition);

            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ConditionDto condition)
        {
            if (id != condition.ConditionId)
                return BadRequest("ID mismatch");

            var rows = await _service.UpdateAsync(condition);
            if (rows > 0)
                return NoContent();

            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _service.DeleteAsync(id);
            if (!rows)
                return BadRequest();

            return Ok();
        }
    }
}