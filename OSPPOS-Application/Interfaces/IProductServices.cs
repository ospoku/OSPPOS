
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;

namespace OSPPOS_Application.Interfaces
{
    public interface IProductServices
    {
        // Product listing
        Task<List<Product>> ViewProducts();

        // Retrieve product
        Task<Product?> GetProduct(int id);

        // Add product
        Task<int> AddProduct(AddProductDTO model);

        // Update product
        Task<int> EditProduct(int id, AddProductDTO model);

        // Activate / deactivate product
        Task<int> ToggleActive(int id);

        // Generate SKU
        Task<string> GenerateSKU(int categoryId);
    }
}
