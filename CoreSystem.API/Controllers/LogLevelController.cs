using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class LogLevelController : ControllerBase
{
    private readonly LogLevelService _service;

    public LogLevelController(LogLevelService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LogLevelDto>>> GetAll()
    {
        var levels = _service.GetAll();
        return Ok(levels);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LogLevelDto>> GetById(int id)
    {
        var level = _service.GetByIdAsync(id);
        if (level == null) return NotFound();
        return Ok(level);
    }

    [HttpPost]
    public async Task<ActionResult> Create(LogLevelDto level)
    {
        var result = await _service.AddLogLevelAsync(level); 
        return result > 0 ? Ok(result) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, LogLevelDto level)
    {
        if (id != level.LogLevelId)
            return BadRequest("ID mismatch");

        var updated = await _service.UpdateLogLevelAsync(level);
        if (updated == 0)
            return BadRequest();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteLogLevelAsync(id);
        if (deleted)
            return Ok();

        return BadRequest();
    }
}
