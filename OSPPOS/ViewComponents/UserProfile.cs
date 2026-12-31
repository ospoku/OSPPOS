
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OSPPOS_Domain.Models;

namespace OSPPOS.ViewComponents
{
    public class UserProfile(UserManager<AppUser>userManager): Microsoft.AspNetCore.Mvc.ViewComponent
    {
        public readonly UserManager<AppUser> usm = userManager;
        public IViewComponentResult Invoke()
        {

            




            return View();
        }
    }
}
