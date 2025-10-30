using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Coupons
{
    public class CreateCouponRequest
    {
        [Required]
        public string Code { get; set; } = string.Empty;
        [Required]
        public decimal DiscountPercentage { get; set; }
        [Required]
        public decimal MaxDiscountAmount { get; set; }
        [Required]
        public DateTime ExpiryDate { get; set; }
    }
}
