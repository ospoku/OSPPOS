using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.DTO.Sale;
using OSPPOS.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OSPPOS.Controllers
{
    [Authorize]
    public class SaleController(
        INotyfService notyf,
        ISaleService SaleService) : Controller
    {
        public async Task<IActionResult> ViewSales(ViewSalesDTO dto)
        {
            var Sales = await SaleService.ViewSalesAsync(dto);
            return ViewComponent(nameof(ViewSales), Sales);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSale(AddSaleDTO dto)
        {
            var result = await SaleService.AddSaleAsync(dto, User);

            if (!result.Success)
            {
                notyf.Error("Failed to add Sale.");
                return ViewComponent(nameof(ViewSales));
            }

            notyf.Success("Sale added successfully.");
            return ViewComponent(nameof(ViewSales), result);
        }

        // ✅ EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var Sale = await SaleService.GetSaleForEditAsync(id);

            if (Sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            return View(Sale); // usually a DTO/ViewModel
        }

        // ✅ EDIT (POST)
        [HttpPost, ValidateAntiForgeryToken]
  
        public async Task<IActionResult> Edit(UpdateSaleDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = await SaleService.UpdateSaleAsync(dto, User);

            if (!result)
            {
                notyf.Error("Failed to update Sale.");
                return View(dto);
            }

            notyf.Success("Sale updated successfully.");
            return RedirectToAction(nameof(ViewSales));
        }

        public async Task<IActionResult> GetSale(int id)
        {
            var Sale = await SaleService.GetSaleAsync(id);

            if (Sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            return View(Sale);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSale(int id)
        {
            var success = await SaleService.DeleteSaleAsync(id);

            if (!success)
            {
                notyf.Error("Failed to delete Sale.");
                return NotFound();
            }

            notyf.Success("Sale deleted.");
            return RedirectToAction(nameof(ViewSales));
        }
    }
}