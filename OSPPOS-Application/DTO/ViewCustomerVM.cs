using OSPPOS_Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace OSPPOS_Application.DTO
{
    public class ViewCustomerVM
    {
        public int CustomerId { get; set; }

        public  string Name { get; set; } = string.Empty;
        [Required]
        public required string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? TaxNumber { get; set; }
        public decimal CreditLimit { get; set; } = 0;
        public bool AllowCredit { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public ICollection<Payment> Payments { get; set; } = [];
        public ICollection <Sale> Sales { get; set; } = [];
        // Computed
  
    }


}





