using System.Threading.Tasks;
using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Repositories;

namespace InventoryManagementSystem1.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            return await _userRepository.LoginAsync(email, password);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }

        public async Task RegisterCustomerAsync(User user)
        {
            user.Role = "Customer";
            user.IsActive = true;
            user.CreatedDate = System.DateTime.Now;
            await _userRepository.AddUserAsync(user);
        }
    }
}
