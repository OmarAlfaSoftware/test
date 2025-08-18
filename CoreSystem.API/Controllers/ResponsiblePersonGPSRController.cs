using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ResponsiblePersonGPSRController : ControllerBase
{
    private readonly ResponsiblePersonGPSRService _service;

    public ResponsiblePersonGPSRController(ResponsiblePersonGPSRService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ResponsiblePersonGPSRDto>>> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponsiblePersonGPSRDto>> GetById(int id)
    {
        var person = await _service.GetByIdAsync(id);
        if (person == null)
            return NotFound($"Responsible person with ID {id} not found.");
        return Ok(person);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ResponsiblePersonGPSRDto dto)
    {
        var insertedId = await _service.CreateAsync(dto);
        if (insertedId > 0)
            return CreatedAtAction(nameof(GetById), new { id = insertedId }, dto);
        return BadRequest("Failed to create responsible person.");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ResponsiblePersonGPSRDto dto)
    {
        if (id != dto.ResponsiblePersonGPSRId)
            return BadRequest("ID mismatch between URL and payload.");

        var updated = await _service.UpdateAsync(dto);
        if (updated > 0)
            return Ok("Responsible person updated.");
        return NotFound("Responsible person not found.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (deleted > 0)
            return Ok("Responsible person deleted.");
        return NotFound("Responsible person not found.");
    }
}

