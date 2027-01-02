
using Microsoft.AspNetCore.Identity;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Interfaces
{
    public interface IAccountServices
    {
        // Authentication
        Task<SignInResult> LoginAsync(LoginDTO loginVM);
        Task LogoutAsync();

        // User management
        Task<IdentityResult> AddUser(AppUser user, string password);
        Task<IdentityResult> UpdateUser(AppUser user);
        Task<IdentityResult> DeleteUser(string userId);
        Task<List<AppUser>> ViewUsers();

        // Retrieve users
        Task<AppUser?> GetUser(string userId);
        Task<AppUser?> GetUserByEmail(string email);

        // Profile management
        Task<IdentityResult> UpdateProfileAsync(
            string userId,
            EditProfileDTO editProfileVM,
            byte[]? picture = null);

        Task<IdentityResult> DeletePhotoAsync(string userId);

        // Email verification
        Task<IdentityResult> VerifyEmailAsync(
            string userId,
            string token);

        Task<string?> GenerateEmailConfirmationTokenAsync(string email);

        Task<bool> IsEmailConfirmedAsync(string email);
    }
}
