
using AspNetCoreHero.ToastNotification.Abstractions;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS.Data;
using OSPPOS.Interfaces;
using OSPPOS.Models;
using OSPPOS.ViewComponents;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;

namespace OSPPOS_Application.Services
{


        public class CustomerServices(XContext dcx) : ICustomerServices
        {
            private readonly XContext ctx = dcx;

            // VIEW CUSTOMERS
            public async Task<List<ViewCustomersDTO>> ViewCustomers()
            {
                return await ctx.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new ViewCustomersDTO
                    {
                        CustomerId = c.CustomerId,
                        PublicId = c.PublicId,
                        Name = c.Name,
                        Address = c.Address,
                        Phone = c.Phone,
                        Email = c.Email,
                        AllowCredit = c.AllowCredit,
                        IsActive = c.IsActive
                    })
                    .ToListAsync();
            }

            // ADD CUSTOMER
            public async Task<int> AddCustomer(AddCustomerDTO dto)
            {
                var customer = new Customer
                {
                    Name = dto.Name,
                    Address = dto.Address,
                    AllowCredit = dto.AllowCredit,
                    Email = dto.Email,
                    IsActive = dto.IsActive,
                    Phone = dto.Phone
                };

                await ctx.Customers.AddAsync(customer);

                var result = await ctx.SaveChangesAsync();

                return result > 0 ? customer.CustomerId : 0;
            }

            // GET CUSTOMER BY PUBLIC ID
            public async Task<Customer?> GetCustomer(Guid publicId)
            {
                return await ctx.Customers
                    .FirstOrDefaultAsync(c => c.PublicId == publicId);
            }

            // GET CUSTOMER BY ID
            public async Task<Customer?> GetCustomerById(int customerId)
            {
                return await ctx.Customers
                    .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            }

            // EDIT CUSTOMER
            public async Task<int> EditCustomer(EditCustomerDTO dto)
            {
                var customer = await ctx.Customers
                    .FirstOrDefaultAsync(c => c.PublicId == dto.PublicId);

                if (customer == null)
                    return 0;

                customer.Name = dto.Notes;
                customer.Address = dto.Address;
                customer.Phone = dto.Phone;
                customer.Email = dto.Email;
                customer.AllowCredit = dto.AllowCredit;
                customer.IsActive = dto.IsActive;

                return await ctx.SaveChangesAsync();
            }

            // UPDATE CUSTOMER
            public async Task<int> UpdateCustomer(EditCustomerDTO dto)
            {
                return await EditCustomer(dto);
            }

            // DELETE CUSTOMER (SOFT DELETE)
            public async Task<int> DeleteCustomer(Guid publicId)
            {
                var customer = await ctx.Customers
                    .FirstOrDefaultAsync(c => c.PublicId == publicId);

                if (customer == null)
                    return 0;

                customer.IsActive = false;

                return await ctx.SaveChangesAsync();
            }

            // DELETE CUSTOMER BY ID (IF REQUIRED INTERNALLY)
            public async Task<int> DeleteCustomer(int customerId)
            {
                var customer = await ctx.Customers.FindAsync(customerId);

                if (customer == null)
                    return 0;

                customer.IsActive = false;

                return await ctx.SaveChangesAsync();
            }
        }
    }


