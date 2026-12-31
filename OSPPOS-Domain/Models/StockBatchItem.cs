using OSPPOS_Domain.Models;

namespace OSPPOS.Models
{
    public class StockBatchItem
    {
        public StockBatchItem() { }
      public int Quantity { get; set; }
            public Product Product { get; set; }
    }
}
