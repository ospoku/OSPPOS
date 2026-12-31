using System.ComponentModel.DataAnnotations;

namespace OSPPOS.ViewModels
{
    public class LoginDTO
    {
        [DataType(DataType.Text)]
        public string Username { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
