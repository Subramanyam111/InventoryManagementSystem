using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementSystem1.Data;
using InventoryManagementSystem1.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem1.Repositories
{
    public class OrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving all orders.", ex);
            }
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving orders for user ID: {userId}.", ex);
            }
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the order with ID: {orderId}.", ex);
            }
        }

        public async Task CreateOrderAsync(Order order)
        {
            try
            {
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("A database error occurred while creating the order. Please ensure all related products and user details are valid.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while creating the order.", ex);
            }
        }

        public async Task UpdateOrderAsync(Order order)
        {
            try
            {
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException conEx)
            {
                throw new Exception("A concurrency error occurred while updating the order. The order may have been modified by another process.", conEx);
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("A database error occurred while updating the order.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while updating the order.", ex);
            }
        }

        public async Task<PagedResult<Order>> GetOrdersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search,
            int? filterUserId)
        {
            try
            {
                var query = _context.Orders.Include(o => o.User).AsQueryable();

                if (filterUserId.HasValue)
                {
                    query = query.Where(o => o.UserId == filterUserId.Value);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(o => o.Status.Contains(search) ||
                                             (o.User != null && o.User.FullName.Contains(search)) ||
                                             o.OrderId.ToString().Contains(search));
                }

                int totalCount = await query.CountAsync();

                bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                query = sortBy?.ToLowerInvariant() switch
                {
                    "orderid" or "id" => desc ? query.OrderByDescending(o => o.OrderId) : query.OrderBy(o => o.OrderId),
                    "customername" or "customer" => desc ? query.OrderByDescending(o => o.User!.FullName) : query.OrderBy(o => o.User!.FullName),
                    "orderdate" or "date" => desc ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
                    "totalamount" or "amount" => desc ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
                    "status" => desc ? query.OrderByDescending(o => o.Status) : query.OrderBy(o => o.Status),
                    _ => desc ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
                };

                var data = await query
                    .Skip((Math.Max(1, pageNumber) - 1) * Math.Max(1, pageSize))
                    .Take(Math.Max(1, pageSize))
                    .ToListAsync();

                return new PagedResult<Order>
                {
                    Data = data,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving paginated orders.", ex);
            }
        }
    }
}