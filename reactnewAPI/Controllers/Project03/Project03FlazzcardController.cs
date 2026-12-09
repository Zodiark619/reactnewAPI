using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using reactnewAPI.Data;

namespace reactnewAPI.Controllers.Project03
{
    [Route("api/[controller]")]
    [ApiController]
    public class Project03FlazzcardController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public Project03FlazzcardController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetFlazzcards()
        {
            var flazzcards = _dbContext.Project03Flazzcard.ToList();
            return Ok(flazzcards);
        }
    }
}
