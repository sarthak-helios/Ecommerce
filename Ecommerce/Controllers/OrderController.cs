using Ecommerce.Data;
using Ecommerce.DTOs.Orders;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using Ecommerce.Enums;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var orderStatus = await _context.OrderStatuses.FindAsync(request.OrderStatusId);
            if (orderStatus == null)
            {
                return BadRequest("Invalid order status.");
            }

            order.OrderStatusId = request.OrderStatusId;
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var userId = User.FindFirstValue("Myapp_User_Id");
            var cart = await _context.Carts
                                     .Include(c => c.CartItems)
                                     .ThenInclude(ci => ci.Product)
                                     .FirstOrDefaultAsync(c => c.UserId == int.Parse(userId));

            if (cart == null || !cart.CartItems.Any())
            {
                return BadRequest("Cart is empty.");
            }

            var order = new Order
            {
                UserId = int.Parse(userId),
                TotalAmount = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity),
                OrderStatusId = (int)OrderStatusEnum.Pending
            };

            if (!string.IsNullOrEmpty(request.CouponCode))
            {
                var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == request.CouponCode);
                if (coupon != null && coupon.ExpiryDate > DateTime.Now)
                {
                    var discount = order.TotalAmount * (coupon.DiscountPercentage / 100);
                    if (discount > coupon.MaxDiscountAmount)
                    {
                        discount = coupon.MaxDiscountAmount;
                    }
                    order.TotalAmount -= discount;
                }
            }

            order.OrderItems = cart.CartItems.Select(ci => new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                Price = ci.Product.Price
            }).ToList();

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = User.FindFirstValue("Myapp_User_Id");
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == int.Parse(userId));

            if (order == null)
            {
                return NotFound();
            }

            if (order.OrderStatusId != (int)OrderStatusEnum.Pending)
            {
                return BadRequest("Order cannot be cancelled.");
            }

            order.OrderStatusId = (int)OrderStatusEnum.Cancelled;
            await _context.SaveChangesAsync();

            return Ok(order);
        }
    }
}
