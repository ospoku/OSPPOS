
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;

namespace OSPPOS.Interfaces
{
    public interface ICustomerServices
    {
        Task<List<ViewCustomersDTO>> ViewCustomers();

        Task<int> AddCustomer(AddCustomerDTO dto);

        Task<Customer?> GetCustomer(string publicId);

        Task<Customer?> GetCustomerById(int customerId);

        Task<int> EditCustomer(EditCustomerDTO dto);

        Task<int> UpdateCustomer(EditCustomerDTO dto);

        Task<int> DeleteCustomer(Guid publicId);

        Task<int> DeleteCustomer(int customerId);
    }
}
