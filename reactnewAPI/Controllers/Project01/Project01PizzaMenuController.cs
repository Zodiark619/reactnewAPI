using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace reactnewAPI.Controllers.Project01
{
    [Route("api/[controller]")]
    [ApiController]
    public class Project01PizzaMenuController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetPizzaMenu()
        {
            
            var pizzaMenu = new List<Project01PizzaMenu>
{
    new Project01PizzaMenu
    {
        Name = "Focaccia",
        Ingredients = "Bread with italian olive oil and rosemary",
        Price = 6,
        PhotoName = "pizzas/focaccia.jpg",
        SoldOut = false
    },
    new Project01PizzaMenu
    {
        Name = "Pizza Margherita",
        Ingredients = "Tomato and mozarella",
        Price = 10,
        PhotoName = "pizzas/margherita.jpg",
        SoldOut = false
    },
    new Project01PizzaMenu
    {
        Name = "Pizza Spinaci",
        Ingredients = "Tomato, mozarella, spinach, and ricotta cheese",
        Price = 12,
        PhotoName = "pizzas/spinaci.jpg",
        SoldOut = false
    },
    new Project01PizzaMenu
    {
        Name = "Pizza Funghi",
        Ingredients = "Tomato, mozarella, mushrooms, and onion",
        Price = 12,
        PhotoName = "pizzas/funghi.jpg",
        SoldOut = false
    },
    new Project01PizzaMenu
    {
        Name = "Pizza Salamino",
        Ingredients = "Tomato, mozarella, and pepperoni",
        Price = 15,
        PhotoName = "pizzas/salamino.jpg",
        SoldOut = true
    },
    new Project01PizzaMenu
    {
        Name = "Pizza Prosciutto",
        Ingredients = "Tomato, mozarella, ham, aragula, and burrata cheese",
        Price = 18,
        PhotoName = "pizzas/prosciutto.jpg",
        SoldOut = false
    }
};

            return Ok(pizzaMenu.OrderBy(x=>x.SoldOut));
        }
    }
}
