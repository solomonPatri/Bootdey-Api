using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using bootdey_api.Notes.Model;

namespace bootdey_api.Categories.Dtos
{
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string categoryType { get; set; }

        public List<Note> Notes { get; set; }



    }
}
