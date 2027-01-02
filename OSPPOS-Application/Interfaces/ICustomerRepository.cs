using OSPPOS.Models;
using OSPPOS_Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSPPOS_Application.Interfaces
{
    public interface ICustomerRepository
    {
        public Task<int> AddCustomer(Customer customer);
    }
}
