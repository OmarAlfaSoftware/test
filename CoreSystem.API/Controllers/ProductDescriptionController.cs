using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;


[ApiController]
[Route("api/[controller]")]
public class ProductDescriptionController : ControllerBase
{
    private readonly ProductDescriptionService _service;

    public ProductDescriptionController(ProductDescriptionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDescriptionDto>>> GetAll()
    {
        var descriptions = await _service.GetAllAsync();
        return Ok(descriptions);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDescriptionDto>> GetById(int id)
    {
        var description = await _service.GetByIdAsync(id);
        if (description == null)
            return NotFound($"Product description with ID {id} not found.");
        return Ok(description);
    }

    [HttpGet("product/{productId}")]
    public async Task<ActionResult<ProductDescriptionDto>> GetByProductId(int productId)
    {
        var description = await _service.FindByProductIdAsync(productId);
        if (description == null)
            return NotFound($"No description found for product with ID {productId}.");
        return Ok(description);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductDescriptionDto dto)
    {
        var insertedId = await _service.CreateAsync(dto);
        if (insertedId > 0)
            return CreatedAtAction(nameof(GetById), new { id = insertedId }, dto);
        return BadRequest("Failed to create product description.");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductDescriptionDto dto)
    {
        if (id != dto.ProductDescriptionId)
            return BadRequest("ID mismatch between URL and payload.");

        var updated = await _service.UpdateAsync(dto);
        if (updated > 0)
            return Ok("Product description updated.");
        return NotFound("Product description not found.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (deleted > 0)
            return Ok("Product description deleted.");
        return NotFound("Product description not found.");
    }

}
