using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Repositories;

namespace InventoryManagementSystem1.Services
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;

        public OrderService(OrderRepository orderRepository, ProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _orderRepository.GetOrdersByUserIdAsync(userId);
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _orderRepository.GetOrderByIdAsync(orderId);
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _orderRepository.CreateOrderAsync(order);
        }

        public async Task<(bool Success, string ErrorMessage)> ApproveOrderAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return (false, "Order not found.");
            }

            if (order.Status != "Pending")
            {
                return (false, $"Order is already in '{order.Status}' status.");
            }

            // 1. Validate Stock first
            foreach (var detail in order.OrderDetails)
            {
                var product = await _productRepository.GetProductByIdAsync(detail.ProductId);
                if (product == null)
                {
                    return (false, $"Product with ID {detail.ProductId} not found.");
                }

                if (product.Quantity < detail.Quantity)
                {
                    return (false, $"Insufficient stock for '{product.ProductName}'. Available: {product.Quantity}, Requested: {detail.Quantity}.");
                }
            }

            // 2. Subtract stock and update status
            foreach (var detail in order.OrderDetails)
            {
                var product = await _productRepository.GetProductByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.Quantity -= detail.Quantity;
                    await _productRepository.UpdateProductAsync(product);
                }
            }

            order.Status = "Approved";
            await _orderRepository.UpdateOrderAsync(order);

            return (true, string.Empty);
        }

        public async Task RejectOrderAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order != null && order.Status == "Pending")
            {
                order.Status = "Rejected";
                await _orderRepository.UpdateOrderAsync(order);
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
            return await _orderRepository.GetOrdersPagedAsync(
                pageNumber,
                pageSize,
                sortBy,
                sortOrder,
                search,
                filterUserId);
        }
    }
}
