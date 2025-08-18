using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

[ApiController]
[Route("api/[controller]")]
public class LogTypeController : ControllerBase
{
    private readonly LogTypeService _service;

    public LogTypeController(LogTypeService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<LogTypeDto>> GetAll()
    {
        var types = _service.GetAll();
        return Ok(types);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LogTypeDto>> GetById(int id)
    {
        var type = _service.GetByIdAsync(id);
        if (type == null) return NotFound();
        return Ok(type);
    }

    [HttpPost]
    public async Task<ActionResult> Create(LogTypeDto type)
    {
        var created = await _service.AddLogTypeAsync(type);
        if (created == 0 || created == null)
            return BadRequest();

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, LogTypeDto type)
    {
        if (id != type.LogTypeId)
            return BadRequest("ID mismatch");

        var updated = await _service.UpdateLogTypeAsync(type);
        if (updated == 0 || updated == null)
            return BadRequest();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteLogTypeAsync(id);
        if (deleted)
            return Ok();

        return BadRequest();
    }
}
