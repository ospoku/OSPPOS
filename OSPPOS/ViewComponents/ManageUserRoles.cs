using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;
using System.Web;

namespace OSPPOS.ViewComponents
{
    public class ManageUserRoles(XContext dContext, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,IDataProtectionProvider provider) : Microsoft.AspNetCore.Mvc.ViewComponent
    {
        public readonly XContext dcx = dContext;
        public readonly UserManager<AppUser> usm = userManager;
        public readonly RoleManager<AppRole> rol = roleManager;
        public readonly IDataProtector protector = provider.CreateProtector("IdProtector");
        public async Task<IViewComponentResult> InvokeAsync(string Id)
        {
            var viewModel = new List<UserRolesVM>();
            var decodedId = HttpUtility.UrlDecode(Id)?.Replace(" ", "+"); // sanitize
            var decryptedId = protector.Unprotect(decodedId);
            var user = await usm.FindByIdAsync(decryptedId);

            foreach (var role in rol.Roles.ToList())
            {
                var userRolesViewModel = new UserRolesVM
                {
                    RoleName = role.Name
                };
                if (await usm.IsInRoleAsync(user, role.Name))
                {
                    userRolesViewModel.Selected = true;
                }
                else
                {
                    userRolesViewModel.Selected = false;
                }
                viewModel.Add(userRolesViewModel);
            }
            var model = new ManageUserRolesVM()
            {
                UserId = @protector.Unprotect(Id),

                UserRoles = viewModel
            };
            return View(model);
        }
    }
}
