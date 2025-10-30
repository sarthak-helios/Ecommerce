using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Cart
{
    public class AddItemToCartRequest
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
