using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using bootdey_api.Notes.Model;

namespace bootdey_api.Users.Dtos
{
    public class UserResponse
    {

        public int Id { get; set; }



        public string Email { get; set; }

        public string Password { get; set; }

        public int Age { get; set; }

        public List<Note> Notes { get; set; }





    }
}
