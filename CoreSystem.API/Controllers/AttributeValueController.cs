using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AttributeValueController : ControllerBase
{
    private readonly AttributeValueService _service;

    public AttributeValueController(AttributeValueService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<AttributeValueDto>> GetAll()
    {
        var list = _service.GetAll();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AttributeValueDto?>> Get(int id)
    {
        var item = _service.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AttributeValueDto value)
    {
        await _service.AddAsync(value);

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AttributeValueDto value)
    {
        if (id != value.AttributeValueId)
            return BadRequest("ID mismatch");

        await _service.UpdateAsync(value);
        
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NotFound();
    }
}