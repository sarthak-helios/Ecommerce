using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Payment
{
    public class VerifyPaymentRequest
    {
        [Required]
        public string RazorpayOrderId { get; set; } = string.Empty;
        [Required]
        public string RazorpayPaymentId { get; set; } = string.Empty;
        [Required]
        public string RazorpaySignature { get; set; } = string.Empty;
    }
}
