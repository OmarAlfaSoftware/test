using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class CustomerGroupController : ControllerBase
{
    private readonly CustomerGroupService _service;

    public CustomerGroupController(CustomerGroupService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<CustomerGroupDto>> GetAll()
    {
        var groups = _service.GetAll().ToList();
        return Ok(groups);
    }

    [HttpGet("{id}")]
    public ActionResult<CustomerGroupDto> Get(int id)
    {
        var group = _service.GetById(id);
        if (group == null)
            return NotFound();

        return Ok(group);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerGroupDto dto)
    {
        var result = await _service.AddGroupAsync(dto);
        if (result <= 0)
            return BadRequest("Failed to create customer group.");
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CustomerGroupDto dto)
    {
        if (id != dto.CustomerGroupId)
            return BadRequest("ID mismatch.");

        var result = await _service.UpdateGroupAsync(dto);
        if (result <= 0)
            return NotFound("Customer group Updated Fail.");
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteGroupAsync(id);
        if (result)
            return Ok("Customer Group Deleted Successfully");
        return BadRequest();
    }
}
