using Shop.Domain.Entities;
using Shop.Domain.Enums;

namespace Shop.Infrastructure.Persistence;

public static class ShopSeeder
{
    public static void Seed(ShopDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Customers.Any())
        {
            return;
        }

        db.Customers.AddRange(
            new Customer { Id = 1, Name = "Avery Stone", Email = "avery@example.com" },
            new Customer { Id = 2, Name = "Sam Rivera", Email = "sam@example.com" },
            new Customer { Id = 3, Name = "Jordan Lee", Email = "jordan@example.com" });

        db.Orders.AddRange(
            new Order
            {
                Id = 1001, CustomerId = 1, PlacedOn = new DateTime(2026, 1, 10), Total = 40.00m,
                Status = OrderStatus.Shipped, TrackingNumber = "TRK-1001"
            },
            new Order
            {
                Id = 1002, CustomerId = 1, PlacedOn = new DateTime(2026, 2, 14), Total = 25.50m,
                Status = OrderStatus.Cancelled, CancelledOn = new DateTime(2026, 2, 15)
            },
            new Order
            {
                Id = 1003, CustomerId = 1, PlacedOn = new DateTime(2026, 3, 2), Total = 99.99m,
                Status = OrderStatus.Pending
            },
            new Order
            {
                Id = 2001, CustomerId = 2, PlacedOn = new DateTime(2026, 1, 20), Total = 15.00m,
                Status = OrderStatus.Shipped, TrackingNumber = "TRK-2001"
            },
            new Order
            {
                Id = 2002, CustomerId = 2, PlacedOn = new DateTime(2026, 3, 5), Total = 60.00m,
                Status = OrderStatus.Pending
            });

        db.SaveChanges();
    }
}
