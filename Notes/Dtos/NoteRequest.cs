using bootdey_api.Categories.Model;
using System.ComponentModel.DataAnnotations;

namespace bootdey_api.Notes.Dtos
{
    public class NoteRequest
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Desc { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int UserId { get; set; }







    }
}
