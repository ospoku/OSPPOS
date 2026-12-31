
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS.Data;
using OSPPOS.Models;
using OSPPOS.ViewComponents;
using OSPPOS.ViewModels;

namespace OSPPOS_Repository.Repositories
{
    
    public class CustomerRepository(XContext dcx) : ICustomerRepository

        
    {
        public static async Task<List<Customer>> ViewCustomers()
           
        {
            var customers = await context.Customers
                .AsNoTracking()
                .ToListAsync();
            return customers;
        }


        public async Task<int> AddCustomer(Customer customer)
        {
           await dcx.Customers.AddAsync(customer);

            return customer.CustomerId;
        }

       
        public async Task<int> EditCustomer(Customer customer)
        {
          dcx.Customers.Update(customer);
            return customer.CustomerId;
        }

 

    }

    public interface ICustomerRepository
    {
    }
}
