using OSPPOS.ViewModels;

namespace OSPPOS_Application.DTO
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
