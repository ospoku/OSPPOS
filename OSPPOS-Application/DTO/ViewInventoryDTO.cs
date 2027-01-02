using OSPPOS_Domain.Models;




namespace OSPPOS_Application.DTO
{
    public class ViewInventoryDTO
    {
        public List<Product> Products
        {
            get; set;
        }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
      
    }
}




