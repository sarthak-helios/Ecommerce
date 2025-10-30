using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Models
{
    [PrimaryKey(nameof(Id))]
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
