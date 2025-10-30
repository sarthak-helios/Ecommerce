using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    [PrimaryKey(nameof(Id))]
    [Index(nameof(Code), IsUnique = true)]
    public class Coupon
    {
        [Key]
        public int Id { get; set; }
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
