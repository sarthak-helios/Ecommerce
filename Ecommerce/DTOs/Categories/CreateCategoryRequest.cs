using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Categories
{
    public class CreateCategoryRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
