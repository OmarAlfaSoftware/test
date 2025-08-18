using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

[ApiController]
[Route("api/[controller]")]
public class LogEntryController : ControllerBase
{
    private readonly LogEntryService _service;

    public LogEntryController(LogEntryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LogEntryDTO>>> GetAll()
    {
        var entries = _service.GetAll();
        return Ok(entries);
    }

    [HttpGet("{timestamp}")]
    public async Task<ActionResult<LogEntryDTO>> GetByTimestamp(DateTime timestamp)
    {
        var entry = _service.GetByTimestamp(timestamp);
        if (entry == null) return NotFound();
        return Ok(entry);
    }

    [HttpPost]
    public async Task<ActionResult> Create(LogEntryDTO entry)
    {
        var Created = await _service.AddLogEntryAsync(entry);
        if (Created == 0 || Created == null)
            return BadRequest();

        return Ok();
    }

    [HttpPut("{timestamp}")]
    public async Task<ActionResult> Update(DateTime timestamp, LogEntryDTO entry)
    {
        if (timestamp != entry.Timestamp)
            return BadRequest("Timestamp mismatch.");

        var updated = await _service.UpdateLogEntryAsync(entry);
        if (updated == 0)
            return BadRequest();

        return Ok();
    }

    [HttpDelete("{timestamp}")]
    public async Task<ActionResult> Delete(DateTime timestamp)
    {
        var deleted = await _service.DeleteLogEntryAsync(timestamp);
        if (deleted)
            return Ok();

        return BadRequest();
    }
}
