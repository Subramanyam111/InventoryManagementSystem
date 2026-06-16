using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem1.Data;

namespace InventoryManagementSystem1.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var role = HttpContext.Session.GetString("Role");
                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null)
                {
                    return Unauthorized(new { message = "Unauthorized access" });
                }

                if (role == "Admin")
                {
                    var pendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending");
                    var totalProducts = await _context.Products.CountAsync();
                    var totalStock = await _context.Products.SumAsync(p => (int?)p.Quantity) ?? 0;
                    var totalCustomers = await _context.Users.CountAsync(u => u.Role == "Customer");
                    
                    var outOfStockList = await _context.Products
                        .Where(p => p.Quantity == 0)
                        .Select(p => new { p.ProductName, p.Quantity })
                        .ToListAsync();

                    var lowStockList = await _context.Products
                        .Where(p => p.Quantity > 0 && p.Quantity <= 5)
                        .Select(p => new { p.ProductName, p.Quantity })
                        .ToListAsync();

                    var highestSellingList = await _context.OrderDetails
                        .Where(od => od.Order != null && od.Order.Status == "Approved" && od.Product != null)
                        .GroupBy(od => od.Product!.ProductName)
                        .Select(g => new { ProductName = g.Key, SoldQuantity = g.Sum(x => x.Quantity) })
                        .OrderByDescending(x => x.SoldQuantity)
                        .ToListAsync();

                    return Ok(new
                    {
                        role,
                        pendingOrders,
                        totalProducts,
                        totalStock,
                        totalCustomers,
                        outOfStockProducts = outOfStockList,
                        lowStockProducts = lowStockList,
                        highestSellingProducts = highestSellingList
                    });
                }
                else
                {
                    var totalOrders = await _context.Orders.CountAsync(o => o.UserId == userId);
                    var pendingOrders = await _context.Orders.CountAsync(o => o.UserId == userId && o.Status == "Pending");
                    var approvedOrders = await _context.Orders.CountAsync(o => o.UserId == userId && o.Status == "Approved");

                    return Ok(new
                    {
                        role,
                        totalOrders,
                        pendingOrders,
                        approvedOrders
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while loading dashboard stats.", detail = ex.Message });
            }
        }
    }
}
