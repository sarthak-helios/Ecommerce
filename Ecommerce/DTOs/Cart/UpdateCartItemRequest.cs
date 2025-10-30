using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Cart
{
    public class UpdateCartItemRequest
    {
        [Required]
        public int Quantity { get; set; }
    }
}
