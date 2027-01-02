using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;

namespace OSPPOS.ViewModels
{
    public class EditSaleDTO
    {
        public int? CustomerId { get; set; }
        public string? WalkInCustomerName { get; set; }
        public int SaleTypeId { get; set; } 
        public DateTime? DueDate { get; set; }
        public string? Notes { get; set; }
        public decimal DiscountPercent { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public List<SaleItemDTO> Items { get; set; } = [];

        // For initial cash payment
        public decimal CashReceived { get; set; } = 0;
        public PaymentMethod PaymentMethod { get; set; } 
        public string? PaymentReference { get; set; }
        public DateTime SaleDate { get; internal set; }
        public decimal TotalAmount { get; internal set; }
        public object InvoiceNumber { get; internal set; }
        public int Id { get; internal set; }
        public object Tax { get; internal set; }

  
    }
}




