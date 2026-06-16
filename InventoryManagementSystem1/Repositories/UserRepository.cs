using System;
using System.Threading.Tasks;
using InventoryManagementSystem1.Data;
using InventoryManagementSystem1.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem1.Repositories
{
    public class UserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            try
            {
                return await _context.Users.FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.PasswordHash == password &&
                    x.IsActive);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during the login database query.", ex);
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                return await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the user with email: {email}.", ex);
            }
        }

        public async Task AddUserAsync(User user)
        {
            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // This will often catch unique constraint violations, such as duplicate email addresses
                throw new Exception("A database error occurred while creating the user account. Ensure the email address is not already in use.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred while adding the user.", ex);
            }
        }
    }
}