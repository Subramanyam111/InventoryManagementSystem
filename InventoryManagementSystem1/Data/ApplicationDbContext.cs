using InventoryManagementSystem1.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        //public DbSet<CustomerProduct> CustomerProducts { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId);

            // Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Electronics" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "Admin User",
                    Email = "admin@test.com",
                    PasswordHash = "Admin@123",
                    Role = "Admin",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    UserId = 2,
                    FullName = "Customer User",
                    Email = "customer@test.com",
                    PasswordHash = "Customer@123",
                    Role = "Customer",
                    IsActive = true,
                    CreatedDate = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    ProductName = "HP Laptop",
                    CategoryId = 1,
                    Price = 70000.00m,
                    Quantity = 25,
                    CreatedDate = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
