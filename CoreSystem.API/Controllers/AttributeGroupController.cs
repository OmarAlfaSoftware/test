using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AttributeGroupController : ControllerBase
{
    private readonly AttributeGroupService _service;

    public AttributeGroupController(AttributeGroupService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<AttributeGroupDto>> GetAll()
    {
        var groups = _service.GetAll();
        return Ok(groups);
    }

    [HttpGet("{id}")]
    public ActionResult<AttributeGroupDto?> Get(int id)
    {
        var group = _service.GetByIdAsync(id);
        if (group == null) return NotFound();
        return Ok(group);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AttributeGroupDto group)
    {
        await _service.AddAsync(group);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AttributeGroupDto group)
    {
        if (id != group.AttributeGroupId)
            return BadRequest("ID mismatch");

        await _service.UpdateAsync(group);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _service.DeleteAsync(id);
        return Ok();
    }
}
