using Microsoft.AspNetCore.Identity;

namespace OSPPOS_Domain.Models
{
    public class    AppUser : IdentityUser
    {
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }

        public string Fullname
        {
            get
            {
                return Firstname
                    + "  "
                    + Lastname;
            }
        }
        public bool IsDeleted { get; set; }
        public string? DepartmentId { get; set; }
        public string? RankId { get; set; }
        public byte[]? Picture { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //    public ICollection<StockBatch> StockBatches { get; set; } = [];
    //    public ICollection<SaleOrder> SaleOrders { get; set; } = [];
    //    public ICollection<Payment> Payments { get; set; } = [];
    }


}

    

