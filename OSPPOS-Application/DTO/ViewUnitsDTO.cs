using OSPPOS.Models;




namespace OSPPOS.ViewModels
{
    public class ViewUnitsDTO
    {
       
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Symbol { get; set; }
        public bool IsActive { get; set; } = true;
 
      
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanInsert { get; set; } public bool CanUpdate { get; set; } 
        public bool CanPrint { get; set; }
        public Guid PublicId { get; set; }
        public string Code { get;  set; }
        public string? Description { get;  set; }
    }
}




