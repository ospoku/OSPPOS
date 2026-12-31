using OSPPOS.Models;

namespace OSPPOS.ViewModels
{
    public class ViewStocksVM
    {
        public bool CanEdit { get; set; } = false;
        public bool CanDelete { get; set; }
        public bool CanPrint { get; set; }
        public Guid PublicId { get; set; }
        public string SupplierId { get; set; }
        public string SupplierInvoice { get; set; }
        public string Notes { get; set; }
        public DateOnly DateReceived { get; set; }
        public List<AddStockBatchItemVM> AddStockBatchItems { get; set; }
        public List<StockBatchItem> StockBatchItems {  get; set; }
        
    }
}
