namespace OSPPOS_Application.DTO
{
    public class AddSupplierDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = null!;
                public string Email {  get; set; } = string.Empty;
                public string Address { get; set; }= string.Empty;
                public bool IsActive { get; set; }=false;

    }
}




