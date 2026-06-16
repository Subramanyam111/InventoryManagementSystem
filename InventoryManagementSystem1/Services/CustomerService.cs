using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Repositories;

namespace InventoryManagementSystem1.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _customerRepository;

        public CustomerService(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<User>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllCustomersAsync();
        }

        public async Task<User?> GetCustomerByIdAsync(int id)
        {
            return await _customerRepository.GetCustomerByIdAsync(id);
        }

        public async Task ToggleCustomerStatusAsync(int id)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(id);
            if (customer != null)
            {
                customer.IsActive = !customer.IsActive;
                await _customerRepository.UpdateCustomerAsync(customer);
            }
        }

        public async Task<PagedResult<User>> GetCustomersPagedAsync(
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder,
            string? search)
        {
            return await _customerRepository.GetCustomersPagedAsync(
                pageNumber,
                pageSize,
                sortBy,
                sortOrder,
                search);
        }
    }
}
