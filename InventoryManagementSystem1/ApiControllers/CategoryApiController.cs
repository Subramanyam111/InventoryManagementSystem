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
    public class CategoryApiController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        private readonly ProductService _productService;

        public CategoryApiController(CategoryService categoryService, ProductService productService)
        {
            _categoryService = categoryService;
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
                if (string.IsNullOrEmpty(role))
                {
                    return Unauthorized(new { message = "Unauthorized" });
                }

                var result = await _categoryService.GetCategoriesPagedAsync(
                    pageNumber,
                    pageSize,
                    sortBy,
                    sortOrder,
                    search);

                var categories = result.Data.Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName
                });

                return Ok(new
                {
                    data = categories,
                    totalCount = result.TotalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving categories.", detail = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                return Ok(new
                {
                    category.CategoryId,
                    category.CategoryName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving the category.", detail = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage categories" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _categoryService.AddCategoryAsync(category);
                return Ok(new { success = true, message = "Category added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while creating the category.", detail = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage categories" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existing = await _categoryService.GetCategoryByIdAsync(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                existing.CategoryName = category.CategoryName;
                await _categoryService.UpdateCategoryAsync(existing);

                return Ok(new { success = true, message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while updating the category.", detail = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (HttpContext.Session.GetString("Role") != "Admin")
                {
                    return Unauthorized(new { message = "Only Admin can manage categories" });
                }

                var existing = await _categoryService.GetCategoryByIdAsync(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Category not found" });
                }

                var allProducts = await _productService.GetAllProductsAsync();
                var hasProducts = allProducts.Any(p => p.CategoryId == id);
                if (hasProducts)
                {
                    return BadRequest(new { message = "Cannot delete category because it contains active products. Please delete or reassign those products first." });
                }

                await _categoryService.DeleteCategoryAsync(id);
                return Ok(new { success = true, message = "Category deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the category.", detail = ex.Message });
            }
        }


        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            return Ok(categories.Select(c => new
            {
                c.CategoryId,
                c.CategoryName
            }));
        }
    }
}
