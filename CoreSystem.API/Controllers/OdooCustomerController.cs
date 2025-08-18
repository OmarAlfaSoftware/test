using Microsoft.AspNetCore.Mvc;
using CoreSystem.BL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OdooMiddleware.Controllers
{
    [ApiController]
    [Route("api/odoo/customers")]
    public class OdooCustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public OdooCustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>
        /// Synchronize all customers to Odoo
        /// </summary>
        [HttpGet("sync-all")]
        public async Task<IActionResult> SyncAllCustomersToOdoo()
        {
            var customers = _customerService.GetAllCustomers().ToList();
            var synced = new List<object>();

            foreach (var customer in customers)
            {
                try
                {
                    // Attempt to update customer in Odoo (assumes OdooId exists)
                    if (customer.OdooId > 0)
                    {
                        await _customerService.UpdateCustomerAsync(customer);
                        synced.Add(new { customer.CustomerId, Status = "Updated" });
                    }
                    else
                    {
                        var newId = await _customerService.CreateCustomerAsync(customer);
                        synced.Add(new { customer.CustomerId, Status = "Created", NewId = newId });
                    }
                }
                catch (Exception ex)
                {
                    synced.Add(new { customer.CustomerId, Status = "Failed", Error = ex.Message });
                }
            }

            return Ok(synced);
        }

        /// <summary>
        /// Create customer in both Odoo and local DB
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateCustomer([FromBody] CustomerDTO customer)
        {
            if (customer == null)
                return BadRequest("Invalid customer payload");

            try
            {
                var id = await _customerService.CreateCustomerAsync(customer);
                return Ok(new { LocalId = id, OdooId = customer.OdooId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Customer creation failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Update customer in Odoo and local DB
        /// </summary>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerDTO customer)
        {
            if (customer == null || customer.CustomerId != id)
                return BadRequest("Customer ID mismatch");

            try
            {
                var updated = await _customerService.UpdateCustomerAsync(customer);
                return updated ? Ok("Customer updated") : NotFound("Customer not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Customer update failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete customer from Odoo and local DB
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            try
            {
                var deleted = await _customerService.DeleteCustomerAsync(id);
                return deleted ? Ok("Customer deleted") : NotFound("Customer not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Customer deletion failed: {ex.Message}");
            }
        }
    }
}
