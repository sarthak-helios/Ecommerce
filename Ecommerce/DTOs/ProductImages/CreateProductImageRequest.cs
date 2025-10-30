using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.ProductImages
{
    public class CreateProductImageRequest
    {
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
