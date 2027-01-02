using Microsoft.AspNetCore.Authorization;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;
using OSPPOS_Infrastructure.Data;


namespace OSPPOS_Application.Services;

[Authorize]
public class InventoryServices(XContext db) : IInventoryServices
{
    private readonly XContext ctx = db;
 





   

    Task<List<ViewInventoryDTO>> IInventoryServices.ViewInventory()
    {
        throw new NotImplementedException();
    }

    public Task<ViewInventoryDTO?> GetInventory(int productId)
    {
        throw new NotImplementedException();
    }





    public Task<List<ViewInventoryDTO>> ViewLowStock()
    {
        throw new NotImplementedException();
    }

    public Task<List<ViewInventoryDTO>> ViewOutOfStock()
    {
        throw new NotImplementedException();
    }
}

