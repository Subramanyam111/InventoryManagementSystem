using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementSystem1.Data;
using InventoryManagementSystem1.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem1.Repositories
{
    public class CustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllCustomersAsync()
        {
            try
            {
                return await _context.Users
                    .Where(u => u.Role == "Customer")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving all customers.", ex);
            }
        }

        public async Task<User?> GetCustomerByIdAsync(int id)
        {
            try
            {
                return await _context.Users.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the customer with ID: {id}.", ex);
            }
        }

        public async Task UpdateCustomerAsync(User customer)
        {
            try
            {
                _context.Users.Update(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException conEx)
            {
                throw new Exception("A concurrency error occurred while updating the customer. The data may have been modified by another user.", conEx);
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("A database error occurred while updating the customer.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while updating the customer.", ex);
            }
        }

        public async Task<PagedResult<User>> GetCustomersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search)
        {
            try
            {
                var query = _context.Users.AsQueryable().Where(u => u.Role == "Customer");

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));
                }

                int totalCount = await query.CountAsync();

                bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                query = sortBy?.ToLowerInvariant() switch
                {
                    "fullname" or "name" => desc ? query.OrderByDescending(u => u.FullName) : query.OrderBy(u => u.FullName),
                    "email" => desc ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                    _ => desc ? query.OrderByDescending(u => u.UserId) : query.OrderBy(u => u.UserId),
                };

                var data = await query
                    .Skip((Math.Max(1, pageNumber) - 1) * Math.Max(1, pageSize))
                    .Take(Math.Max(1, pageSize))
                    .ToListAsync();

                return new PagedResult<User>
                {
                    Data = data,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving paginated customers.", ex);
            }
        }
    }
}