using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Data;
using Stripe;
using Stripe.Checkout;
using Stripe.Climate;
using System.Threading.Tasks;

namespace reactnewAPI.Controllers.Project05
{
    [Route("api/[controller]")]
    [ApiController]
    public class Project05VendingMachineController : ControllerBase
    {
        private readonly Project05PaymentService _project05PaymentService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public Project05VendingMachineController(Project05PaymentService project05PaymentService,
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            _project05PaymentService = project05PaymentService;
            _dbContext = dbContext;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProduct()
        {
            return Ok(await _dbContext.Project05Product.ToListAsync());
        }

        [HttpPost("create-payment-intent")]
        public async Task<IActionResult> CreatePaymentIntent(
            [FromBody] CreatePaymentIntentRequest request)
        {
            var intent = await _project05PaymentService.CreatePaymentIntent(
                request.ProductId,
                request.Quantity
            );

            if (intent == null)
                return BadRequest("Problem creating payment intent");

            return Ok(new
            {
                orderId = intent.OrderId,
                clientSecret = intent.ClientSecret,
                paymentIntentId = intent.PaymentIntentId
            });
        }
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            var order = await _dbContext.Project05Order
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return NotFound("Order not found.");

            return Ok(new
            {
                orderId = order.Id,
                productName = order.Product.Name,
                productPrice = order.Product.Price,
                quantity = order.Quantity,
                totalPrice = order.TotalPrice,
                status = order.Status,
                paymentIntentId = order.PaymentIntentId
            });
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body)
                .ReadToEndAsync();

            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _configuration["StripeSettings:WebhookSecret"]
                );
            }
            catch (StripeException)
            {
                return BadRequest("Invalid Stripe signature.");
            }

            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                var intent = stripeEvent.Data.Object as PaymentIntent;

                if (intent == null)
                    return BadRequest();

                await using var transaction =
                    await _dbContext.Database.BeginTransactionAsync();

                try
                {
                    var order = await _dbContext.Project05Order
                        .FirstOrDefaultAsync(o =>
                            o.PaymentIntentId == intent.Id);

                    if (order == null)
                        return StatusCode(500, "Order not found.");

                    // Prevent duplicate stock deduction.
                    if (order.Status == "Paid")
                        return Ok();

                    // Verify payment amount.
                    if (intent.AmountReceived !=
                        (long)(order.TotalPrice * 100))
                    {
                        return BadRequest("Payment amount mismatch.");
                    }

                    var product = await _dbContext.Project05Product
                        .FirstOrDefaultAsync(p =>
                            p.Id == order.ProductId);

                    if (product == null)
                        return StatusCode(500, "Product not found.");

                    if (product.Stock < order.Quantity)
                        return StatusCode(500, "Insufficient stock.");

                    // Update order.
                    order.Status = "Paid";

                    // Reduce vending machine stock.
                    product.Stock -= order.Quantity;

                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            return Ok();
        }


    }
}
