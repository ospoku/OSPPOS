using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using OSPPOS_Application.Interfaces;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;


namespace OSPPOS_Application.Services
{
    public class PermissionServices(XContext xContext, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, SignInManager<AppUser> signinmanager,  IEntityService entityService,  IDataProtectionProvider dataProvider)
    {
        public readonly XContext xct = xContext;
        public readonly UserManager<AppUser> usm = userManager;
        public readonly RoleManager<AppRole> rol = roleManager;
        public readonly SignInManager<AppUser> sim = signinmanager;
       
        public readonly IEntityService ens = entityService;
     
        public readonly IDataProtector protector = dataProvider.CreateProtector("IdProtector");

  
        


    }
}