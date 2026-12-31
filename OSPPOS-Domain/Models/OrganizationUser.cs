using OSPPOS_Domain.Models;

namespace OSPPOS.Models
{
    public class OrganizationUser
    {
        public int OrganizationUserId { get; set; }

        public int OrganizationId { get; set; }
        public string UserId { get; set; }

        public string Role { get; set; }

        public Organization Organization { get; set; }
        public AppUser User { get; set; }
    }
}
