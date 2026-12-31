
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Models;
using OSPPOS_Application.Interfaces;
using System.Security.Claims;

namespace OSPPOS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountApi(
        IAccountServices accountServices,
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager) : ControllerBase
    {
        private readonly IAccountServices _accountServices = accountServices;
        private readonly SignInManager<AppUser> sim = signInManager;
        private readonly UserManager<AppUser> usm = userManager;


        // GET: api/AccountApi/users
        [Authorize]
        [HttpGet("users")]
        public async Task<IActionResult> ViewUsers()
        {
            var users = await _accountServices.ViewUsers();

            return Ok(users);
        }


        // GET: api/AccountApi/users/{id}
        [Authorize]
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _accountServices.GetUser(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            return Ok(user);
        }


        // POST: api/AccountApi/users
        [Authorize]
        [HttpPost("users")]
        public async Task<IActionResult> AddUser(
            [FromBody] AddUserRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = model.Username,
                Email = model.Email,
                Firstname = model.Firstname,
                Lastname = model.Lastname,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _accountServices.AddUser(
                user,
                model.Password);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Unable to create user.",
                    errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new
            {
                message = "User created successfully."
            });
        }


        // PUT: api/AccountApi/users/{id}
        [Authorize]
        [HttpPut("users/{id}")]
        public async Task<IActionResult> EditUser(
            string id,
            [FromBody] EditUserRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _accountServices.GetUser(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _accountServices.UpdateUser(user);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Unable to update user.",
                    errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new
            {
                message = "User updated successfully."
            });
        }


        // DELETE: api/AccountApi/users/{id}
        [Authorize]
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _accountServices.GetUser(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            var result = await _accountServices.DeleteUser(id);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Unable to delete user.",
                    errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new
            {
                message = "User deleted successfully."
            });
        }


        // POST: api/AccountApi/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await sim.PasswordSignInAsync(
                model.Username,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var user = await usm.FindByNameAsync(model.Username);

            return Ok(new
            {
                message = "Login successful.",
                user = new
                {
                    user!.Id,
                    user.UserName,
                    user.Email,
                    user.Firstname,
                    user.Lastname
                }
            });
        }


        // POST: api/AccountApi/logout
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _accountServices.LogoutAsync();

            return Ok(new
            {
                message = "Logout successful."
            });
        }


        // GET: api/AccountApi/profile
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> UserProfile()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _accountServices.GetUser(userId);

            if (user == null)
                return NotFound(new
                {
                    message = "User profile not found."
                });

            return Ok(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.Firstname,
                user.Lastname,
                user.PhoneNumber,
                Picture = user.Picture == null
                    ? null
                    : Convert.ToBase64String(user.Picture)
            });
        }


        // PUT: api/AccountApi/profile
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> EditProfile(
            [FromBody] EditProfileRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _accountServices.GetUser(userId);

            if (user == null)
                return NotFound(new
                {
                    message = "User profile not found."
                });

            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            user.PhoneNumber = model.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(model.PictureBase64))
            {
                try
                {
                    user.Picture = Convert.FromBase64String(
                        model.PictureBase64);
                }
                catch (FormatException)
                {
                    return BadRequest(new
                    {
                        message = "Invalid picture data."
                    });
                }
            }

            var result = await _accountServices.UpdateUser(user);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Unable to update profile.",
                    errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new
            {
                message = "Profile updated successfully."
            });
        }


        // DELETE: api/AccountApi/profile/photo
        [Authorize]
        [HttpDelete("profile/photo")]
        public async Task<IActionResult> DeletePhoto()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _accountServices.GetUser(userId);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            user.Picture = null;

            var result = await _accountServices.UpdateUser(user);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Unable to delete profile photo."
                });

            return Ok(new
            {
                message = "Profile photo deleted successfully."
            });
        }


        // POST: api/AccountApi/verify-email
        [AllowAnonymous]
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyEmailRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId) ||
                string.IsNullOrWhiteSpace(model.Token))
            {
                return BadRequest(new
                {
                    message = "Invalid verification details."
                });
            }

            var user = await usm.FindByIdAsync(model.UserId);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            var result = await usm.ConfirmEmailAsync(
                user,
                model.Token);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Email verification failed.",
                    errors = result.Errors.Select(e => e.Description)
                });

            return Ok(new
            {
                message = "Email successfully verified."
            });
        }


        // POST: api/AccountApi/forgot-password
        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
                return BadRequest(new
                {
                    message = "Email is required."
                });

            var user = await usm.FindByEmailAsync(model.Email);

            // Do not reveal whether an email address has an account.
            if (user == null)
                return Ok(new
                {
                    message = "If the account exists, password reset instructions will be sent."
                });

            var token = await usm.GeneratePasswordResetTokenAsync(user);

            // Integrate your email service here to send the reset link/token.
            // Do not return the token in a production API response.

            return Ok(new
            {
                message = "If the account exists, password reset instructions will be sent."
            });
        }
    }


    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public class AddUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class EditUserRequest
    {
        public string? Email { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class EditProfileRequest
    {
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PictureBase64 { get; set; }
    }

    public class VerifyEmailRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
