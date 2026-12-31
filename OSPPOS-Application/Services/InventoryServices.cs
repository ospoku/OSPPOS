using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Data;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;


namespace OSPPOS_Application.Services;

[Authorize]
public class InventoryServices(XContext db) : IInventoryServices
{
    private readonly XContext ctx = db;
 




    public  IActionResult ViewInventory()
    {
        return ViewComponent(nameof(ViewInventory));
    }

   

    Task<List<InventoryDTO>> IInventoryServices.ViewInventory()
    {
        throw new NotImplementedException();
    }

    public Task<InventoryDTO?> GetInventory(int productId)
    {
        throw new NotImplementedException();
    }

    public Task<int> AddStock(StockMovementDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<int> RemoveStock(StockMovementDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<int> AdjustStock(StockAdjustmentDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<List<InventoryDTO>> ViewLowStock()
    {
        throw new NotImplementedException();
    }

    public Task<List<InventoryDTO>> ViewOutOfStock()
    {
        throw new NotImplementedException();
    }
}

