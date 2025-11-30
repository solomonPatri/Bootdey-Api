using System.ComponentModel.DataAnnotations.Schema;
using bootdey_api;
using bootdey_api.Notes.Model;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Permissions;

namespace bootdey_api.Users.Model
{
    [Table("users")]

    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]

        public int Id { get; set; }


        [Required]
        [Column("email")]

        public string Email { get; set; }

        [Required]
        [Column("password")]

        public string Password { get; set; }


        [Required]
        [Column("age")]

        public int Age { get; set; }


        public List<Note> Notes { get; set; }



    }
}
