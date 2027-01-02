using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSPPOS_Application.DTO
{
    public class ViewCustomersDTO
    {
        public int CustomerId { get; internal set; }
        public Guid PublicId { get; internal set; }
        public string Name { get; internal set; }
        public bool IsActive { get; internal set; }
        public bool AllowCredit { get; internal set; }
        public string? Email { get; internal set; }
        public string Phone { get; internal set; }
        public string? Address { get; internal set; }
    }
}
