using System;
using System.Linq;
using Matgary.Core.Entities;
using Matgary.Core.Enums;
using Matgary.Core.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace Matgary.Repository.Data.DataSeed;

/// <summary>
/// Deterministic EF Core model seed data.
/// These records are inserted by migrations generated after this seed data
/// is added to the model. They are intentionally kept separate from runtime
/// startup logic so a local migration can create the data.
/// </summary>
public static class StoreContextSeed
{
    private const int FirstSeedId = 1001;
    private const int RecordCount = 25;
    private const int ProductCount = 30;

    private static readonly string[] BrandNames =
    [
        "Starbucks", "Costa", "Cilantro", "TBS", "On The Run",
        "Caribou", "Krispy Kreme", "Dunkin", "Coffee Bean", "Espresso Lab",
        "Bean Street", "Roastery", "Daily Grind", "Urban Cup", "Brew House",
        "Green Mug", "Cafe Nova", "Morning Roast", "Sweet Crumbs", "Bake Corner",
        "Cocoa Works", "Fresh Bites", "The Coffee Spot", "Brew and Co", "Golden Bean"
    ];

    private static readonly string[] TypeNames =
    [
        "Frappuccino", "Latte", "Mocha", "Macchiato", "Matcha",
        "Cake", "Donuts", "Salad", "Tea", "Espresso",
        "Americano", "Cappuccino", "Cold Brew", "Iced Coffee", "Sandwich",
        "Muffin", "Croissant", "Brownie", "Cookies", "Smoothie",
        "Juice", "Wrap", "Bagel", "Cheesecake", "Pastry"
    ];

    private static readonly string[] ProductNames =
    [
        "Double Caramel Frappuccino",
        "White Chocolate Mocha",
        "Iced Cafe Latte",
        "Classic Cappuccino",
        "Iced Caramel Macchiato",
        "Hot Caramel Macchiato",
        "Iced Matcha Latte",
        "Honey Cake",
        "Blueberry Cheesecake",
        "Glazed Donuts",
        "Greek Salad",
        "Chocolate Muffin",
        "Butter Croissant",
        "Classic Brownie",
        "Chocolate Chip Cookies",
        "Mango Smoothie",
        "Fresh Orange Juice",
        "Chicken Wrap",
        "Sesame Bagel",
        "Vanilla Pastry",
        "Americano",
        "Cold Brew Coffee",
        "Caramel Latte",
        "Strawberry Cake",
        "Espresso Double Shot",
        "Turkey Sandwich",
        "Iced Green Tea",
        "Chocolate Mocha",
        "Cinnamon Roll",
        "Classic Donut"
    ];

    private static readonly string[] ProductImages =
    [
        "images/products/sb-ang1.png",
        "images/products/sb-ang2.png",
        "images/products/sb-core1.png",
        "images/products/sb-core2.png",
        "images/products/sb-react1.png",
        "images/products/sb-ts1.png",
        "images/products/hat-core1.png",
        "images/products/hat-react1.png",
        "images/products/hat-react2.png"
    ];

    private static readonly string[] DeliveryNames =
    [
        "Standard", "Express", "Same Day", "Overnight", "Economy",
        "Priority", "Morning Slot", "Evening Slot", "Weekend", "Scheduled",
        "Pickup Point", "Store Pickup", "Local Courier", "Two Day", "Next Day",
        "International Economy", "International Express", "Fragile Care",
        "Cold Chain", "Bulk Delivery", "Business Route", "Residential Plus",
        "Contactless", "Premium Courier", "Flexible Window"
    ];

    private static readonly string[] DeliveryDescriptions =
    [
        "Delivery within five to seven business days.",
        "Delivery within one to two business days.",
        "Delivery on the same business day where available.",
        "Next business day delivery before the end of the day.",
        "Low-cost delivery within seven to ten business days.",
        "Priority handling and faster dispatch.",
        "Delivery during the morning time window.",
        "Delivery during the evening time window.",
        "Delivery on a Saturday or Sunday where available.",
        "Customer-selected delivery date and time.",
        "Delivery to a selected collection point.",
        "Collect the order directly from the store.",
        "Delivery by a local courier partner.",
        "Delivery within two business days.",
        "Delivery on the next business day.",
        "International economy shipping service.",
        "International priority shipping service.",
        "Extra handling for fragile packages.",
        "Temperature-controlled delivery service.",
        "Delivery for large or bulk orders.",
        "Scheduled delivery for business addresses.",
        "Delivery service for residential addresses.",
        "Contactless delivery at the requested location.",
        "Premium courier handling and tracking.",
        "Flexible delivery window agreed with the customer."
    ];

    /// <summary>
    /// Adds seed data to the EF Core model. EF Core writes this data into
    /// the migration when you run "dotnet ef migrations add ...".
    /// </summary>
    public static void SeedModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductBrand>().HasData(CreateBrands());
        modelBuilder.Entity<ProductType>().HasData(CreateTypes());
        modelBuilder.Entity<Product>().HasData(CreateProducts());
        modelBuilder.Entity<DeliveryMethod>().HasData(CreateDeliveryMethods());
        modelBuilder.Entity<ShoppingCart>().HasData(CreateShoppingCarts());
        modelBuilder.Entity<CartItem>().HasData(CreateCartItems());
        modelBuilder.Entity<Order>().HasData(CreateOrders());

        // OrderAddress is an owned value object, not a separate DbSet/table.
        modelBuilder.Entity<Order>()
            .OwnsOne(order => order.ShippingAddress)
            .HasData(CreateShippingAddresses());

