using Microsoft.EntityFrameworkCore;
using OSPPOS_Domain.Enums;
using OSPPOS_Domain.Models;

namespace OSPPOS_Infrastructure.Data
{
    public class XContext(DbContextOptions<XContext> options) : AuditableIdentityContext(options)
    {
        public DbSet<Message> Messages { get; set; }

      public DbSet<StockMovement> StockMovements { get; set; }

  
        public DbSet<OSPPOS.Models.PaymentStatus> PaymentStatuses { get; set; }
       public DbSet<OSPPOS_Domain.Models.SaleType> SaleTypes { get; set; } 
       public DbSet<Unit> Units { get; set; }
    public DbSet<CreditSettings> Credits { get; set; }
       public DbSet<OSPPOS_Domain.Models.Category> Categories { get; set; }
        public DbSet<OSPPOS_Domain.Models.Permission> Permissions { get; set; }
     public DbSet<OSPPOS_Domain.Models.SaleItem> InvoiceItems { get; set; }
        public DbSet<OSPPOS_Domain.Models.Supplier> Suppliers { get; set; }
        public DbSet<OSPPOS_Domain.Models.Product> Products { get; set; }

        public DbSet<OSPPOS_Domain.Models.Customer> Customers { get; set; }
   
        public DbSet<OSPPOS_Domain.Models.Payment> Payments { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Sale> Sales { get; set; } 

        public DbSet<OSPPOS_Domain.Models.PaymentMethod> PaymentMethods { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }


    }
}
