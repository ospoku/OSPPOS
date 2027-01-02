using Microsoft.AspNetCore.Identity;
using OSPPOS_Application.Interfaces;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Domain.Models;
using Microsoft.AspNetCore.Authorization;


namespace OSPPOS_Application.Services
{
    [Authorize(Roles = "SuperAdmin")]
    public class SettingsServices(XContext context,  UserManager<AppUser> userManager, IEntityService entityService) 
    {
        public readonly XContext dcx = context;
     
        public readonly UserManager<AppUser> usm = userManager;
        public readonly IEntityService entityServ = entityService;

 

    }


}







