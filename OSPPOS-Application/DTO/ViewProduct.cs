using OSPPOS_Domain.Models;



namespace OSPPOS_Application.DTO
{
    public class ViewProductVM
    {

        public List<Product> Products { get; set; }
        public bool CanEdit { get; set; }
        public bool CanPrint { get; set; }
    }
}