        modelBuilder.Entity<OrderItem>().HasData(CreateOrderItems());
        modelBuilder.Entity<Payment>().HasData(CreatePayments());
        modelBuilder.Entity<StockMovement>().HasData(CreateStockMovements());
        modelBuilder.Entity<ProductReview>().HasData(CreateProductReviews());
    }

    private static ProductBrand[] CreateBrands() =>
        BrandNames.Select((name, index) => new ProductBrand
        {
            Id = FirstSeedId + index,
            Name = name
        }).ToArray();

    private static ProductType[] CreateTypes() =>
        TypeNames.Select((name, index) => new ProductType
        {
            Id = FirstSeedId + index,
            Name = name
        }).ToArray();

    private static Product[] CreateProducts() =>
        Enumerable.Range(1, ProductCount).Select(index => new Product
        {
            Id = FirstSeedId + index - 1,
            Name = ProductNames[index - 1],
            Description = $"Matgry sample product {index:00}. This description is for local development and API testing.",
            PictureURL = ProductImages[(index - 1) % ProductImages.Length],
            Price = 25m + ((index * 17) % 230),
            BrandId = FirstSeedId + ((index - 1) % RecordCount),
            TypeId = FirstSeedId + ((index * 7 - 1) % RecordCount),
            productBrand = null!,
            productType = null!
        }).ToArray();

    private static DeliveryMethod[] CreateDeliveryMethods() =>
        Enumerable.Range(1, RecordCount).Select(index => new DeliveryMethod
        {
            Id = FirstSeedId + index - 1,
            ShortName = DeliveryNames[index - 1],
            Description = DeliveryDescriptions[index - 1],
            Cost = 15m + (index * 3m)
        }).ToArray();

    private static ShoppingCart[] CreateShoppingCarts() =>
        Enumerable.Range(1, RecordCount).Select(index => new ShoppingCart
        {
            Id = FirstSeedId + index - 1,
            UserId = DemoUserId(index)
        }).ToArray();

    private static CartItem[] CreateCartItems() =>
        Enumerable.Range(1, ProductCount).Select(index => new CartItem
        {
            Id = FirstSeedId + index - 1,
            ShoppingCartId = FirstSeedId + ((index - 1) % RecordCount),
            ProductId = FirstSeedId + index - 1,
            Quantity = 1 + (index % 4),
            ShoppingCart = null!,
            Product = null!
        }).ToArray();

    private static Order[] CreateOrders() =>
        Enumerable.Range(1, RecordCount).Select(index => new Order
        {
            Id = FirstSeedId + index - 1,
            UserId = DemoUserId(index),
            OrderDate = new DateTime(2025, 1, 1, 10, 0, 0, DateTimeKind.Utc).AddDays(index),
            SubTotal = GetOrderSubTotal(index),
            DeliveryMethodId = FirstSeedId + index - 1,
            DeliveryMethod = null!,
            ShippingAddress = null!
        }).ToArray();

    private static object[] CreateShippingAddresses() =>
        Enumerable.Range(1, RecordCount).Select(index => (object)new
        {
            OrderId = FirstSeedId + index - 1,
            FirstName = $"DemoFirst{index:00}",
            LastName = $"DemoLast{index:00}",
            Street = $"{index} Sample Street",
            City = index % 2 == 0 ? "Giza" : "Cairo",
            Country = "Egypt",
            PhoneNumber = $"+20100000{index:0000}"
        }).ToArray();

    private static OrderItem[] CreateOrderItems() =>
        Enumerable.Range(1, ProductCount).Select(index =>
        {
            var productIndex = index;
            var product = ProductNames[productIndex - 1];

            return new OrderItem
            {
                Id = FirstSeedId + index - 1,
                OrderId = FirstSeedId + ((index - 1) % RecordCount),
                ProductId = FirstSeedId + productIndex - 1,
                ProductName = product,
                PictureUrl = ProductImages[(productIndex - 1) % ProductImages.Length],
                Price = 25m + ((productIndex * 17) % 230),
                Quantity = 1 + (index % 3),
                Order = null!,
                Product = null!
            };
        }).ToArray();

    private static Payment[] CreatePayments() =>
        Enumerable.Range(1, RecordCount).Select(index => new Payment
        {
            Id = FirstSeedId + index - 1,
            OrderId = FirstSeedId + index - 1,
            PaymentIntentId = $"pi_matgry_seed_{index:0000}",
            Amount = GetOrderSubTotal(index) + (15m + index * 3m),
            Status = (PaymentStatus)((index - 1) % 4),
            Order = null!
        }).ToArray();

    private static StockMovement[] CreateStockMovements() =>
        Enumerable.Range(1, ProductCount).Select(index => new StockMovement
        {
            Id = FirstSeedId + index - 1,
            ProductId = FirstSeedId + index - 1,
            Quantity = 5 + index,
            Type = (StockMovementType)((index - 1) % 6),
            Reference = $"SEED-STOCK-{index:0000}",
            CreatedAt = new DateTime(2025, 2, 1, 9, 0, 0, DateTimeKind.Utc).AddDays(index),
            Product = null!
        }).ToArray();

    private static ProductReview[] CreateProductReviews() =>
        Enumerable.Range(1, ProductCount).Select(index => new ProductReview
        {
            Id = FirstSeedId + index - 1,
            ProductId = FirstSeedId + index - 1,
            UserId = DemoUserId(((index - 1) % RecordCount) + 1),
            Rating = ((index - 1) % 5) + 1,
            Comment = $"Sample review {index:00} for local API testing.",
            CreatedAt = new DateTime(2025, 3, 1, 12, 0, 0, DateTimeKind.Utc).AddDays(index),
            Product = null!
        }).ToArray();

    private static decimal GetOrderSubTotal(int index) => 150m + (index * 12m);

    private static string DemoUserId(int index) =>
        $"00000000-0000-0000-0000-{index:D12}";
}
