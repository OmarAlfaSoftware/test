using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/OdooCategory")]
    public class OdooCategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public OdooCategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ✅ Get all categories from Odoo
        [HttpGet("odoo-categories")]
        public async Task<IActionResult> GetAllCategoriesFromOdoo()
        {
            try
            {
                var categories = await _categoryService.GetAllFromOdooAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to fetch categories from Odoo: {ex.Message}");
            }
        }

        // ✅ Create category in both Odoo and PostgreSQL
        [HttpPost("create")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto category)
        {
            if (category == null)
                return BadRequest("Invalid category");

            try
            {
                var id = await _categoryService.CreateCategoryAsync(category);
                return Ok($"Category created successfully with local ID: {id}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Creation failed: {ex.Message}");
            }
        }

        // ✅ Update category in both Odoo and PostgreSQL
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto category)
        {
            if (id != category.ProductCategoryId)
                return BadRequest("Category ID mismatch");

            try
            {
                var result = await _categoryService.UpdateCategoryAsync(category);
                return result ? Ok("Category updated successfully") : NotFound("Category not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Update failed: {ex.Message}");
            }
        }

        // ✅ Delete category from both Odoo and PostgreSQL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);
                return result ? Ok("Category deleted successfully") : NotFound("Category not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Deletion failed: {ex.Message}");
            }
        }
    }
}
