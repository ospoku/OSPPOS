using OSPPOS.Models;
using OSPPOS_Application.DTO;




namespace OSPPOS.ViewModels
{
    public class EditSupplierDTO
    {
        public int? CustomerId { get; set; }
        public string? WalkInCustomerName { get; set; }
       
        public DateTime? DueDate { get; set; }
        public string? Notes { get; set; }
        public decimal DiscountPercent { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public List<SaleItemDTO> Items { get; set; } = [];

        // For initial cash payment
        public decimal CashReceived { get; set; } = 0;
    
        public string? PaymentReference { get; set; }
    }
}




