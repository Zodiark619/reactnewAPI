using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Data;
using Stripe.Climate;

namespace reactnewAPI.Controllers.Project04
{
    public class Project04Service
    {
        private readonly ApplicationDbContext _dbContext;

        public Project04Service(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Project04StockSummaryReportDTO>
    GetStockSummaryReport()
        {
            var products = await _dbContext.Project04Product
                .Select(p => new Project04StockSummaryReportItemDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Quantity = p.Quantity
                })
                .ToListAsync();

            return new Project04StockSummaryReportDTO
            {
                TotalProducts = products.Count,
                TotalQuantity = products.Sum(p => p.Quantity),
                Items = products
            };
        }

        public async Task<List<Project04StockMovementDTO>> Generate10RandomStockMovement(int productId)
        {
            var stockMovements = new List<Project04StockMovement>();
            var product = await _dbContext.Project04Product
        .FindAsync(productId);
            for (int i= 0; i < 10; i++)
            {
                var random=Random.Shared.Next(1,101);
                var type = random % 2 == 0 ? "StockIn" : "StockOut";
                var quantityBefore=product.Quantity;
                if (type == "StockIn")
                {
                    product.Quantity += random;
                }
                else
                {
                    product.Quantity -= random;
                }
                var stockMovement = new Project04StockMovement
                {
                    ProductId = productId,
                    Quantity = random,
                    QuantityBefore= quantityBefore,
                    QuantityAfter=product.Quantity,

                    Type = random % 2 == 0 ? "StockIn" : "StockOut",
                    CreatedAt = DateTime.UtcNow.AddDays(-random)
                };
                stockMovements.Add(stockMovement);
              
            }
            await _dbContext.Project04StockMovement.AddRangeAsync(stockMovements);
            await _dbContext.SaveChangesAsync();
            return stockMovements.Select(x=>new Project04StockMovementDTO
            {
                 Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName=x.Product.Name,
                    Quantity = x.Quantity,
                    Type = x.Type,
                    CreatedAt = x.CreatedAt,
                    QuantityAfter=x.QuantityAfter,
                    QuantityBefore=x.QuantityBefore,

            }).ToList();
        }
        public async Task<Project04OrderDTO> CreateOrder(int productId,string type,int quantity)
        {

            var product = await _dbContext.Project04Product
        .FindAsync(productId);
                var quantityBefore=product.Quantity;

            if (type == "StockIn")
                {
                    product.Quantity += quantity;
                }
                else
                {
                    product.Quantity -= quantity;
                }
            var order = new Project04Order
            {
                ProductId = productId,
                Quantity = quantity,
                Type = type,
                CreatedAt = DateTime.UtcNow,
                QuantityAfter = product.Quantity,
                QuantityBefore = quantityBefore,
            };
              
           
            await _dbContext.Project04Order.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            return new Project04OrderDTO
            {
                 Id = order.Id,
                    ProductId = order.ProductId,
                    ProductName=order.Product.Name,
                    Quantity = order.Quantity,
                    Type = order.Type,
                    CreatedAt = order.CreatedAt,
                    QuantityBefore=order.QuantityBefore,
                    QuantityAfter=order.QuantityAfter,
            };
        }

        public async Task<Project04ProductDetailDTO> GetProductDetail(int productId)
        {
            var product = await _dbContext.Project04Product
       .FindAsync(productId);

            var stockMovement = _dbContext.Project04StockMovement
    .Where(x => x.ProductId == productId);

            var totalStockIn = await stockMovement
   .Where(x => x.Type == "StockIn")
   .SumAsync(x => x.Quantity);

            var totalStockOut = await stockMovement
                .Where(x => x.Type == "StockOut")
                .SumAsync(x => x.Quantity);

            // 2. Get latest 10 stock movements
            var movements = await stockMovement
                .OrderByDescending(x => x.Id)
                .Take(10)
                .Select(x => new Project04StockMovementDTO
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    Quantity = x.Quantity,
                    Type = x.Type,
                    CreatedAt = x.CreatedAt,
                    //QuantityAfter = x.QuantityAfter,
                    //QuantityBefore = x.QuantityBefore,
                })
                .ToListAsync();
            var orderHistory=await _dbContext.Project04Order.Where(x=>x.ProductId==productId)
                .OrderByDescending(x=>x.Id)
                .Take(10)
                .Select(x=>new Project04OrderHistoryDTO
                {
                    Id=x.Id,
                    ProductId=x.ProductId,
                    ProductName=x.Product.Name,
                    Quantity=x.Quantity,
                    Type=x.Type,
                    CreatedAt=x.CreatedAt,
                    //QuantityAfter=x.QuantityAfter,
                    //QuantityBefore=x.QuantityBefore,

                })
                
                .ToListAsync();
            var totalOrder=await _dbContext.Project04Order.Where(x => x.ProductId == productId).CountAsync();
            var productDetail = new Project04ProductDetailDTO
            {
                Id= product.Id,
                Name= product.Name,
                Quantity= product.Quantity,
                TotalStockIn=totalStockIn,
                TotalStockOut=totalStockOut,
                TotalOrders= totalOrder,
                Movements=movements,
                Orders= orderHistory
            };

            return productDetail;
        }
    }
}
