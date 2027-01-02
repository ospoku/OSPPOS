using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OSPPOS_Domain.Models
{
  
    public class Payment :TableAudit
    {
      [Key]
            public int Id { get; set; }

            public int? CustomerId { get; set; }

            public Customer? Customer { get; set; }
            public decimal Amount { get; set; }
       
        public int PaymentMethodId { get; set; }
        [ForeignKey("PaymentMethodId")]
        public PaymentMethod PaymentMethod { get; set; }   // enum (Cash, MoMo, Card, Bank)

            public string? Reference { get; set; }      // MoMo / bank ref
            public string? Notes { get; set; }

            public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
            public int OrderId { get; set; }
      

    }


    }



