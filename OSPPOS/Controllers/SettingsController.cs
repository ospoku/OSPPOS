using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Identity;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Domain.Models;


namespace OSPPOS.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SettingsController(XContext context, INotyfService notyfService, UserManager<AppUser> userManager) : Controller
    {
        public readonly XContext dcx = context;
        public readonly INotyfService notyf = notyfService;
        public readonly UserManager<AppUser> usm = userManager;
   

   
        public IActionResult SystemSetup()
        {
            return ViewComponent(nameof(SystemSetup));
        }

    }


}







