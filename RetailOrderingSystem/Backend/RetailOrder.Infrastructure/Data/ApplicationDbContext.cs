using Microsoft.EntityFrameworkCore;
using RetailOrder.Core.Entities;
using RetailOrder.Core.Enums;

namespace RetailOrder.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Packaging> Packagings { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<StoreSetting> StoreSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");

            // Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Pizza", Description = "Delicious pizzas" },
                new Category { Id = 2, Name = "Cold Drinks", Description = "Refreshing beverages" },
                new Category { Id = 3, Name = "Breads", Description = "Fresh breads" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "InHouse", Description = "Our own brand" },
                new Brand { Id = 2, Name = "PepsiCo", Description = "Pepsi beverages" },
                new Brand { Id = 3, Name = "Coca-Cola", Description = "Coke beverages" }
            );

            modelBuilder.Entity<Packaging>().HasData(
                new Packaging { Id = 1, Name = "Box" },
                new Packaging { Id = 2, Name = "Bottle" },
                new Packaging { Id = 3, Name = "Can" },
                new Packaging { Id = 4, Name = "Paper Bag" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Margherita", Description = "Classic cheese pizza", Price = 9.99m, StockQuantity = 100, CategoryId = 1, BrandId = 1, PackagingId = 1, ImageUrl = "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=500" },
                new Product { Id = 2, Name = "Veg Supreme", Description = "Loaded with veggies", Price = 12.99m, StockQuantity = 100, CategoryId = 1, BrandId = 1, PackagingId = 1, ImageUrl = "https://images.unsplash.com/photo-1604382355076-af4b0eb60143?w=500" },
                new Product { Id = 3, Name = "Farmhouse", Description = "Farm fresh pizza", Price = 14.99m, StockQuantity = 100, CategoryId = 1, BrandId = 1, PackagingId = 1, ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500" },
                new Product { Id = 4, Name = "Pepsi", Description = "Chilled Pepsi", Price = 1.99m, StockQuantity = 200, CategoryId = 2, BrandId = 2, PackagingId = 2, ImageUrl = "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500" },
                new Product { Id = 5, Name = "Coke", Description = "Chilled Coke", Price = 1.99m, StockQuantity = 200, CategoryId = 2, BrandId = 3, PackagingId = 3, ImageUrl = "https://images.unsplash.com/photo-1554866585-cd94860890b7?w=500" },
                new Product { Id = 6, Name = "Sprite", Description = "Lemon lime soda", Price = 1.99m, StockQuantity = 200, CategoryId = 2, BrandId = 3, PackagingId = 3, ImageUrl = "https://images.unsplash.com/photo-1625772299848-391b6a87d7b3?w=500" },
                new Product { Id = 7, Name = "Garlic Bread", Description = "Freshly baked garlic bread", Price = 4.99m, StockQuantity = 50, CategoryId = 3, BrandId = 1, PackagingId = 4, ImageUrl = "/assets/garlic_bread.png" },
                new Product { Id = 8, Name = "Cheese Bread", Description = "Bread stuffed with cheese", Price = 5.99m, StockQuantity = 50, CategoryId = 3, BrandId = 1, PackagingId = 4, ImageUrl = "/assets/cheese_bread.png" },
                new Product { Id = 9, Name = "Brown Bread", Description = "Healthy brown bread", Price = 3.99m, StockQuantity = 50, CategoryId = 3, BrandId = 1, PackagingId = 4, ImageUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=500" }
            );

        }
    }
}
