using System;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementSystem1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem1.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerApiController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerApiController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? sortBy,
            [FromQuery] string? sortOrder,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can view customers" });
                }

                var result = await _customerService.GetCustomersPagedAsync(
                    pageNumber,
                    pageSize,
                    sortBy,
                    sortOrder,
                    search);

                var customers = result.Data.Select(c => new
                {
                    c.UserId,
                    c.FullName,
                    c.Email,
                    c.IsActive
                });

                return Ok(new
                {
                    data = customers,
                    totalCount = result.TotalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving customers.", detail = ex.Message });
            }
        }

        [HttpPut("{id}/deactivate")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can deactivate customers" });
                }

                var customer = await _customerService.GetCustomerByIdAsync(id);
                if (customer == null)
                {
                    return NotFound(new { message = "Customer not found" });
                }

                await _customerService.ToggleCustomerStatusAsync(id);
                return Ok(new { success = true, message = "Customer status toggled successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while toggling customer status.", detail = ex.Message });
            }
        }
    }
}
