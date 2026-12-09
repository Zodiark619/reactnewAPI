using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Controllers.Project02;
using reactnewAPI.Controllers.Project03;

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

            if (!await context.Project02Category.AnyAsync())
            {


                var project02Category = new List<Project02Category>
            {
                new Project02Category { Name = "Main Dish" },
                new Project02Category { Name = "Side Dish" },
                new Project02Category { Name = "Beverages" },
                new Project02Category { Name = "Miscellaneous" },
            };
                context.Project02Category.AddRange(project02Category);

            }





            if (!await context.Project02Menu.AnyAsync())
            {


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
            }




            if (!await context.Project03Flazzcard.AnyAsync())
            {

                var project03Flazzcard = new List<Project03Flazzcard>
            {
                  new Project03Flazzcard{  Question = "What is C#?", Answer = "A modern object-oriented programming language developed by Microsoft." },

    new Project03Flazzcard {  Question = "What is .NET?", Answer = "A development platform for building applications." },

     new Project03Flazzcard { Question = "What is ASP.NET Core?", Answer = "A framework for building web applications and REST APIs." },

    new Project03Flazzcard { Question = "What is an API?", Answer = "An interface that allows different software systems to communicate." },

     new Project03Flazzcard { Question = "What is REST API?", Answer = "An API architecture that uses HTTP methods to access resources." },

     new Project03Flazzcard {  Question = "What is Entity Framework Core?", Answer = "An ORM that allows developers to work with databases using C# objects." },

     new Project03Flazzcard {  Question = "What is SQL Server?", Answer = "A relational database management system developed by Microsoft." },

     new Project03Flazzcard { Question = "What is React?", Answer = "A JavaScript library for building user interfaces." },

     new Project03Flazzcard {  Question = "What is JSX?", Answer = "A syntax extension that allows HTML-like markup in JavaScript." },

     new Project03Flazzcard {  Question = "What is a React component?", Answer = "A reusable piece of UI in a React application." },

     new Project03Flazzcard {  Question = "What is useState?", Answer = "A React hook for managing component state." },

     new Project03Flazzcard {  Question = "What is useEffect?", Answer = "A React hook for synchronizing components with external systems." },

     new Project03Flazzcard {  Question = "What is Redux Toolkit?", Answer = "A recommended toolset for managing Redux state." },

     new Project03Flazzcard{  Question = "What is TypeScript?", Answer = "JavaScript with static type checking." },

     new Project03Flazzcard {  Question = "What is CRUD?", Answer = "Create, Read, Update, and Delete." },

      new Project03Flazzcard { Question = "What is HTTP GET?", Answer = "An HTTP method used to retrieve data." },

      new Project03Flazzcard{  Question = "What is HTTP POST?", Answer = "An HTTP method commonly used to create resources." },

      new Project03Flazzcard {  Question = "What is dependency injection?", Answer = "A technique for providing dependencies to a class from outside." },

      new Project03Flazzcard { Question = "What is authentication?", Answer = "The process of verifying a user's identity." },

      new Project03Flazzcard {  Question = "What is authorization?", Answer = "The process of determining what an authenticated user can access." }
            };
                context.Project03Flazzcard.AddRange(project03Flazzcard);
            }
            context.SaveChanges();

        }
    }
}
