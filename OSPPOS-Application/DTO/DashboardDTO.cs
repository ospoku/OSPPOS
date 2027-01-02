using OSPPOS.Models;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.DTO
{
    public class DashboardDTO
    {
       
            public decimal TodaySales { get; set; }
            public decimal MonthSales { get; set; }
            public decimal TotalOutstanding { get; set; }
            public int LowStockCount { get; set; }
            public int TodayTransactions { get; set; }
            public List<Product> LowStockItems { get; set; } = [];
          
        }
    }

