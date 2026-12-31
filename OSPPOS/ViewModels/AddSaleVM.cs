using Microsoft.AspNetCore.Mvc.Rendering;
using OSPPOS_Domain.Models;



namespace OSPPOS.ViewModels
{
    public class AddSaleVM
    {
        public int CustomerId { get; set; }
        
    
       
        public DateTime? DueDate { get; set; }
        public string? Notes { get; set; }
        public decimal DiscountPercent { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public List<SaleItemVM> Items { get; set; } = [];

        public string? PaymentReference { get; set; }
        public int PaymentStatusId {  get; set; }
        public SelectList Customers { get; set; }
        public List<CreditInfoVM> CreditInfo { get; set; } = [];
        public List<Product> Products { get; set; } = [];
       
  
        public decimal InitialPayment { get; set; } = 0;

        public OSPPOS_Domain.Enums.PaymentMethod PaymentMethod { get; set; }


 
           public SelectList PaymentMethods { get; set; }
        public DateTime? SaleDate { get; internal set; }
        public object InvoiceNumber { get; internal set; }
        public decimal TotalAmount { get; internal set; }
    }
}





