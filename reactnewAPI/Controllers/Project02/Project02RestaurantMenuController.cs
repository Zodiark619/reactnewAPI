using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Data;

namespace reactnewAPI.Controllers.Project02
{
    [Route("api/[controller]")]
    [ApiController]
    public class Project02RestaurantMenuController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public Project02RestaurantMenuController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetRestaurantMenuAll()
        {
            var items = _dbContext.Project02Menu.Include(m => m.Category).OrderByDescending(m => m.Price)
                .Select(m => new Project02MenuDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    CategoryName = m.Category.Name,
                    Price = m.Price
                })
                .ToList();
            return Ok(items);
        }
        [HttpGet("category")]
        public IActionResult GetRestaurantCategoryAll()
        {
            var items = _dbContext.Project02Category  
                .Select(m => new Project02CategoryDTO
                { 
                    Id=m.Id,
                    Name = m.Name, 
                })
                .ToList();
            return Ok(items);
        }
    }
}
