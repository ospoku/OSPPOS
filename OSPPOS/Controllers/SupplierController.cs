using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;
using OSPPOS_Application.Services;

namespace OSPPOS.Controllers;

[Authorize]
public class SupplierController(XContext ctx, EntityService ens, INotyfService notyf) : Controller
{
    public IActionResult ViewSuppliers()
    {
        return ViewComponent(nameof(ViewSuppliers));
    }
  
    [HttpPost, ValidateAntiForgeryToken]
    
    public async Task<IActionResult> AddSupplier(AddSupplierVM addSupplierVM)
    {
   

        var addThisSupplier = new Supplier
        {
            Name = addSupplierVM.Name,
            Phone = addSupplierVM.Phone,
            Email = addSupplierVM.Email,
            Address = addSupplierVM.Address,
            IsActive = addSupplierVM.IsActive
        };


  


        //return RedirectToAction(nameof(ViewStocks));

        bool result = await ens.AddEntityAsync(
     addThisSupplier,
     User);

        if (!result)
        {
            notyf.Error(
                "Failed to add supplier. Please try again.");

            return ViewComponent(
                nameof(ViewSuppliers));
        }

        notyf.Success("Supplier added successfully.");

        return RedirectToAction(nameof(ViewSuppliers));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var s = await ctx.Suppliers.FindAsync(id);
        if (s is null) return NotFound();
        return View(s);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Supplier model)
    {
        if (!ModelState.IsValid) return View(model);
        ctx.Suppliers.Update(model);
        await ctx.SaveChangesAsync();
        TempData["Success"] = "Supplier updated.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult AddSupplier()
    {
        return ViewComponent(nameof(AddSupplier));
    }
}
