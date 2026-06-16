using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem1.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderApiController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly ProductService _productService;

        public OrderApiController(OrderService orderService, ProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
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
                var role = HttpContext.Session.GetString("Role");
                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null)
                {
                    return Unauthorized(new { message = "Unauthorized" });
                }

                int? filterUserId = (role == "Customer") ? userId.Value : null;

                var result = await _orderService.GetOrdersPagedAsync(
                    pageNumber,
                    pageSize,
                    sortBy,
                    sortOrder,
                    search,
                    filterUserId);

                if (role == "Admin")
                {
                    var orders = result.Data.Select(o => new
                    {
                        o.OrderId,
                        CustomerName = o.User != null ? o.User.FullName : "N/A",
                        o.OrderDate,
                        o.TotalAmount,
                        o.Status
                    });
                    return Ok(new
                    {
                        data = orders,
                        totalCount = result.TotalCount
                    });
                }
                else
                {
                    var orders = result.Data.Select(o => new
                    {
                        o.OrderId,
                        CustomerName = HttpContext.Session.GetString("UserName"),
                        o.OrderDate,
                        o.TotalAmount,
                        o.Status
                    });
                    return Ok(new
                    {
                        data = orders,
                        totalCount = result.TotalCount
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving orders.", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var role = HttpContext.Session.GetString("Role");
                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null)
                {
                    return Unauthorized(new { message = "Unauthorized" });
                }

                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound(new { message = "Order not found" });
                }

                if (role == "Customer" && order.UserId != userId.Value)
                {
                    return Unauthorized(new { message = "Unauthorized access to order details" });
                }

                var details = order.OrderDetails.Select(od => new
                {
                    od.OrderDetailId,
                    od.ProductId,
                    ProductName = od.Product != null ? od.Product.ProductName : "Unknown",
                    od.Quantity,
                    od.Price,
                    od.LineTotal
                });

                return Ok(new
                {
                    order.OrderId,
                    CustomerName = order.User != null ? order.User.FullName : "N/A",
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status,
                    items = details
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving order details.", detail = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            try
            {
                var role = HttpContext.Session.GetString("Role");
                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null || role != "Customer")
                {
                    return Unauthorized(new { message = "Only Customers can place orders" });
                }

                if (dto == null || dto.Items == null || !dto.Items.Any())
                {
                    return BadRequest(new { message = "Cart cannot be empty" });
                }

                var details = new List<OrderDetail>();
                decimal totalAmount = 0;

                foreach (var item in dto.Items)
                {
                    var product = await _productService.GetProductByIdAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest(new { message = $"Product '{item.ProductId}' not found." });
                    }

                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = $"Invalid quantity for product '{product.ProductName}'" });
                    }

                    var lineTotal = product.Price * item.Quantity;
                    details.Add(new OrderDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = product.Price,
                        LineTotal = lineTotal
                    });

                    totalAmount += lineTotal;
                }

                var order = new Order
                {
                    UserId = userId.Value,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    Status = "Pending",
                    OrderDetails = details
                };

                await _orderService.CreateOrderAsync(order);

                return Ok(new { success = true, message = "Order placed successfully", orderId = order.OrderId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while placing the order.", detail = ex.Message });
            }
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            try
            {
                var role = HttpContext.Session.GetString("Role");
                if (role != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can approve orders" });
                }

                var (success, errorMessage) = await _orderService.ApproveOrderAsync(id);

                if (!success)
                {
                    return BadRequest(new { success = false, message = errorMessage });
                }

                return Ok(new { success = true, message = "Order approved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while approving the order.", detail = ex.Message });
            }
        }

        [HttpPut("{id}/reject")]
        public async Task<IActionResult> RejectOrder(int id)
        {
            try
            {
                var role = HttpContext.Session.GetString("Role");
                if (role != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can reject orders" });
                }

                await _orderService.RejectOrderAsync(id);
                return Ok(new { success = true, message = "Order rejected successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while rejecting the order.", detail = ex.Message });
            }
        }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class PlaceOrderDto
    {
        public List<OrderItemDto>? Items { get; set; }
    }
}
