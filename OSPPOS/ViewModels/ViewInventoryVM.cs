using OSPPOS_Domain.Models;




namespace OSPPOS.ViewModels
{
    public class ViewInventoryVM
    {
        public List<Product> Products
        {
            get; set;
        }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
      
    }
}




