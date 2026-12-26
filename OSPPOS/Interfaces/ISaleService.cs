using OSPPOS.DTO.Sale;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using System.Security.Claims;

namespace OSPPOS.Interfaces
{
    public interface ISaleService
    {
        Task<(bool Success, string Error, Sale? Sale)> AddSaleAsync(AddSaleDTO addSaleDTO, ClaimsPrincipal user);
        Task<List<ViewSalesDTO>> ViewSalesAsync(ViewSalesDTO viewSalesDTO);
        Task<(bool Success, string Error)> RecordPaymentAsync(RecordPaymentVM vm, string userId);
        Task<Sale?> GetSaleAsync(int id);
        Task<List<Sale>> GetSalesAsync(DateTime? from, DateTime? to, PaymentStatus? status, SaleType? type);
        Task<bool> DeleteSaleAsync(int id);
        Task<bool> UpdateSaleAsync(UpdateSaleDTO dto, ClaimsPrincipal user);
        Task<string?> GetSaleForEditAsync(int id);
      
    }
}
