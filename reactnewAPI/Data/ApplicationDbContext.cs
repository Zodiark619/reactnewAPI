using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using reactnewAPI.Controllers.Project01;
using reactnewAPI.Controllers.Project02;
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


            //builder.Entity<Product>().HasData(
            //    new Product
            //    {
            //        Id = 1,
            //        Name = "Product A",
            //        Price = 1499
            //    },
            //    new Product
            //    {
            //        Id = 2,
            //        Name = "Product B",
            //        Price = 2730
            //    },
            //    new Product
            //    {
            //        Id = 3,
            //        Name = "Product C",
            //        Price = 500
            //    }
            //    );
        }
    }
}
