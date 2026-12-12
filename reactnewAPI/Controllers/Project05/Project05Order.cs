namespace reactnewAPI.Controllers.Project05
{
    public class Project05Order
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public Project05Product Product { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }

        public string? PaymentIntentId { get; set; }

        public string Status { get; set; } = "Pending";
    }
    public class Project05Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
    public class CreatePaymentIntentRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
    public class CreatePaymentIntentResponse
    {
        public int OrderId { get; set; }
        public string ClientSecret { get; set; }
        public string PaymentIntentId { get; set; }
    }
}
