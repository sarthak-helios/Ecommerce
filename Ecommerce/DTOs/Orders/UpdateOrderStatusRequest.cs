using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Orders
{
    public class UpdateOrderStatusRequest
    {
        [Required]
        public int OrderStatusId { get; set; }
    }
}
