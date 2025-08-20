using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/odooProduct")]
public class OdooController : ControllerBase
{
    private readonly ProductService _productService;

    public OdooController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("odoo-products")]
    public async Task<IActionResult> GetAllFromOdoo()
    {
        var products = await _productService.GetAllFromOdooAsync();
        return products != null ? Ok(products) : StatusCode(500, "Failed to fetch products from Odoo");
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateProduct([FromBody] ProductDTO product)
    {
        if (product == null) return BadRequest("Invalid product");
        var result = await _productService.CreateProductWithDetailsAsync(product);
        return result != null ? Ok(result) : StatusCode(500, "Failed to create product");
    }

    [HttpPost("createWithDetails")]
    public async Task<IActionResult> CreateProductWithDetails([FromBody] ProductDTO data)
    {
        if (data == null) return BadRequest("Invalid product payload");
        var result = await _productService.CreateProductWithDetailsAsync(data);
        return result != null ? Ok(result) : StatusCode(500, "Failed to create product with details");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDTO product)
    {
        if (id != product.Id) return BadRequest("Product ID mismatch");
        var success = await _productService.UpdateProductWithDetailsAsync( product);
        return success ? Ok() : StatusCode(500, "Failed to update product");
    }

    [HttpPut("updateWithDetails/{id}")]
    public async Task<IActionResult> UpdateProductWithDetails(int id, [FromBody] ProductDTO data)
    {
        if (data == null || data.Id != id) return BadRequest("Invalid product payload");
        var success = await _productService.UpdateProductWithDetailsAsync(data);
        return success ? Ok() : StatusCode(500, "Failed to update product with details");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var success = await _productService.DeleteProductWithDetailsAsync(id);
        return success ? Ok() : StatusCode(500, "Failed to delete product");
    }

    [HttpDelete("deleteWithDetails/{id}")]
    public async Task<IActionResult> DeleteProductWithDetails(int id)
    {
        var success = await _productService.DeleteProductWithDetailsAsync(id);
        return success ? Ok("Deleted") : StatusCode(500, "Failed to delete product with details");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> FindProduct(int id)
    {
        var product = await _productService.FindProductByIdAsync(id);
        return product != null ? Ok(product) : NotFound("Product not found");
    }

    [HttpPost("batchImport")]
    public async Task<IActionResult> BatchImportProducts([FromBody] List<ProductDTO> products)
    {
        if (products == null || products.Count == 0) return BadRequest("No products to import.");
        var result = await _productService.BatchImportProductsAsync(products);
        return result.FailedCount == 0 ? Ok(new { Message = $"{products.Count} products imported successfully." }) : StatusCode(500, $"Batch import failed {result.Errors}");
    }
}
