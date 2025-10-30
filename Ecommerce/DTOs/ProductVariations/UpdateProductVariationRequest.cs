namespace Ecommerce.DTOs.ProductVariations
{
    public class UpdateProductVariationRequest
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
