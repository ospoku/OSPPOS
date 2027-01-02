
using Microsoft.EntityFrameworkCore;

using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS_Application.Services
{
    public class SupplierServices(XContext ctx) : ISupplierServices
    {
        private readonly XContext dcx = ctx;

        // VIEW SUPPLIERS
        public async Task<List<Supplier>> ViewSuppliers()
        {
            return await dcx.Suppliers
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        // GET SUPPLIER
        public async Task<Supplier?> GetSupplier(int id)
        {
            return await dcx.Suppliers.FindAsync(id);
        }

        // ADD SUPPLIER
        public async Task<bool> AddSupplier(AddSupplierDTO model)
        {
            var supplier = new Supplier
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                IsActive = model.IsActive
            };

            await dcx.Suppliers.AddAsync(supplier);

            return await dcx.SaveChangesAsync() > 0;
        }

        // UPDATE SUPPLIER
        public async Task<bool> UpdateSupplier(
            int id, AddSupplierDTO model)
        {
            var supplier = await dcx.Suppliers.FindAsync(id);

            if (supplier == null)
                return false;

            supplier.Name = model.Name;
            supplier.Phone = model.Phone;
            supplier.Email = model.Email;
            supplier.Address = model.Address;
            supplier.IsActive = model.IsActive;

            return await dcx.SaveChangesAsync() > 0;
        }

        // DEACTIVATE SUPPLIER
        public async Task<bool> DeleteSupplier(int id)
        {
            var supplier = await dcx.Suppliers.FindAsync(id);

            if (supplier == null)
                return false;

            supplier.IsActive = false;

            return await dcx.SaveChangesAsync() > 0;
        }
    }
}
