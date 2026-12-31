namespace OSPPOS_Application.Interfaces;

public interface IInventoryServices
{


  
        // Stock levels
        Task<List<InventoryDTO>> ViewInventory();
        Task<InventoryDTO?> GetInventory(int productId);

        // Stock movements
        Task<int> AddStock(StockMovementDTO dto);
        Task<int> RemoveStock(StockMovementDTO dto);

        // Stock adjustments
        Task<int> AdjustStock(StockAdjustmentDTO dto);

        // Inventory reports
        Task<List<InventoryDTO>> ViewLowStock();
        Task<List<InventoryDTO>> ViewOutOfStock();
    }











