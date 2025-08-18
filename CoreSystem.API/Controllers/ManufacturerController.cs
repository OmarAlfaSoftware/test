using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ManufacturerController : ControllerBase
{
    private readonly ManufacturerService _service;

    public ManufacturerController(ManufacturerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ManufacturerDto>>> GetAll()
    {
        var list = _service.GetAllManufacturers();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ManufacturerDto>> GetById(int id)
    {
        var manu = await _service.GetByIdAsync(id);
        if (manu == null) return NotFound();
        return Ok(manu);
    }

    [HttpPost]
    public async Task<ActionResult> Create(ManufacturerDto manu)
    {
        var result = await _service.AddManufacturerAsync(manu);
        // Optionally return the created entity with ID (if generated)
        return result > 0 ? Ok(result) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, ManufacturerDto manu)
    {
        if (id != manu.ManufacturerId)
            return BadRequest("ID mismatch");

        var updated = await _service.UpdateManufacturerAsync(manu);
        if (updated == 0) return BadRequest();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteManufacturerAsync(id);
        if (deleted) return Ok();

        return BadRequest();
    }
}
