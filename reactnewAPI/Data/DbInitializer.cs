using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Controllers.Project02;

namespace reactnewAPI.Data
{
    public class DbInitializer
    {
        public static async Task InitDb(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                ?? throw new InvalidOperationException("Failed to retrieve store context");
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>()
                ?? throw new InvalidOperationException("Failed to retrieve user manager");

            await SeedData(context, userManager);
        }

        private static async Task SeedData(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            context.Database.Migrate();

            if (!userManager.Users.Any())
            {
                var user = new IdentityUser
                {
                    UserName = "bob@test.com",
                    Email = "bob@test.com"
                };

                await userManager.CreateAsync(user, "Pa$$w0rd");
                await userManager.AddToRoleAsync(user, "Member");

                var admin = new IdentityUser
                {
                    UserName = "admin@test.com",
                    Email = "admin@test.com"
                };

                await userManager.CreateAsync(admin, "Pa$$w0rd");
                await userManager.AddToRolesAsync(admin, ["Member", "Admin"]);
            }

            if (context.Project02Category.Any()) return;

            var project02Category = new List<Project02Category>
            {
                new Project02Category { Name = "Main Dish" },
                new Project02Category { Name = "Side Dish" },
                new Project02Category { Name = "Beverages" },
                new Project02Category { Name = "Miscellaneous" },
            };
        context.Project02Category.AddRange(project02Category);
            if (context.Project02Menu.Any()) return;

            var project02Menu = new List<Project02Menu>
            {
                new Project02Menu { Name = "Ramen A Small",CategoryId=1,Price=35d }, 
                new Project02Menu { Name = "Ramen A Medium",CategoryId=1,Price=37d }, 
                new Project02Menu { Name = "Ramen A Large",CategoryId=1,Price=39d }, 
                new Project02Menu { Name = "Ramen A Extra Large",CategoryId=1,Price=45d }, 
                new Project02Menu { Name = "Ramen A Super Extra Large",CategoryId=1,Price=55d }, 
                new Project02Menu { Name = "Jajangmyeon A Small",CategoryId=1,Price=33d }, 
                new Project02Menu { Name = "Jajangmyeon A Medium",CategoryId=1,Price=35d }, 
                new Project02Menu { Name = "Jajangmyeon A Large",CategoryId=1,Price=38d }, 
                new Project02Menu { Name = "Fried Rice",CategoryId=1,Price=28d }, 
                new Project02Menu { Name = "Fried Rice Special",CategoryId=1,Price=35d }, 
                new Project02Menu { Name = "Cucumber Pack",CategoryId=2,Price=11d }, 
                new Project02Menu { Name = "Squid Snack",CategoryId=2,Price=7d }, 
                new Project02Menu { Name = "Orange Juice",CategoryId=3,Price=4d }, 
                new Project02Menu { Name = "Strawberry Milkshake",CategoryId=3,Price=6d }, 
                new Project02Menu { Name = "Pudding",CategoryId=4,Price=15d }, 
                new Project02Menu { Name = "Shortcake",CategoryId=4,Price=12d }, 
            };
        context.Project02Menu.AddRange(project02Menu);

        context.SaveChanges();
    }
}
}
