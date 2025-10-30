using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Payment
{
    public class CreatePaymentRequest
    {
        [Required]
        public int OrderId { get; set; }
    }
}
