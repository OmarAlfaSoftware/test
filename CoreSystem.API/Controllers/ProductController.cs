using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDTO>>> GetAll()
    {
        var products = _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDTO>> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound($"Product with ID {id} not found.");
        return Ok(product);
    }

    [HttpGet("by-sku/{sku}")]
    public async Task<ActionResult<ProductDTO>> GetBySku(string sku)
    {
        var id = await _productService.GetProductBySKUAsync(sku);
        if (id == null) return NotFound($"Product with SKU {sku} not found.");

        var product = await _productService.GetProductByIdAsync(id.Value);
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult> CreateWithDetails([FromBody] ProductDTO product)
    {
        try
        {
            var createdProduct = await _productService.CreateProductwithoutOdooAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to create product: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateWithDetails(int id, [FromBody] ProductDTO product)
    {
        if (id != product.Id) return BadRequest("Product ID mismatch");

        try
        {
            var result = await _productService.UpdateProductWithoutOdooAsync(product);
            return result ? Ok("Product updated successfully") : StatusCode(500, "Update failed");
        }
        catch (Exception ex)
        {
            return BadRequest($"Update failed: {ex.Message}");
        }
    }

    [HttpPut("basic/{id}")]
    public async Task<ActionResult> UpdateBasic(int id, [FromBody] ProductDTO product)
    {
        if (id != product.Id) return BadRequest("ID mismatch");

        try
        {
            var updated = await _productService.UpdateProductAsync(product);
            return Ok(updated);
        }
        catch (Exception ex)
        {
            return BadRequest($"Update failed: {ex.Message}");
        }
    }

    [HttpGet("check-sku")]
    public async Task<IActionResult> CheckSku(string sku)
    {
        var exists = await _productService.IsSkuUniqueAsync(sku);
        return Ok(exists);
    }


    [HttpGet("Search")]
    public async Task<IActionResult> Search(int page, int pagesize, string? searchterm, string? OrderBy)
    {
        var Products = await _productService.Search(page,pagesize, searchterm , OrderBy);
        return Ok(Products);
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteWithDetails(int id)
    {
        try
        {
            var success = await _productService.DeleteProductWithoutOdooAsync(id);
            if (!success)
                return StatusCode(500, "Delete operation failed");

            return Ok("Product deleted successfully");
        }
        catch (Exception ex)
        {
            return BadRequest($"Delete failed: {ex.Message}");
        }
    }

    [HttpDelete("basic/{id}")]
    public async Task<ActionResult> DeleteBasic(int id)
    {
        try
        {
            await _productService.DeleteProductAsync(id);
            return Ok("Product deleted");
        }
        catch (Exception ex)
        {
            return BadRequest($"Delete failed: {ex.Message}");
        }
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<List<ProductDTO>>> GetByCategory(int categoryId)
    {
        var list = await _productService.GetProductsByCategoryAsync(categoryId);
        return Ok(list);
    }

    [HttpGet("condition/{conditionId}")]
    public async Task<ActionResult<List<ProductDTO>>> GetByCondition(int conditionId)
    {
        var list = await _productService.GetProductsByConditionAsync(conditionId);
        return Ok(list);
    }

    [HttpGet("marketplace/{marketplaceId}")]
    public ActionResult<List<ProductDTO>> GetByMarketplace(int marketplaceId)
    {
        var list = _productService.GetProductsByMarketplaceAsync(marketplaceId).ToList();
        return Ok(list);
    }

    [HttpPost("batch-import")]
    public async Task<ActionResult> BatchImport([FromBody] List<ProductDTO> products)
    {
        var result = await _productService.BatchImportProductsAsync(products);
        return Ok(result);
    }

    [HttpGet("from-odoo")]
    public async Task<ActionResult<List<ProductDTO>>> GetFromOdoo()
    {
        try
        {
            var result = await _productService.GetAllFromOdooAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to fetch from Odoo: {ex.Message}");
        }
    }
}

