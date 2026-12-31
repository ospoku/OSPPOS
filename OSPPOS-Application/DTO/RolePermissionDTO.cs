using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace OSPPOS.ViewModels
{
    public class RolePermissionDTO
    {
        
     
        public string RoleId { get; set; }
        public string RoleName {  get; set; }
        public IList<RoleClaimsDTO> RoleClaims { get; set; }
        public List<string>? SelectedClaimValues { get; set; }

        // NEW grouped list for UI table
        public List<ModulePermissionDTO> ModulePermissions { get; set; }
    }

}
