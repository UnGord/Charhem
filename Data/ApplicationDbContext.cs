using Microsoft.EntityFrameworkCore;
using CharhemWeb.Models;

namespace CharhemWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed initial data matching your juice catalog
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Beetroot Juice", Price = 4.50m, Description = "Earthly, revitalizing wellness boost.", Ingredients = "Beetroot, Apple, Ginger", ImageUrl = "/images/Beetroot.jpg" },
                new Product { Id = 2, Name = "Orange Juice", Price = 3.99m, Description = "100% Pure citrus squeeze packed with vitamin C.", Ingredients = "Fresh Handpicked Oranges", ImageUrl = "/images/Orange.jpg" },
                new Product { Id = 3, Name = "Pineapple Juice", Price = 4.25m, Description = "Sweet tropical burst of fresh enzymes.", Ingredients = "Sweet Pineapple, Mint leaf", ImageUrl = "/images/Pineapple.jpg" },
                new Product { Id = 4, Name = "Watermelon Juice", Price = 4.00m, Description = "Hydrating defense juice blended for ultimate recovery.", Ingredients = "Watermelon, Pineapple, Ginger", ImageUrl = "/images/Watermelon.jpg" },
                new Product { Id = 5, Name = "Zobo Drink", Price = 3.50m, Description = "Traditional botanical hibiscus infusion.", Ingredients = "Hibiscus Calyces, Ginger, Cloves", ImageUrl = "/images/Zobo.jpg" }
            );
        }
    }
}