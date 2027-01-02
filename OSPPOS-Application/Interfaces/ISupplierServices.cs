using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Interfaces
{
    public interface ISupplierServices
    {
        Task<List<Supplier>> ViewSuppliers();

        Task<Supplier?> GetSupplier(int id);

        Task<bool> AddSupplier(AddSupplierDTO model);

        Task<bool> UpdateSupplier(int id, AddSupplierDTO model);

        Task<bool> DeleteSupplier(int id);
    }
}
