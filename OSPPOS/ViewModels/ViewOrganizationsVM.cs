namespace OSPPOS.ViewModels
{
    public class ViewOrganizationsVM
    {
        public string BusinessName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public byte[] Logo { get; set; }
        public string TaxNumber { get; set; }
        public int OrganizationId { get;  set; }
        public bool IsActive { get; set; }
        public bool CanPrint { get; set; }
        public bool CanEdit { get; set; }
        public Guid PublicId { get; set; }
    }
}
