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
    public class ProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            try
            {
                return await _context.Products.Include(p => p.Category).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving all products.", ex);
            }
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.ProductId == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the product with ID: {id}.", ex);
            }
        }

        //public async Task AddProductAsync(Product product)
        //{
        //    try
        //    {
        //        await _context.Products.AddAsync(product);
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateException dbEx)
        //    {
        //        throw new Exception("A database error occurred while adding the product. Please ensure the associated Category exists and data is valid.", dbEx);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An unexpected error occurred while adding the product.", ex);
        //    }
        //}

        public async Task AddProductAsync(Product product)
        {
            try
            {
                // ExecuteSqlInterpolatedAsync safely passes all four properties from your payload
                // Payload mapped: ProductName = "sssssss", CategoryId = 1, Price = 23, Quantity = 2
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $@"EXEC sp_InsertProduct 
                @ProductName = {product.ProductName}, 
                @CategoryId = {product.CategoryId}, 
                @Price = {product.Price}, 
                @Quantity = {product.Quantity}"
                );
            }
            catch (SqlException sqlEx)
            {
                // Catches custom THROW errors from the SP (e.g., negative prices, missing categories)
                // sqlEx.Message will contain the exact text generated in the database.
                throw new Exception(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                // Catch-all for network timeouts or other unexpected errors
                throw new Exception("An unexpected error occurred while adding the product.", ex);
            }
        }

        //public async Task UpdateProductAsync(Product product)
        //{
        //    try
        //    {
        //        _context.Products.Update(product);
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException conEx)
        //    {
        //        throw new Exception("A concurrency error occurred while updating the product. The data may have been modified by another process.", conEx);
        //    }
        //    catch (DbUpdateException dbEx)
        //    {
        //        throw new Exception("A database error occurred while updating the product.", dbEx);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("An unexpected error occurred while updating the product.", ex);
        //    }
        //}

        public async Task UpdateProductAsync(Product product)
        {
            try
            {
                // ExecuteSqlInterpolatedAsync safely passes all properties from your payload
                // Payload mapped: ProductId = 27, ProductName = "sssssss", CategoryId = 1, Price = 23, Quantity = 30
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $@"EXEC sp_UpdateProduct 
                @ProductId = {product.ProductId},
                @ProductName = {product.ProductName}, 
                @CategoryId = {product.CategoryId}, 
                @Price = {product.Price}, 
                @Quantity = {product.Quantity}"
                );
            }
            catch (SqlException sqlEx)
            {
                // Catches custom THROW errors from the SP (e.g., negative prices, missing products)
                // sqlEx.Message will contain the exact text generated in the database.
                throw new Exception(sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                // Catch-all for network timeouts or other unexpected errors
                throw new Exception("An unexpected error occurred while updating the product.", ex);
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                //var CustomerProduct = await _context.CustomerProducts.FindAsync(id);
                if (product != null)
                {
                    _context.Products.Remove(product);
                    //if (CustomerProduct != null)
                    //{
                    //    _context.CustomerProducts.Remove(CustomerProduct);
                    //}
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"A database error occurred while deleting the product with ID: {id}. It might be tied to existing order records.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"An unexpected error occurred while deleting the product with ID: {id}.", ex);
            }
        }

        public async Task<bool> HasOrdersAsync(int productId)
        {
            try
            {
                //return await _context.OrderDetails.AnyAsync(od => od.ProductId == productId);
                return await _context.Orders.Where(o => o.Status == "Pending").AnyAsync(o => o.OrderDetails.Any(od => od.ProductId == productId));
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while checking if product ID: {productId} has associated orders.", ex);
            }
        }

        public async Task<PagedResult<Product>> GetProductsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search,
            string Role)
        {
            try
            {
                IQueryable<Product> query;

                if (Role == "Customer")
                {
                     query = _context.Products.FromSqlRaw("SELECT * FROM [dbo].[fn_GetAvailableProductStock]()")
                        .Include(p => p.Category) // 100% allowed now!
                        .AsQueryable();
                    
                }
                else
                {
                     query = _context.Products.Include(p => p.Category).AsQueryable();
                }
           


                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(p => p.ProductName.Contains(search) ||
                                             (p.Category != null && p.Category.CategoryName.Contains(search)));
                }

                int totalCount = await query.CountAsync();

                bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                query = sortBy?.ToLowerInvariant() switch
                {
                    "productname" or "name" => desc ? query.OrderByDescending(p => p.ProductName) : query.OrderBy(p => p.ProductName),
                    "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                    "quantity" or "stock" => desc ? query.OrderByDescending(p => p.Quantity) : query.OrderBy(p => p.Quantity),
                    _ => desc ? query.OrderByDescending(p => p.ProductId) : query.OrderBy(p => p.ProductId),
                };

                var data = await query
                    .Skip((Math.Max(1, pageNumber) - 1) * Math.Max(1, pageSize))
                    .Take(Math.Max(1, pageSize))
                    .ToListAsync();

                return new PagedResult<Product>
                {
                    Data = data,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving paginated products.", ex);
            }
        }
    }
}