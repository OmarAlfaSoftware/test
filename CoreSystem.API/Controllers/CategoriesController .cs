using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/Categories")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoriesService;
        public CategoriesController(CategoryService categoriesService)
		{
            _categoriesService = categoriesService;
		}
        [HttpGet]
        public IActionResult GetAll()
        {
            var Categories = _categoriesService.GetAll();
            return Ok(Categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto Category)
        {
            if (Category == null) return BadRequest("Invalid Category");
            var result = await _categoriesService.CreateCategoryAsync(Category);
            return result > 0 ? Ok("Category inserted") : StatusCode(500, "Failed to insert");
        }

        [HttpGet("autoCompleteSearch")]
        public async Task<ActionResult<List<CategoryDto>>> SearchCategories([FromQuery] string Searchterm)
        {
            if (string.IsNullOrEmpty(Searchterm))
            {
                return BadRequest("Search term cannot be empty.");
            }

            var categories = await _categoriesService.SearchCategoriesAsync(Searchterm);
            return Ok(categories);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryDto Category)
        {
            if (Category == null || id != Category.ProductCategoryId) return BadRequest("Invalid Category data");
            var result = await _categoriesService.UpdateCategoryAsync(Category);
            return result ? Ok("Category updated") : StatusCode(500, "Failed to update");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Find(int id)
        {
            if (id == null || id == 0) return BadRequest("Invalid Category data");
            var result = await _categoriesService.GetByIdAsync(id);
            return result != null ? Ok(result) : StatusCode(500, "Failed to Get Category");
        }

        [HttpGet("Search")]
        [Authorize]
        public async Task<IActionResult> Search(int page, int pagesize, string? searchterm, string? OrderBy)
        {
            var Data = await _categoriesService.Search(page, pagesize, searchterm, OrderBy);
            return Ok(Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoriesService.DeleteCategoryAsync(id);
            return result == true ? Ok("Category deleted") : StatusCode(500, "Failed to delete");
        }
    }
}
