using Microsoft.AspNetCore.Mvc;
using bootdey_api;
using bootdey_api.Notes.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace bootdey_api.Categories.Model
{
    [Table("categories")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        
        public int Id { get; set; }

        [Required]
        [Column("categoryType")]

       public string categoryType { get; set; }


        public List<Note> Notes { get; set; }




    }
}
