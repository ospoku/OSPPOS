
using OSPPOS.Models;
using OSPPOS.ViewModels;

namespace OSPPOS.Interfaces
{
    public interface ISupplierServices
    {
        Task<List<Supplier>> ViewSuppliers();

        Task<Supplier?> GetSupplier(int id);

        Task<bool> AddSupplier(AddSupplierVM model);

        Task<bool> UpdateSupplier(int id, AddSupplierVM model);

        Task<bool> DeleteSupplier(int id);
    }
}
