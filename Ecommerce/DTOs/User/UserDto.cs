using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.User
{
    public class UserDto
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [MaxLength(10)]
        [MinLength(10)]
        public string Mobile { get; set; } = string.Empty;
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public class SmallDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class SmallDtoLogin
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public class LoginResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [MaxLength(10)]
        [MinLength(10)]
        public string Mobile { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
    public class SignUpDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [MaxLength(10)]
        [MinLength(10)]
        public string Mobile { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
