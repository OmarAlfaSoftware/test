using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlatformPriceController : ControllerBase
{
    //private readonly IPlatformPriceRepository _repo;
    //public PlatformPriceController(IPlatformPriceRepository repo) => _repo = repo;

    //[HttpGet] public IActionResult GetAll() => Ok(_repo.GetAll());
    //[HttpGet("{id}")] public IActionResult Get(int id) => Ok(_repo.GetById(id));
    //[HttpPost] public IActionResult Create([FromBody] PlatformPriceDTO dto) { _repo.Add(dto); return Ok(); }
    //[HttpPut("{id}")] public IActionResult Update(int id, [FromBody] PlatformPriceDTO dto) { dto.Id = id; _repo.Update(dto); return Ok(); }
    //[HttpDelete("{id}")] public IActionResult Delete(int id) { _repo.Delete(id); return Ok(); }
}