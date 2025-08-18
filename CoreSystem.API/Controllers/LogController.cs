using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class LogController : ControllerBase
{
    private readonly LogEntryService _repo;
    public LogController(LogEntryService repo) => _repo = repo;

    [HttpGet] public IActionResult GetAll() => Ok(_repo.GetAll());
    [HttpPost] public async Task<IActionResult> Add([FromBody] LogEntryDTO dto) { await _repo.AddLogEntryAsync(dto); return Ok(); }
}