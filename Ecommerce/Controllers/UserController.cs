using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.Data;
using Ecommerce.DTOs.User;
using Ecommerce.Mappers;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public UserController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] int result = 5, int page = 1)
        {
            if (result <= 0 || page <= 0)
            {
                return BadRequest("Page number and result per page must be greater than 0.");
            }

            // Calculate the number of items to skip
            int skipCount = (page - 1) * result;

            // Query with pagination
            var users = _context.Users
                             .Skip(skipCount) // skip the specified number of users
                             .Take(result) // take specified number of users after skipping
                             .ToList()
                             .Select(s => s.ToAuthResponseDto()); // Map to response DTOs
            float totalUsers = await _context.Users.CountAsync();
            decimal pages = (decimal)(totalUsers / result);
            var totalPages = Math.Ceiling(pages);

            // Check if there are any users
            if (!users.Any())
            {
                return NotFound(new { message = "No Users found in this page." });
            }


            return Ok(new { users, msg = "All users retrieved.", totalPages, totalUsers });
        }
        [HttpPost("login")]
        async public Task<IActionResult> login([FromBody] SmallDtoLogin data)
        {
            try
            {
                User? user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == data.UserName);

                if (user == null)
                {
                    return BadRequest(new { msg = "User not found." });
                }
                var passMatch = BCrypt.Net.BCrypt.EnhancedVerify(data.Password, user.Password);
                if (passMatch)
                {
                    var authResponse = user.ToAuthResponseDto();
                    var token = IssueToken(user);
                    return Ok(new { msg = "User logged in Successfully.", user = authResponse, token });
                }
                else
                {
                    return BadRequest(new { msg = "Password not matched." });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { msg = ex.Message });
            }
        }
        [HttpPost("signup")]
        async public Task<IActionResult> signup([FromBody] SignUpDto data)
        {
            try
            {
                var userModel = data.ToCreateUserDto();
                var user = await _context.Users.AddAsync(userModel);
                await _context.SaveChangesAsync();
                var token = IssueToken(user.Entity);
                var authResponse = user.Entity.ToAuthResponseDto();
                return Ok(new { user = authResponse, msg = "Account created successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { msg = ex.Message });
            }
        }

        private string IssueToken(User user)
        {
            var jwtKey = _config["Jwt:Secret"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException("JWT Key is not configured.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim("Myapp_User_Id", user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
