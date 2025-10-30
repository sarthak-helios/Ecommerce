using Ecommerce.Data;
using Ecommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoleController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("seed")]
        public async Task<IActionResult> SeedRoles()
        {
            var roles = new List<Role>
            {
                new Role { Name = "Admin" },
                new Role { Name = "Customer" },
                new Role { Name = "Manager" },
                new Role { Name = "Support" }
            };

            foreach (var role in roles)
            {
                if (!await _context.Roles.AnyAsync(r => r.Name == role.Name))
                {
                    await _context.Roles.AddAsync(role);
                }
            }

            await _context.SaveChangesAsync();

            return Ok("Roles seeded successfully.");
        }
    }
}
