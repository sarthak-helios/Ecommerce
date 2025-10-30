using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Brands
{
    public class CreateBrandRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
