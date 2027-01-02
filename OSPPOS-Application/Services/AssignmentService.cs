using Microsoft.AspNetCore.Identity;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;
using System.Security.Claims;

namespace OSPPOS_Application.Services
{
    public class IAssignmentService(UserManager<AppUser> userManager, XContext context)
    {
        private readonly UserManager<AppUser> usm = userManager;
      

        private readonly XContext dcx = context;

        public async Task<bool> AssignUsers<T>(T model, ClaimsPrincipal userClaims) where T : class
        {
            var userId = usm.GetUserId(userClaims);

            model.GetType().GetProperty("CreatedBy")?.SetValue(model, userId, null);
            model.GetType().GetProperty("CreatedDate")?.SetValue(model, DateTime.UtcNow);
            try
            {
                dcx.Set<T>().Add(model);
                if (await dcx.SaveChangesAsync(userId) > 0)
                { 
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
              
                return false;
            }
        }

    }
}

