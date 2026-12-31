namespace OSPPOS.ViewModels
{

    public class ManageUserRolesDTO
    {
        public string UserId { get; set; }
        public IList<UserRolesVM> UserRoles { get; set; }
    }


}
