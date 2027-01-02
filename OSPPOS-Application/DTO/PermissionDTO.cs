using Microsoft.AspNetCore.Mvc.Rendering;

namespace OSPPOS_Application.DTO
{
    public class PermissionDTO
    {
        public int PermissionId { get; set; }
        public string PublicId { get; set; } 
        public string RoleId { get; set; }
        public string Module { get; set; }
        public string Action { get; set; }
        
        public string Code { get; set; }
    

        // Add this property for UI selection
        public List <SelectListItem>AvailableClaims  { get; set; }
    }

}
