using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.Users
{
    public class UpdateUserRoleRequest
    {
        [Required]
        public int RoleId { get; set; }
    }
}
