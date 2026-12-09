namespace reactnewAPI.Controllers.Project04
{
    public class Project04Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    public class Project04StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Project04Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public int QuantityAfter { get; set; }
        public int QuantityBefore { get; set; }

        public string Type { get; set; } = string.Empty;
        // StockIn or StockOut

        public DateTime CreatedAt { get; set; }
    }
    public class Project04Order
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Project04Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public int QuantityAfter { get; set; }
        public int QuantityBefore { get; set; }

        //  public decimal TotalPrice { get; set; }
        public string Type { get; set; } 

        public DateTime CreatedAt { get; set; }
    }
}
