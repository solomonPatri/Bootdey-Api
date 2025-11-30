using System.ComponentModel.DataAnnotations;

namespace bootdey_api.Categories.Dtos
{
    public class CategoryRequest
    {
        [Required]
        public string categoryType { get; set; }



    }
}
