using System.Collections.Generic;

namespace OSPPOS.ViewModels
{
    public class UserPermissionVM
    {
        public string RoleId { get; set; }
        public IList<RoleClaimsDTO> RoleClaims { get; set; }
    }

}
