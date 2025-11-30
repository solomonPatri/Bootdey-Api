using System.ComponentModel.DataAnnotations;

namespace bootdey_api.Users.Dtos
{
    public class UserUpdateRequest
    {

        public string? Email { get; set; }
        
        public string? Password { get; set; }
       
        public int? Age { get; set; }






    }
}
