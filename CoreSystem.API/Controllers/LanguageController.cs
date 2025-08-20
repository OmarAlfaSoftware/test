using CoreSystem.BL.Services;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace OdooMiddlewareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LanguageController : ControllerBase
    {
        private readonly LanguageService _service;

        public LanguageController(LanguageService languageService)
        {
            _service = languageService;
        }

        // GET: api/Language
        [HttpGet]
        public ActionResult<List<LanguageDto>> GetAll()
        {
            var result = _service.GetAll();
            return Ok(result);
        }

        // POST: api/Language
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] LanguageDto lang)
        {
            if (lang == null || string.IsNullOrWhiteSpace(lang.Name))
                return BadRequest("Invalid language data.");

            var rowsAffected = await _service.AddLanguageAsync(lang);
            return rowsAffected > 0 ? Ok("Inserted successfully.") : StatusCode(500, "Insert failed.");
        }

        // PUT: api/Language/{id}
        // PUT: api/Language/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] LanguageDto lang)
        {
            if (lang == null || string.IsNullOrWhiteSpace(lang.Name))
                return BadRequest("Invalid language data.");

            lang.LanguageId = id; // ensure ID consistency
            var rowsAffected = await _service.UpdateLanguageAsync(lang);

            return rowsAffected > 0
                ? Ok("Language updated successfully.")
                : NotFound("Language not found.");
        }

        // DELETE: api/Language/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var rowsAffected = await _service.DeleteLanguageAsync(id);
            return rowsAffected ? Ok("Deleted successfully.") : NotFound("Language not found.");
        }
    }
}
