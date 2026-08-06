namespace mvc_2.Data
{
    using Microsoft.EntityFrameworkCore;
    using mvc_2.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, Name = "TechZone", ContactEmail = "support@techzone.com", Location = "Cairo" },
                new Supplier { SupplierId = 2, Name = "BookStore", ContactEmail = "info@bookstore.com", Location = "Alex" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 15000, Category = Category.Electronics, IsAvailable = true, StockQuantity = 10, SupplierId = 1 },
                new Product { Id = 2, Name = "Mouse", Price = 150, Category = Category.Accessories, IsAvailable = false, StockQuantity = 25, SupplierId = 1 },
                new Product { Id = 3, Name = "C# Book", Price = 300, Category = Category.Books, IsAvailable = true, StockQuantity = 15, SupplierId = 2 },
                new Product { Id = 4, Name = "Notebook", Price = 30, Category = Category.Books, IsAvailable = false, StockQuantity = 50, SupplierId = 2 }
            );
        }
    }
}

