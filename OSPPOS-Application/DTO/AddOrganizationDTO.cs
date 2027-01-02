namespace OSPPOS_Application.DTO
{
    public class AddOrganizationDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string EmailAddress { get; set; } public string PhoneNumberAddress { get; set;} = string.Empty;
        public string Website { get; set; } = string.Empty; public string WebsiteUrl { get; set;} = string.Empty;   
        public string GPS {  get; set; } = string.Empty;
       
    }
}
