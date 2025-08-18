using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AttributeController : ControllerBase
{
    private readonly AttributeService _service;

    public AttributeController(AttributeService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<Attribute>> GetAll()
    {
        var attrs = _service.GetAll();
        return Ok(attrs);
    }

    [HttpGet("{id}")]
    public ActionResult<Attribute?> Get(int id)
    {
        var attr = _service.GetByIdAsync(id);
        if (attr == null) return NotFound();
        return Ok(attr);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AttributeDto attr)
    {
        await _service.AddAsync(attr);
        //if (rows > 0) return CreatedAtAction(nameof(Get), new { id = attr.AttributeId }, attr);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AttributeDto attr)
    {
        if (id != attr.AttributeId) return BadRequest("ID mismatch");
        await _service.UpdateAsync(attr);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}