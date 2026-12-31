
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Helpers;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.Services;
using OSPPOS_Domain.Models;

namespace OSPPOS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionAPI(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        SignInManager<AppUser> signInManager,
        EntityService entityService,
        IDataProtectionProvider dataProvider) : ControllerBase
    {
        private readonly UserManager<AppUser> usm = userManager;
        private readonly RoleManager<AppRole> rol = roleManager;
        private readonly SignInManager<AppUser> sim = signInManager;
        private readonly EntityService ens = entityService;

        private readonly IDataProtector protector =
            dataProvider.CreateProtector("IdProtector");


        // GET: api/PermissionApi/users
        [HttpGet("users")]
        public async Task<IActionResult> ViewUsers()
        {
            var users = usm.Users.ToList();

            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await usm.GetRolesAsync(user);

                result.Add(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.PhoneNumber,
                    user.Firstname,
                    user.Lastname,
                    user.EmailConfirmed,
                    IsActive = user.LockoutEnd == null ||
                               user.LockoutEnd <= DateTimeOffset.UtcNow,
                    Roles = roles
                });
            }

            return Ok(result);
        }


        // GET: api/PermissionApi/users/{id}
        [HttpGet("users/{id}")]
        public async Task<IActionResult> DetailUser(string id)
        {
            var user = await usm.FindByIdAsync(id);

            if (user == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            var roles = await usm.GetRolesAsync(user);

            return Ok(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.PhoneNumber,
                user.Firstname,
                user.Lastname,
                user.EmailConfirmed,
                user.LockoutEnabled,
                user.LockoutEnd,
                Roles = roles
            });
        }


        // POST: api/PermissionApi/users
        [HttpPost("users")]
        public async Task<IActionResult> AddUser(
            [FromBody] AddUserVM addUserVM)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            AppRole? role = null;

            // Validate the selected role before creating the user.
            if (!string.IsNullOrEmpty(addUserVM.ApplicationRoleId))
            {
                role = await rol.FindByIdAsync(
                    addUserVM.ApplicationRoleId);

                if (role == null)
                    return BadRequest(new
                    {
                        message = "Selected role does not exist."
                    });
            }

            var newUser = new AppUser
            {
                UserName = addUserVM.Username,
                Email = addUserVM.Email,
                PhoneNumber = addUserVM.Telephone,
                Firstname = addUserVM.Firstname,
                Lastname = addUserVM.Lastname
            };

            var createResult = await usm.CreateAsync(
                newUser,
                addUserVM.Password);

            if (!createResult.Succeeded)
                return BadRequest(new
                {
                    message = "User creation failed.",
                    errors = createResult.Errors.Select(
                        e => e.Description)
                });

            // Assign the selected role.
            if (role != null)
            {
                var roleResult = await usm.AddToRoleAsync(
                    newUser,
                    role.Name!);

                if (!roleResult.Succeeded)
                {
                    // Roll back user creation if role assignment fails.
                    await usm.DeleteAsync(newUser);

                    return BadRequest(new
                    {
                        message = "User was created but role assignment failed.",
                        errors = roleResult.Errors.Select(
                            e => e.Description)
                    });
                }
            }

            return CreatedAtAction(
                nameof(DetailUser),
                new { id = newUser.Id },
                new
                {
                    message = "New user created successfully.",
                    userId = newUser.Id
                });
        }


        // PUT: api/PermissionApi/users/{id}
        [HttpPut("users/{id}")]
        public async Task<IActionResult> EditUser(
            string id,
            [FromBody] EditUserVM editUserVM)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var searchUser = await usm.FindByIdAsync(id);

            if (searchUser == null)
                return NotFound(new
                {
                    message = "User not found."
                });

            AppRole? selectedRole = null;

            if (!string.IsNullOrEmpty(
                editUserVM.ApplicationRoleId))
            {
                selectedRole = await rol.FindByIdAsync(
                    editUserVM.ApplicationRoleId);

                if (selectedRole == null)
                    return BadRequest(new
                    {
                        message = "Selected role does not exist."
                    });
            }

            // Update user details.
            searchUser.Email = editUserVM.Email;
            searchUser.EmailConfirmed = editUserVM.EmailConfirmed;
            searchUser.PhoneNumber = editUserVM.PhoneNumber;
            searchUser.UserName = editUserVM.Username;

            // Keep the account enabled for lockout management.
            searchUser.LockoutEnabled = true;
            searchUser.LockoutEnd = editUserVM.IsActive
                ? null
                : DateTimeOffset.MaxValue;

            var updateResult = await usm.UpdateAsync(searchUser);

            if (!updateResult.Succeeded)
                return BadRequest(new
                {
                    message = "Failed to update user.",
                    errors = updateResult.Errors.Select(
                        e => e.Description)
                });

            // Update user role.
            var currentRoles = await usm.GetRolesAsync(searchUser);

            if (selectedRole == null)
            {
                if (currentRoles.Any())
                {
                    var removeResult = await usm.RemoveFromRolesAsync(
                        searchUser,
                        currentRoles);

                    if (!removeResult.Succeeded)
                        return BadRequest(new
                        {
                            message = "Failed to remove existing roles.",
                            errors = removeResult.Errors.Select(
                                e => e.Description)
                        });
                }
            }
            else if (!currentRoles.Contains(selectedRole.Name!))
            {
                if (currentRoles.Any())
                {
                    var removeResult = await usm.RemoveFromRolesAsync(
                        searchUser,
                        currentRoles);

                    if (!removeResult.Succeeded)
                        return BadRequest(new
                        {
                            message = "Failed to update user roles."
                        });
                }

                var addResult = await usm.AddToRoleAsync(
                    searchUser,
                    selectedRole.Name!);

                if (!addResult.Succeeded)
                    return BadRequest(new
                    {
                        message = "Failed to assign selected role.",
                        errors = addResult.Errors.Select(
                            e => e.Description)
                    });
            }

            // Reset password when a new password is supplied.
            if (!string.IsNullOrWhiteSpace(
                editUserVM.ResetPassword))
            {
                var token =
                    await usm.GeneratePasswordResetTokenAsync(
                        searchUser);

                var passwordResult = await usm.ResetPasswordAsync(
                    searchUser,
                    token,
                    editUserVM.ResetPassword);

                if (!passwordResult.Succeeded)
                    return BadRequest(new
                    {
                        message = "Password reset failed.",
                        errors = passwordResult.Errors.Select(
                            e => e.Description)
                    });
            }

            return Ok(new
            {
                message = "User successfully updated."
            });
        }


        // GET: api/PermissionApi/roles
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("roles")]
        public IActionResult ViewRoles()
        {
            var roles = rol.Roles.Select(r => new
            {
                r.Id,
                r.Name,
                r.Rolename,
                r.Description
            }).ToList();

            return Ok(roles);
        }


        // POST: api/PermissionApi/roles
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("roles")]
        public async Task<IActionResult> AddRole(
            [FromBody] AddRoleVM addRoleVM)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var appRole = new AppRole
            {
                Rolename = addRoleVM.Name,
                Name = addRoleVM.Name,
                Description = addRoleVM.Description
            };

            var result = await rol.CreateAsync(appRole);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = "Role creation failed.",
                    errors = result.Errors.Select(
                        e => e.Description)
                });

            return Ok(new
            {
                message = "Role created successfully.",
                roleId = appRole.Id
            });
        }


        // GET: api/PermissionApi/roles/{id}/permissions
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("roles/{id}/permissions")]
        public async Task<IActionResult> ManageRolePermissions(string id)
        {
            try
            {
                var roleId = protector.Unprotect(id);
                var role = await rol.FindByIdAsync(roleId);

                if (role == null)
                    return NotFound(new
                    {
                        message = "Role not found."
                    });

                var claims = await rol.GetClaimsAsync(role);

                return Ok(new
                {
                    role.Id,
                    role.Name,
                    Permissions = claims.Select(c => new
                    {
                        c.Type,
                        c.Value
                    })
                });
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return BadRequest(new
                {
                    message = "Invalid protected role ID."
                });
            }
        }


        // PUT: api/PermissionApi/roles/{id}/permissions
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("roles/{id}/permissions")]
        public async Task<IActionResult> ManageRolePermissions(
            string id,
            [FromBody] RolePermissionVM model)
        {
            try
            {
                var roleId = protector.Unprotect(id);
                var role = await rol.FindByIdAsync(roleId);

                if (role == null)
                    return NotFound(new
                    {
                        message = "Role not found."
                    });

                var claims = await rol.GetClaimsAsync(role);

                // Remove existing permission claims.
                foreach (var claim in claims)
                {
                    var removeResult = await rol.RemoveClaimAsync(
                        role,
                        claim);

                    if (!removeResult.Succeeded)
                        return BadRequest(new
                        {
                            message = "Failed to remove existing permissions."
                        });
                }

                // Add selected permission claims.
                var selectedClaims =
                    model.SelectedClaimValues?.ToList() ?? [];

                foreach (var claim in selectedClaims.Distinct())
                {
                    await rol.AddPermissionClaim(role, claim);
                }

                // Refresh the sign-in for users assigned to this role.
                if (!string.IsNullOrEmpty(role.Name))
                {
                    var usersInRole = await usm.GetUsersInRoleAsync(
                        role.Name);

                    foreach (var user in usersInRole)
                    {
                        await sim.RefreshSignInAsync(user);
                    }
                }

                return Ok(new
                {
                    message = "Role permissions successfully updated."
                });
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return BadRequest(new
                {
                    message = "Invalid protected role ID."
                });
            }
        }


        // GET: api/PermissionApi/users/{id}/roles
        [HttpGet("users/{id}/roles")]
        public async Task<IActionResult> ManageUserRoles(string id)
        {
            try
            {
                var userId = protector.Unprotect(id);
                var user = await usm.FindByIdAsync(userId);

                if (user == null)
                    return NotFound(new
                    {
                        message = "User not found."
                    });

                var currentRoles = await usm.GetRolesAsync(user);
                var allRoles = rol.Roles.ToList();

                return Ok(new
                {
                    user.Id,
                    user.UserName,
                    Roles = allRoles.Select(role => new
                    {
                        role.Id,
                        role.Name,
                        Selected = currentRoles.Contains(role.Name!)
                    })
                });
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return BadRequest(new
                {
                    message = "Invalid protected user ID."
                });
            }
        }


        // PUT: api/PermissionApi/users/{id}/roles
        [HttpPut("users/{id}/roles")]
        public async Task<IActionResult> ManageUserRoles(
            string id,
            [FromBody] ManageUserRolesVM model)
        {
            try
            {
                var userId = protector.Unprotect(id);
                var user = await usm.FindByIdAsync(userId);

                if (user == null)
                    return NotFound(new
                    {
                        message = "User not found."
                    });

                var selectedRoles = model.UserRoles
                    .Where(x => x.Selected)
                    .Select(x => x.RoleName)
                    .Distinct()
                    .ToList();

                // Validate all selected roles.
                foreach (var roleName in selectedRoles)
                {
                    if (!await rol.RoleExistsAsync(roleName))
                        return BadRequest(new
                        {
                            message = $"Role '{roleName}' does not exist."
                        });
                }

                var currentRoles = await usm.GetRolesAsync(user);

                var removeResult = await usm.RemoveFromRolesAsync(
                    user,
                    currentRoles);

                if (!removeResult.Succeeded)
                    return BadRequest(new
                    {
                        message = "Failed to remove existing roles."
                    });

                var addResult = await usm.AddToRolesAsync(
                    user,
                    selectedRoles);

                if (!addResult.Succeeded)
                    return BadRequest(new
                    {
                        message = "Failed to assign selected roles.",
                        errors = addResult.Errors.Select(
                            e => e.Description)
                    });

                await sim.RefreshSignInAsync(user);

                return Ok(new
                {
                    message = "User roles successfully updated."
                });
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return BadRequest(new
                {
                    message = "Invalid protected user ID."
                });
            }
        }


        // GET: api/PermissionApi/users/{id}/permissions
        [HttpGet("users/{id}/permissions")]
        public async Task<IActionResult> ManageUserPermissions(string id)
        {
            try
            {
                var userId = protector.Unprotect(id);
                var user = await usm.FindByIdAsync(userId);

                if (user == null)
                    return NotFound(new
                    {
                        message = "User not found."
                    });

                var claims = await usm.GetClaimsAsync(user);
                var roles = await usm.GetRolesAsync(user);

                var rolePermissions = new List<object>();

                foreach (var roleName in roles)
                {
                    var role = await rol.FindByNameAsync(roleName);

                    if (role == null)
                        continue;

                    var roleClaims = await rol.GetClaimsAsync(role);

                    rolePermissions.AddRange(
                        roleClaims.Select(c => new
                        {
                            Role = roleName,
                            c.Type,
                            c.Value
                        }));
                }

                return Ok(new
                {
                    user.Id,
                    user.UserName,
                    UserPermissions = claims.Select(c => new
                    {
                        c.Type,
                        c.Value
                    }),
                    RolePermissions = rolePermissions
                });
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return BadRequest(new
                {
                    message = "Invalid protected user ID."
                });
            }
        }


        // POST: api/PermissionApi/permissions
        [HttpPost("permissions")]
        public async Task<IActionResult> AddPermission(
            [FromBody] AddPermissionVM addPermissionVM)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Permission addThisPermission = new()
            {
                Action = addPermissionVM.ActionName,
                Module = addPermissionVM.ModuleName,
                Description = addPermissionVM.Description
            };

            bool result = await ens.AddEntityAsync(
                addThisPermission,
                User);

            if (!result)
                return BadRequest(new
                {
                    message = "An error occurred while creating the permission."
                });

            return Ok(new
            {
                message = "Permission successfully created."
            });
        }
    }
}
