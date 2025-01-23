using BCrypt.Net;
using BCrypt;
using Ecommerce.DTOs.User;
using Ecommerce.Models;

namespace Ecommerce.Mappers
{
    public static class UserMappers
    {
        public static SmallDto ToUserDto(this User user)
        {
            return new SmallDto
            {
                Id = user.Id,
                Name = user.Name,
            };
        }
        public static LoginResponseDto ToAuthResponseDto(this User user)
        {
            return new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                UserName = user.UserName,
                Email = user.Email,
                Mobile = user.Mobile,
            };
        }
        public static User ToCreateUserDto(this SignUpDto data) 
        {
            var hashedPass = BCrypt.Net.BCrypt.EnhancedHashPassword(data.Password);
            return new User
            {
                Name = data.Name,
                Email = data.Email,
                UserName = data.UserName,
                Mobile = data.Mobile,
                Password = hashedPass,
            };
        }
    }
}
