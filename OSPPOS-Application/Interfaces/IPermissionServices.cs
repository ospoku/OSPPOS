using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Data;
using OSPPOS.Helpers;
using OSPPOS.Models;
using OSPPOS.Services;
using OSPPOS.ViewModels;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Web;


namespace OSPPOS_Application.Interfaces
{
    public interface IPermissionServices
    {



        public Task<int> AddUser();




        public Task<int> EditUser();
     

        public IActionResult DetailUser(string Id)
        {
            return ViewComponent(nameof(DetailUser), Id);
        }
        public IActionResult DeleteUser()
        {
            return ViewComponent(nameof(DeleteUser));
        }
        [HttpPost]
        public async Task<IActionResult> EditUserAsync(string Id, EditUserVM editUserVM)
        {
            // Get the user by Id
            var searchUser = await usm.FindByIdAsync(Id);
            if (searchUser == null)
                return NotFound();

            // Update system-level fields only (admin-level edits)
            searchUser.Email = editUserVM.Email;
            searchUser.EmailConfirmed = editUserVM.EmailConfirmed;       // Checkbox
            searchUser.PhoneNumber = editUserVM.PhoneNumber;             // System phone number
            searchUser.UserName = editUserVM.Username;
            searchUser.LockoutEnabled = !editUserVM.IsActive;            // Deactivate / Activate account
            searchUser.LockoutEnd = editUserVM.IsActive ? null : DateTimeOffset.MaxValue;

           // Example

            // Apply updates
            var updateResult = await usm.UpdateAsync(searchUser);
            if (!updateResult.Succeeded)
            {
                // handle errors, maybe add ModelState errors
                TempData["Error"] = "Failed to update user.";
                return View("Users");
            }

            // Handle Roles (if changed)
            var currentRoles = await usm.GetRolesAsync(searchUser);
            if (currentRoles.SingleOrDefault() != editUserVM.ApplicationRoleId)
            {
                await usm.RemoveFromRolesAsync(searchUser, currentRoles);
                if (!string.IsNullOrEmpty(editUserVM.ApplicationRoleId))
                {
                    await usm.AddToRoleAsync(searchUser, editUserVM.ApplicationRoleId);
                }
            }

            // Handle Reset Password
            if (!string.IsNullOrEmpty(editUserVM.ResetPassword))
            {
                var token = await usm.GeneratePasswordResetTokenAsync(searchUser);
                await usm.ResetPasswordAsync(searchUser, token, editUserVM.ResetPassword);
            }

            // TODO: Handle Permissions (if your system supports claims/permissions)
            // await UpdateUserPermissions(searchUser, editUserVM.SelectedPermissions);

            TempData["Success"] = "User successfully updated.";
            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult ViewPermissions()
        {
            return ViewComponent(nameof(ViewPermissions));
        }
        public IActionResult ManageUserRoles(string Id)
        {

            return ViewComponent(nameof(ManageUserRoles), Id);
        }

 
     
 
        public IActionResult ViewUserRoles()
        {
            return ViewComponent(nameof(ViewUserRoles));
        }

        public IActionResult ViewRoles()
        {
            return ViewComponent(nameof(ViewRoles));
        }

        public IActionResult AddRole()
        {
            return ViewComponent(nameof(AddRole));
        }


   
    

        public Task<int> AddPermission();
      
        


    }
}