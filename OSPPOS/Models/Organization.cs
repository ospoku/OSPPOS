using OSPPOS.Data;

namespace OSPPOS.Models
{
    public class Organization:TableAudit
    {
        public int OrganizationId { get; set; }
        public string PublicId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string?  Email { get; set; }
        public string? TaxNumber { get; set; }
        public bool IsActive { get; set; } = false;

    }
}
