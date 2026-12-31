
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS.ViewModels;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.Controllers
{
    [Authorize]
    public class CustomerController(
        XContext context,
        INotyfService notyf) : Controller
    {
        public async Task<IActionResult> ViewCustomers(
            ViewCustomersDTO ViewCustomersDTO)
        {
            var customers = await context.Customers
                .AsNoTracking()
                .ToListAsync();

            if (customers == null || customers.Count == 0)
            {
                notyf.Error("Failed to display customers. Please try again.");
                return ViewComponent(nameof(ViewCustomers));
            }

            return ViewComponent(nameof(ViewCustomers), customers);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCustomer(AddCustomerDTO addCustomerDTO)
        {
            if (!ModelState.IsValid)
            {
                notyf.Error("Enter all fields and try again.");
                return ViewComponent(nameof(ViewCustomers));
            }

            var customer = new Customer
            {
                Address= addCustomerDTO.Address,
                AllowCredit = addCustomerDTO.AllowCredit,
                IsActive = addCustomerDTO.IsActive,
                Email=addCustomerDTO.Email,
            };

            await context.Customers.AddAsync(customer);
            await context.SaveChangesAsync();

            notyf.Success("Customer added successfully.");

            return RedirectToAction(nameof(ViewCustomers));
        }

        [HttpGet]
        public IActionResult EditCustomer(Guid id)
        {
            return ViewComponent(nameof(EditCustomer), id);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCustomerAsync(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                notyf.Error("Invalid customer information.");
                return ViewComponent(nameof(ViewCustomers));
            }

            var existingCustomer = await context.Customers
                .FirstOrDefaultAsync(x => x.CustomerId == customer.CustomerId);

            if (existingCustomer == null)
                return NotFound();

            // Update the relevant properties.
            context.Entry(existingCustomer).CurrentValues.SetValues(customer);

            await context.SaveChangesAsync();

            notyf.Success("Record updated.");

            return RedirectToAction(nameof(ViewCustomers));
        }

        public async Task<IActionResult> Statement(int id)
        {
            var customer = await context.Customers
                .FirstOrDefaultAsync(x => x.CustomerId == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }
    }
}
