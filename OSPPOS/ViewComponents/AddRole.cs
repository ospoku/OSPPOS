using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Domain.Models;

namespace OSPPOS.ViewComponents
{
    public class AddRole(XContext xContext, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : ViewComponent
    {
        public readonly XContext ctx = xContext;
        public readonly UserManager<AppUser> usm = userManager;
        public readonly RoleManager<AppRole> rmg = roleManager;

        public IViewComponentResult Invoke()
        {
            AddRoleVM addRoleVM = new()
            {


            };
            return View(addRoleVM);
        }

    }
}
