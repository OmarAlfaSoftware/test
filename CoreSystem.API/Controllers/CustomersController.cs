using CoreSystem.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/customers")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_customerService.GetAllCustomers());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _customerService.GetCustomerById(id);
        return customer != null ? Ok(customer) : NotFound("Customer not found");
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerDTO customer)
    {
        try
        {
            var id = await _customerService.CreateCustomerAsync(customer);
            return Ok($"Customer created with ID {id}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("Search")]
    public async Task<IActionResult> Search(int page, int pagesize, string? searchterm, string? OrderBy)
    {
        var Data = await _customerService.Search(page, pagesize, searchterm, OrderBy);
        return Ok(Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CustomerDTO customer)
    {
        if (id != customer.CustomerId)
            return BadRequest("ID mismatch");

        try
        {
            var updated = await _customerService.UpdateCustomerAsync(customer);
            return updated ? Ok("Customer updated") : NotFound("Customer not found");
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
            var deleted = await _customerService.DeleteCustomerAsync(id);
            return deleted ? Ok("Customer deleted") : NotFound("Customer not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
