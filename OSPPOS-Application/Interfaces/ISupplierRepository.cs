using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSPPOS_Application.Interfaces
{
   public interface ISupplierRepository
    {
        public Task<int> AddSupplier();
    }
}
