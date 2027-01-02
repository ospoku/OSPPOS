using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Interfaces
{
    public interface ICustomerServices
    {
        Task<List<ViewCustomersDTO>> ViewCustomers();

        Task<int> AddCustomer(AddCustomerDTO dto);

        Task<Customer?> GetCustomer(Guid publicId);

        Task<Customer?> GetCustomerById(int customerId);

        Task<int> EditCustomer(EditCustomerDTO dto);

        Task<int> UpdateCustomer(EditCustomerDTO dto);

        Task<int> DeleteCustomer(Guid publicId);

        Task<int> DeleteCustomer(int customerId);
    }
}
