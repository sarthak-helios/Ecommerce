using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Models
{
    [PrimaryKey(nameof(Id))]
    public class ProductVariation
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
