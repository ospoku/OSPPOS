namespace OSPPOS.ViewModels
{
   
        public class ModulePermissionDTO
        {
            public string Module { get; set; }
            public List<RoleClaimsDTO> Permissions { get; set; }
        }

    }
