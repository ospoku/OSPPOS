using System.ComponentModel.DataAnnotations;

namespace OSPPOS_Domain.Models
{
    public class Unit:TableAudit
    {
        [Key]
        public int UnitId { get; set; }
        public string Code { get; set; }
   
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Product> Products { get; set; } = [];
        public bool IsActive { get; internal set; }
    }
}
