using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System;
using System.Threading.Tasks;


[ApiController]
[Route("api/odoo/product-image-mapping")]
public class OdooProductImageMappingController : ControllerBase
{
    private readonly ProductImageMappingService _mappingService;

    public OdooProductImageMappingController(ProductImageMappingService mappingService)
    {
        _mappingService = mappingService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ProductImageMappingDto dto)
    {
        if (dto == null || dto.ProductId <= 0 || dto.ProductImageId <= 0)
            return BadRequest("Invalid mapping data");

        try
        {
            var id = await _mappingService.CreateAsync(dto);
            return Ok(new { MappingId = id });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to create image mapping: " + ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var mapping = await _mappingService.GetByIdAsync(id);
            if (mapping == null)
                return NotFound("Mapping not found");

            return Ok(mapping);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to retrieve mapping: " + ex.Message);
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var mappings = await _mappingService.GetAllAsync();
            return Ok(mappings);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to retrieve mappings: " + ex.Message);
        }
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] ProductImageMappingDto dto)
    {
        if (dto == null || dto.ProductImageMappingId <= 0)
            return BadRequest("Invalid mapping update payload");

        try
        {
            var updated = await _mappingService.UpdateAsync(dto);
            return updated ? Ok("Mapping updated") : NotFound("Mapping not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to update mapping: " + ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _mappingService.DeleteAsync(id);
            return deleted ? Ok("Mapping deleted") : NotFound("Mapping not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to delete mapping: " + ex.Message);
        }
    }
}


