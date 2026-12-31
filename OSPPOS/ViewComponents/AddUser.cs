using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Domain.Models;

namespace OSPPOS.ViewComponents
{
    public class AddUser(XContext PrintContext, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : Microsoft.AspNetCore.Mvc.ViewComponent
    {
        public readonly XContext prx = PrintContext;
        public readonly UserManager<AppUser> usm = userManager;
        public readonly RoleManager<AppRole> rmg = roleManager;

        public IViewComponentResult Invoke()
        {
            AddUserVM addUserVM = new AddUserVM()
            {
               
                ApplicationRoles = rmg.Roles.Select(r => new SelectListItem { Text = r.Name, Value = r.Id }).ToList(),
            };
            return View(addUserVM);
        }

    }
}
