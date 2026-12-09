using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Data;

namespace reactnewAPI.Controllers.Project04
{
    [Route("api/[controller]")]
    [ApiController]
    public class Project04InventoryManagementController : ControllerBase
    {
        private readonly Project04Service _project04Service;
        private readonly ApplicationDbContext _dbContext;

        public Project04InventoryManagementController(Project04Service  project04Service,ApplicationDbContext dbContext)
        {
            _project04Service = project04Service;
            _dbContext = dbContext;
        }


        [HttpGet("StockSummaryReport")]
        public async Task<IActionResult> GetStockSummaryReport()
        {
            var result = await _project04Service.GetStockSummaryReport();
            return Ok(result);
        }
        [HttpPost("Generate10RandomStockMovement/{productId}")]
        public async Task<IActionResult> Generate10RandomStockMovement(int productId)
        {
            var result = await _project04Service.Generate10RandomStockMovement(productId);
            return Ok(result);
        }
        [HttpGet("stockmovement/{productId}")]
        public async Task<IActionResult> GetStockMovement(int productId)
        {
            var result = await _dbContext.Project04StockMovement.Include(x=>x.Product).Where(x=>x.ProductId==productId)
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x=>new Project04StockMovementDTO
                {
                    Id=x.Id,
                    ProductId=x.ProductId,
                    ProductName=x.Product.Name,
                    Quantity=x.Quantity,
                    Type=x.Type,
                    CreatedAt=x.CreatedAt
                })
                .ToListAsync();
            return Ok(result);
        }
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetProduct(int productId)
        {
            var result = await _dbContext.Project04Product .Where(x=>x.Id==productId)
                  .Select(x => new Project04ProductDTO
                  {
                      Id = x.Id, 
                      Name = x.Name,
                      Quantity = x.Quantity,
                  })
                 .ToListAsync();
            return Ok(result);
        }
        [HttpPost("order")]
        public async Task<IActionResult> CreateOrder([FromQuery]int productId,string type,int quantity)
        {
            var result = await _project04Service.CreateOrder(productId, type, quantity);
            return Ok(result);
        }

        [HttpGet("productdetail/{productId}")]
        public async Task<IActionResult> GetProductDetail(int productId)
        {
                       var result = await _project04Service.GetProductDetail(productId);
            return Ok(result);
        }
    }
}
