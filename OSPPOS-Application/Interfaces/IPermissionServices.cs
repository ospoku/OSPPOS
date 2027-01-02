namespace OSPPOS_Application.Interfaces
{
    public interface IPermissionServices
    {



        public Task<int> AddUser();




        public Task<int> EditUser();
     

    
       
    

        public Task<int> AddPermission();
      
        


    }
}