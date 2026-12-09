namespace reactnewAPI.Controllers.Project04
{
    public class Project04StockSummaryReportDTO
    {


        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }

        public List<Project04StockSummaryReportItemDTO> Items { get; set; } = new List<Project04StockSummaryReportItemDTO>();
    }
    public class Project04StockSummaryReportItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
    public class Project04ProductDetailDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public int TotalStockIn { get; set; }
        public int TotalStockOut { get; set; }
        public int TotalOrders { get; set; }

        public List<Project04StockMovementDTO> Movements { get; set; } = new();
        public List<Project04OrderHistoryDTO> Orders { get; set; } = new();
    }
    public class Project04StockMovementDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantityAfter { get; set; }
        public int QuantityBefore {  get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; }  
        public DateTime CreatedAt { get; set; }
    }
    public class Project04OrderHistoryDTO
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantityAfter { get; set; }
        public int QuantityBefore { get; set; }
        public int Quantity { get; set; }

        public string Type { get; set; }//stockin stockout

        public DateTime CreatedAt { get; set; }
    }
    public class Project04ProductDTO
    {
        public int Id { get; set; } 
        public string  Name { get; set; }
        public int Quantity { get; set; } 
    }
    public class Project04OrderDTO
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantityAfter { get; set; }
        public int QuantityBefore { get; set; }
        public int Quantity { get; set; }

        public string Type { get; set; }//stockin stockout

        public DateTime CreatedAt { get; set; }
    }



}
