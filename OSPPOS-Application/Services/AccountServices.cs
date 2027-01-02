
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Services
{
    public class AccountServices(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager) : IAccountServices
    {
        private readonly UserManager<AppUser> usm = userManager;
        private readonly SignInManager<AppUser> sim = signInManager;

        // LOGIN
        public async Task<SignInResult> LoginAsync(LoginDTO loginVM)
        {
            return await sim.PasswordSignInAsync(
                loginVM.Username,
                loginVM.Password,
                loginVM.RememberMe,
                lockoutOnFailure: false);
        }

        // LOGOUT
        public async Task LogoutAsync()
        {
            await sim.SignOutAsync();
        }

        // ADD USER
        public async Task<IdentityResult> AddUser(
            AppUser user, string password)
        {
            return await usm.CreateAsync(user, password);
        }

        // UPDATE USER
        public async Task<IdentityResult> UpdateUser(AppUser user)
        {
            return await usm.UpdateAsync(user);
        }

        // DELETE USER
        public async Task<IdentityResult> DeleteUser(string userId)
        {
            var user = await usm.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return await usm.DeleteAsync(user);
        }

        // VIEW USERS
        public async Task<List<AppUser>> ViewUsers()
        {
            return await usm.Users
                .AsNoTracking()
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        // GET USER
        public async Task<AppUser?> GetUser(string userId)
        {
            return await usm.FindByIdAsync(userId);
        }

        // GET USER BY EMAIL
        public async Task<AppUser?> GetUserByEmail(string email)
        {
            return await usm.FindByEmailAsync(email);
        }

        // UPDATE PROFILE
        public async Task<IdentityResult> UpdateProfileAsync(
            string userId,
            EditProfileDTO editProfileVM,
            byte[]? picture = null)
        {
            var user = await usm.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            user.Firstname = editProfileVM.Firstname;
            user.Lastname = editProfileVM.Lastname;
            user.PhoneNumber = editProfileVM.Telephone;

            if (picture != null)
                user.Picture = picture;

            return await usm.UpdateAsync(user);
        }

        // DELETE PROFILE PHOTO
        public async Task<IdentityResult> DeletePhotoAsync(string userId)
        {
            var user = await usm.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            user.Picture = null;

            return await usm.UpdateAsync(user);
        }

        // VERIFY EMAIL
        public async Task<IdentityResult> VerifyEmailAsync(
            string userId, string token)
        {
            var user = await usm.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return await usm.ConfirmEmailAsync(user, token);
        }

        // GENERATE EMAIL VERIFICATION TOKEN
        public async Task<string?> GenerateEmailConfirmationTokenAsync(
            string email)
        {
            var user = await usm.FindByEmailAsync(email);

            if (user == null || user.EmailConfirmed)
                return null;

            return await usm.GenerateEmailConfirmationTokenAsync(user);
        }

        // CHECK EMAIL CONFIRMATION
        public async Task<bool> IsEmailConfirmedAsync(string email)
        {
            var user = await usm.FindByEmailAsync(email);

            return user?.EmailConfirmed ?? false;
        }

     
    }
}
