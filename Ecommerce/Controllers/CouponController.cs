using Ecommerce.Data;
using Ecommerce.DTOs.Coupons;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CouponController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponRequest request)
        {
            var coupon = new Coupon
            {
                Code = request.Code,
                DiscountPercentage = request.DiscountPercentage,
                MaxDiscountAmount = request.MaxDiscountAmount,
                ExpiryDate = request.ExpiryDate
            };

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();

            return Ok(coupon);
        }

        [HttpGet("validate/{code}")]
        public async Task<IActionResult> ValidateCoupon(string code)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == code);

            if (coupon == null)
            {
                return NotFound("Coupon not found.");
            }

            if (coupon.ExpiryDate < DateTime.Now)
            {
                return BadRequest("Coupon has expired.");
            }

            return Ok(coupon);
        }
    }
}
