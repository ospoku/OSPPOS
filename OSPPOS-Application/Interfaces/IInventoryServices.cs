using OSPPOS_Application.DTO;

namespace OSPPOS_Application.Interfaces;

public interface IInventoryServices
{


  
        // Stock levels
        Task<List<ViewInventoryDTO>> ViewInventory();
        Task<ViewInventoryDTO?> GetInventory(int productId);

        // Stock movements
       
    }











