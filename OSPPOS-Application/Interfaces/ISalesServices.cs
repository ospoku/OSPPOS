using OSPPOS.Models;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Interfaces
{
 
    public interface ISalesServices
    {
        // GET: list sales
   

        // GET: show add form (optional – if you have a separate page)
        public Task<int> AddSale();
        public Task<int> UpdateSale();
        public Task<int> DeleteSale();
        public Task<List<SaleItem>> GetSaleItems();
        public Task<List<Sale>> ViewSales();
        

    }
}