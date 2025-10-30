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
using Ecommerce.Helpers;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TokenHelper _tokenHelper;

        public UserController(ApplicationDbContext context, TokenHelper tokenHelper)
        {
            _context = context;
            _tokenHelper = tokenHelper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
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
                    var accessToken = _tokenHelper.IssueToken(user);
                    var refreshToken = _tokenHelper.GenerateRefreshToken();

                    user.RefreshToken = refreshToken;
                    user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
                    await _context.SaveChangesAsync();

                    return Ok(new { msg = "User logged in Successfully.", user = authResponse, accessToken, refreshToken });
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
                var customerRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Customer");
                if (customerRole == null)
                {
                    return BadRequest(new { msg = "Customer role not found." });
                }
                userModel.RoleId = customerRole.Id;
                var user = await _context.Users.AddAsync(userModel);
                await _context.SaveChangesAsync();
                var token = _tokenHelper.IssueToken(user.Entity);
                var authResponse = user.Entity.ToAuthResponseDto();
                return Ok(new { user = authResponse, msg = "Account created successfully.", token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { msg = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var principal = _tokenHelper.GetPrincipalFromExpiredToken(request.AccessToken);
            var username = principal.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);

            if (user is null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
            {
                return BadRequest("Invalid client request");
            }

            var newAccessToken = _tokenHelper.IssueToken(user);
            var newRefreshToken = _tokenHelper.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _context.SaveChangesAsync();

            return Ok(new { accessToken = newAccessToken, refreshToken = newRefreshToken });
        }
    }
}
