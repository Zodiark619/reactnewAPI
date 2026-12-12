using Microsoft.EntityFrameworkCore;
using reactnewAPI.Data;
using Stripe;
using Stripe.Climate;

namespace reactnewAPI.Controllers.Project05
{
    public class Project05PaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;

        public Project05PaymentService(IConfiguration configuration ,ApplicationDbContext dbContext)
        {
            _configuration = configuration;
            _dbContext = dbContext;
        }

        public async Task<CreatePaymentIntentResponse> CreatePaymentIntent(
    int productId,
    int quantity)
        {
            var product = await _dbContext.Project05Product
                .FindAsync(productId);

            if (product == null)
                throw new Exception("Product not found");

            if (quantity <= 0)
                throw new Exception("Invalid quantity");

            if (product.Stock < quantity)
                throw new Exception("Insufficient stock");

            decimal totalPrice = product.Price * quantity;

            long amount = (long)(totalPrice * 100);

            StripeConfiguration.ApiKey =
                _configuration["StripeSettings:SecretKey"];

            var service = new PaymentIntentService();

            var options = new PaymentIntentCreateOptions
            {
                Amount = amount,
                Currency = "usd",
                AllowedPaymentMethodTypes = new List<string>
        {
            "card"
        },
    //            Metadata = new Dictionary<string, string>
    //{
    //    { "OrderId", order.Id.ToString() }
    //}
            };

            var intent = await service.CreateAsync(options);

            var order = new Project05Order
            {
                ProductId = productId,
                Quantity = quantity,
                TotalPrice = totalPrice,
                PaymentIntentId = intent.Id,
                Status = "Pending"
            };

            _dbContext.Project05Order.Add(order);

            await _dbContext.SaveChangesAsync();

            return new CreatePaymentIntentResponse
            {
                OrderId = order.Id,
                ClientSecret = intent.ClientSecret,
                PaymentIntentId = intent.Id
            };
        }
        //public async Task<PaymentIntent> CreatePaymentIntent(
        //    int productId,
        //    int quantity)
        //{
        //    var product = await _dbContext.Project05Product
        //        .FindAsync(productId);
        //    if (product == null)
        //        throw new Exception("Product not found");

        //    if (quantity <= 0)
        //        throw new Exception("Invalid quantity");

        //    if (product.Stock < quantity)
        //        throw new Exception("Insufficient stock");

        //    // Calculate total
        //    decimal totalPrice = product.Price * quantity;

        //    // Convert USD to cents
        //    long amount = (long)(totalPrice * 100);

        //    StripeConfiguration.ApiKey =
        //        _configuration["StripeSettings:SecretKey"];

        //    var service = new PaymentIntentService();

        //    var options = new PaymentIntentCreateOptions
        //    {
        //        Amount = amount,
        //        Currency = "usd",
        //        AllowedPaymentMethodTypes = new List<string>
        //{
        //    "card"
        //}
        //        //AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
        //        //{
        //         //   Enabled = true
        //        //}
        //    };

        //    var intent = await service.CreateAsync(options);

        //    // Create order
        //    var order = new Project05Order
        //    {
        //        ProductId = productId,
        //        Quantity = quantity,
        //        TotalPrice = totalPrice,
        //        PaymentIntentId = intent.Id,
        //        Status = "Pending"
        //    };

        //    _dbContext.Project05Order.Add(order);

        //    await _dbContext.SaveChangesAsync();

        //    return intent;
        //}


    }
}
