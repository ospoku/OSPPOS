using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace OSPPOS_Domain.Models
{
        public class Sale : TableAudit
    {
        [Key]
            public int Id { get; set; }

            public string SaleNumber { get; set; }

            public DateTime SaleDate { get; set; }
          

            // Relationships
            public ICollection<SaleItem> SaleItems { get; set; } = [];
            public ICollection<Payment> Payments { get; set; } = [];

            // Discounts
            public decimal Discount { get; set; } = 0;
      

            // Core calculations
            public decimal SubTotal => SaleItems.Sum(i => i.LineTotal);

  

            public decimal TotalAmount => SubTotal - Discount;

            public decimal AmountPaid => Payments.Sum(p => p.Amount);

            public decimal AmountDue => TotalAmount - AmountPaid;
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? WalkInCustomerName { get; set; }
        public string? Notes { get; set; }
        [ForeignKey("PaymentMethodId")]
        public PaymentMethod PaymentMethod { get; set; }
        public int PaymentMethodId { get; set; }
        //public ICollection< SaleItem> SaleItems { get; set; }
        public string InvoiceNumber { get;  set; }
        public int Tax { get;  set; }
    }

        public class SaleItem:TableAudit
        {
            [Key]
            public int Id { get; set; }

            // Foreign key → Invoice
            public int InvoiceId { get; set; }
            public Sale Invoice { get; set; } = null!;

            // Product being sold
            public int ProductId { get; set; }
            public Product Product { get; set; } = null!;

            public string? Description { get; set; }

            public int Quantity { get; set; }

            public decimal UnitPrice { get; set; }

            // IMPORTANT: correct calculation
            public decimal LineTotal => Quantity * UnitPrice;

        public int Discount { get; set; }
    }
    }
