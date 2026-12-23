namespace OSPPOS.ViewComponents
{
    public class ViewOrganizationsVM
    {
        public int OrganizationId { get; set; }
        public string? BusinessName { get; set; }
        public string?    Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? TaxNumber { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
