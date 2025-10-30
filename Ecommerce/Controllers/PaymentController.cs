using Ecommerce.Data;
using Ecommerce.DTOs.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Razorpay.Api;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using Ecommerce.Enums;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public PaymentController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreatePaymentRequest request)
        {
            var userId = User.FindFirstValue("Myapp_User_Id");
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == request.OrderId && o.UserId == int.Parse(userId));

            if (order == null)
            {
                return NotFound();
            }

            var client = new RazorpayClient(_config["Razorpay:Key"], _config["Razorpay:Secret"]);
            var options = new
            {
                amount = order.TotalAmount * 100,
                currency = "INR",
                receipt = order.Id.ToString()
            };

            var razorpayOrder = client.Order.Create(options);

            return Ok(razorpayOrder);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentRequest request)
        {
            try
            {
                var attributes = new Dictionary<string, string>
                {
                    { "razorpay_order_id", request.RazorpayOrderId },
                    { "razorpay_payment_id", request.RazorpayPaymentId },
                    { "razorpay_signature", request.RazorpaySignature }
                };

                Utils.verifyPaymentSignature(attributes);

                var client = new RazorpayClient(_config["Razorpay:Key"], _config["Razorpay:Secret"]);
                var razorpayOrder = client.Order.Fetch(request.RazorpayOrderId);
                var orderId = int.Parse(razorpayOrder.Attributes["receipt"]);
                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    order.OrderStatusId = (int)OrderStatusEnum.Paid;
                    await _context.SaveChangesAsync();
                }

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("Invalid payment signature.");
            }
        }
    }
}
