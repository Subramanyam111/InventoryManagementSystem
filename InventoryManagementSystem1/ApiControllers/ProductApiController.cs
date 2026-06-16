using System;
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
    public class ProductApiController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;

        public ProductApiController(ProductService productService, CategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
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
                if (string.IsNullOrEmpty(role))
                {
                    return Unauthorized(new { message = "Unauthorized" });
                }

                var result = await _productService.GetProductsPagedAsync(
                    pageNumber,
                    pageSize,
                    sortBy,
                    sortOrder,
                    search,
                    role);

                var products = result.Data.Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "N/A",
                    p.Price,
                    p.Quantity,
                    StockStatus = p.Quantity == 0 ? "Out of Stock" : (p.Quantity <= 5 ? "Low Stock" : "In Stock"),
                    p.CreatedDate
                });

                return Ok(new
                {
                    data = products,
                    totalCount = result.TotalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving products.", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                return Ok(new
                {
                    product.ProductId,
                    product.ProductName,
                    product.CategoryId,
                    CategoryName = product.Category != null ? product.Category.CategoryName : "N/A",
                    product.Price,
                    product.Quantity,
                    product.CreatedDate
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving the product.", detail = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage products" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var category = await _categoryService.GetCategoryByIdAsync(product.CategoryId);
                if (category == null)
                {
                    return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });
                }

                product.CreatedDate = DateTime.Now;
                await _productService.AddProductAsync(product);
                return Ok(new { success = true, message = "Product added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while creating the product.", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage products" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existing = await _productService.GetProductByIdAsync(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                var category = await _categoryService.GetCategoryByIdAsync(product.CategoryId);
                if (category == null)
                {
                    return BadRequest(new { message = $"Category with ID {product.CategoryId} does not exist." });
                }

                existing.ProductName = product.ProductName;
                existing.CategoryId = product.CategoryId;
                existing.Price = product.Price;
                existing.Quantity = product.Quantity;

                await _productService.UpdateProductAsync(existing);
                return Ok(new { success = true, message = "Product updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while updating the product.", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage products" });
                }

                var existing = await _productService.GetProductByIdAsync(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                var hasOrders = await _productService.HasOrdersAsync(id);
                if (hasOrders)
                {
                    return BadRequest(new { message = "Cannot delete product because it has associated orders. Please delete or modify the orders first." });
                }

                await _productService.DeleteProductAsync(id);
                return Ok(new { success = true, message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Cannot delete this product because it has associated orders.", detail = ex.Message });
            }
        }
    }
}
