using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Controllers.Project01;
using reactnewAPI.Controllers.Project02;
using reactnewAPI.Controllers.Project03;
using reactnewAPI.Controllers.Project04;
using reactnewAPI.Controllers.Project05;
using System.Reflection.Emit;

namespace reactnewAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        } 

        public DbSet<Project02Menu  > Project02Menu { get; set; } 
        public DbSet<Project02Category  > Project02Category { get; set; }
        public DbSet<Project03Flazzcard  > Project03Flazzcard { get; set; }
        public DbSet<Project04Product> Project04Product { get; set; }
        public DbSet<Project04Order> Project04Order { get; set; }
        public DbSet<Project04StockMovement> Project04StockMovement { get; set; }
        public DbSet<Project05Order> Project05Order { get; set; }
        public DbSet<Project05Product> Project05Product { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>().HasData(
               new IdentityRole
               {
                   Id = "idMemberRole", 

                   Name = "Member",
                   NormalizedName = "MEMBER"
               },
               new IdentityRole
               {
                   Id = "idAdminRole", 
                   Name = "Admin",
                   NormalizedName = "ADMIN"
               }
               );

            builder.Entity<Project05Product>().HasData(
                 new Project05Product
                 {
                     Id = 1,
                     Name = "Cucumber Snack A",
                     Price = 10,
                     Stock=100
                 },
                 new Project05Product
                 {
                     Id = 2,
                     Name = "Octopus Snack B",
                     Price = 23,
                     Stock=100
                 },
                 new Project05Product
                 {
                     Id = 3,
                     Name = "Salty Snack C",
                     Price = 4,
                     Stock=100
                 }
                );

            builder.Entity<Project04Product>().HasData(
                new Project04Product
                {
                    Id = 1,
                    Name = "Product A Keyboard",
                    Quantity = 10
                },
                
                new Project04Product
                {
                    Id = 2,
                    Name = "Product B Mouse",
                    Quantity = 20
                },
                new Project04Product
                {
                    Id = 3,
                    Name = "Product C Monitor",
                    Quantity = 30
                }
                );
        }
    }
}
