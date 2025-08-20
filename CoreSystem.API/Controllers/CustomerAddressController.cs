using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class CustomerAddressController : ControllerBase
{
    private readonly CustomerAddressService _service;

    public CustomerAddressController(CustomerAddressService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<CustomerAddressDto>> GetAll()
    {
        var list = _service.GetAll();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerAddressDto?>> Get(int id)
    {
        var address = await _service.GetByIdAsync(id);
        if (address == null)
            return NotFound();

        return Ok(address);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerAddressDto address)
    {
        var rows = await _service.AddAddressAsync(address);
        if (rows > 0)
            return CreatedAtAction(nameof(Get), new { id = address.CustomerAddressId }, address);

        return BadRequest("Insert failed.");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CustomerAddressDto address)
    {
        if (id != address.CustomerAddressId)
            return BadRequest("ID mismatch");

        var rows = await _service.UpdateAddressAsync(address);
        if (rows > 0)
            return NoContent();

        return NotFound("Address not found.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var rows = await _service.DeleteAddressAsync(id);
        if (rows > 0)
            return NoContent();

        return NotFound("Address not found.");
    }
}
