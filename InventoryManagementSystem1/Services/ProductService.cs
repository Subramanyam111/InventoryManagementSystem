using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Repositories;

namespace InventoryManagementSystem1.Services
{
    public class ProductService
    {
        private readonly ProductRepository _productRepository;

        public ProductService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllProductsAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetProductByIdAsync(id);
        }

        public async Task AddProductAsync(Product product)
        {
            await _productRepository.AddProductAsync(product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _productRepository.UpdateProductAsync(product);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _productRepository.DeleteProductAsync(id);
        }

        public async Task<bool> HasOrdersAsync(int productId)
        {
            return await _productRepository.HasOrdersAsync(productId);
        }

        public async Task<PagedResult<Product>> GetProductsPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search,
            string Role)
        {
            return await _productRepository.GetProductsPagedAsync(
                pageNumber,
                pageSize,
                sortBy,
                sortOrder,
                search,
                Role);
        }
    }
}
