using Microsoft.AspNetCore.Identity;
using OSPPOS_Application.Interfaces;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Domain.Models;
using System.Web.Mvc;


namespace OSPPOS_Application.Services
{
    [Authorize(Roles = "SuperAdmin")]
    public class SettingsServices(XContext context, INotyfService notyfService, UserManager<AppUser> userManager, IEntityService entityService) 
    {
        public readonly XContext dcx = context;
        public readonly INotyfService notyf = notyfService;
        public readonly UserManager<AppUser> usm = userManager;
        public readonly IEntityService entityServ = entityService;

   
        public ActionResult SystemSetup()
        {
            return ViewComponent(nameof(SystemSetup));
        }

    }


}







