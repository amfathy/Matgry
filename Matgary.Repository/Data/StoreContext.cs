using Matgary.Core.Entities;
using Matgary.Repository.Data.DataSeed;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Matgary.Repository.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                Assembly.GetExecutingAssembly(),
                type => type.Namespace == "Matgary.Repository.Data.Configurations"
            );

            base.OnModelCreating(modelBuilder);

            // HasData records are included in the next EF Core migration.
            StoreContextSeed.SeedModel(modelBuilder);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
    }
}
