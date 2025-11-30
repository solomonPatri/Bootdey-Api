using bootdey_api;
using bootdey_api.Categories.Model;
using bootdey_api.Users.Model;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Permissions;

namespace bootdey_api.Notes.Model
{
    [Table("notes")]
    public class Note
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]

        public int Id { get; set; }


        [Required]
        [Column("title")]

        public string Title { get; set; }


        [Required]

        [Column("date")]

        public DateTime Date { get; set; }

        [Required]
        [Column("desc")]

        public string Desc { get; set; }



        public int CategoryId { get; set; }
        public Category Category { get; set;}


       
        public int UserId { get; set; }

        public User User { get; set; }


        











    }
}
