using InventoryManagementSystem1.Models;
using InventoryManagementSystem1.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem1.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthApiController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userService.LoginAsync(
                model.Email ?? string.Empty,
                model.Password ?? string.Empty);

            if (user == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid Email or Password"
                });
            }

            HttpContext.Session.SetInt32(
                "UserId",
                user.UserId);

            HttpContext.Session.SetString(
                "UserName",
                user.FullName);

            HttpContext.Session.SetString(
                "Role",
                user.Role);

            return Ok(new
            {
                success = true,
                message = "Login Successful",
                role = user.Role
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _userService.GetUserByEmailAsync(model.Email);
            if (existing != null)
            {
                return Ok(new { success = false, message = "Email is already registered" });
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = model.Password
            };

            await _userService.RegisterCustomerAsync(user);

            return Ok(new { success = true, message = "Registration successful" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return Ok(new
            {
                success = true,
                message = "Logout Successful"
            });
        }
    }
}
