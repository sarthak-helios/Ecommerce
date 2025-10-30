using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.ProductVariations
{
    public class CreateProductVariationRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int StockQuantity { get; set; }
    }
}
