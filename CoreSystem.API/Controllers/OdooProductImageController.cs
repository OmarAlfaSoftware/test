using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/odoo/product-image")]
    public class OdooProductImageController : ControllerBase
    {
        private readonly ProductImageService _appService;

        public OdooProductImageController(ProductImageService appService)
        {
            _appService = appService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ProductImageDto dto)
        {
            try
            {
                var imageId = await _appService.CreateAndUploadAsync(dto);
                return Ok(new { imageId });
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
            catch (InvalidOperationException ioe)
            {
                return StatusCode(500, ioe.Message);
            }
        }

        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            try
            {
                var images = await _appService.GetByProductIdAsync(productId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _appService.DeleteWithMappingAsync(id);
                return Ok("Image deleted.");
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Image not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
