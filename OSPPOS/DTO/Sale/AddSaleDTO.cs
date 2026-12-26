using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OSPPOS.DTO.Sale
{
    public class AddSaleDTO
    {    // Select Lists
        public DateTime SaleDate { get; set; }
        public DateTime DueDate { get; set; }
   
  
        // Product Details
    
        public int CustomerId { get; set; }

        public List<AddSaleItemDTO> Items { get; set; } = [];
        public string? Notes { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public decimal Discount { get; set; }
       public string WalkInCustomer { get; set; } = string.Empty;

       

    }
}
