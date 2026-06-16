using InventoryManagementSystem1.Data;
using InventoryManagementSystem1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagementSystem1.Repositories
{
    public class CategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            try
            {
                return await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving all categories.", ex);
            }
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            try
            {
                return await _context.Categories.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the category with ID: {id}.", ex);
            }
        }

        //public async Task AddCategoryAsync(Category category)
        //{
        //    try
        //    {
        //        await _context.Categories.AddAsync(category);
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateException dbEx)
        //    {
        //        // DbUpdateException is specific to EF Core failing to save changes
        //        throw new Exception("A database error occurred while adding the category.", dbEx);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An unexpected error occurred while adding the category.", ex);
        //    }
        //}

        public async Task AddCategoryAsync(Category category)
        {
            try
            {
                // ExecuteSqlInterpolatedAsync safely converts the C# variable into a SQL parameter
                // to prevent SQL injection attacks. No need for SaveChangesAsync().
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC sp_InsertCategory @CategoryName = {category.CategoryName}"
                );
            }
            catch (SqlException sqlEx)
            {
                // This catches the custom THROW errors from your stored procedure (Errors 50001, 50002)
                // sqlEx.Message will contain the exact text you wrote in the SQL script.
                throw new Exception(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                // Catch-all for network drops, timeouts, etc.
                throw new Exception("An unexpected error occurred while adding the category.", ex);
            }
        }

        //public async Task UpdateCategoryAsync(Category category)
        //{
        //    try
        //    {
        //        _context.Categories.Update(category);
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException conEx)
        //    {
        //        // Specifically catches cases where another user modified the data at the same time
        //        throw new Exception("A concurrency error occurred while updating the category.", conEx);
        //    }
        //    catch (DbUpdateException dbEx)
        //    {
        //        throw new Exception("A database error occurred while updating the category.", dbEx);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An unexpected error occurred while updating the category.", ex);
        //    }
        //}


        public async Task UpdateCategoryAsync(Category category)
        {
            try
            {
                // ExecuteSqlInterpolatedAsync safely converts both properties into SQL parameters
                // Payload mapped: CategoryId = 16, CategoryName = "zero"
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC sp_UpdateCategory @CategoryId = {category.CategoryId}, @CategoryName = {category.CategoryName}"
                );
            }
            catch (SqlException sqlEx)
            {
                // This catches custom THROW errors from the SP (e.g., duplicate names, missing records)
                // sqlEx.Message will contain the exact text generated in the database.
                throw new Exception(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                // Catch-all for network timeouts or other unexpected errors
                throw new Exception("An unexpected error occurred while updating the category.", ex);
            }
        }

        public async Task DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category != null)
                {
                    _context.Categories.Remove(category);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"A database error occurred while deleting the category with ID: {id}. It might be in use by other records.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"An unexpected error occurred while deleting the category with ID: {id}.", ex);
            }
        }

        public async Task<PagedResult<Category>> GetCategoriesPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search)
        {
            try
            {
                var query = _context.Categories.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(c => c.CategoryName.Contains(search));
                }

                int totalCount = await query.CountAsync();

                bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                query = sortBy?.ToLowerInvariant() switch
                {
                    "categoryid" or "id" => desc ? query.OrderByDescending(c => c.CategoryId) : query.OrderBy(c => c.CategoryId),
                    "categoryname" or "name" => desc ? query.OrderByDescending(c => c.CategoryName) : query.OrderBy(c => c.CategoryName),
                    _ => desc ? query.OrderByDescending(c => c.CategoryName) : query.OrderBy(c => c.CategoryName),
                };

                var data = await query
                    .Skip((Math.Max(1, pageNumber) - 1) * Math.Max(1, pageSize))
                    .Take(Math.Max(1, pageSize))
                    .ToListAsync();

                return new PagedResult<Category>
                {
                    Data = data,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving paginated categories.", ex);
            }
        }
    }
}