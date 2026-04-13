using Microsoft.EntityFrameworkCore;
using net_app.Models;

namespace net_app.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync())
            return;

        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 999.99m, Stock = 10 },
            new Product { Name = "Mechanical Keyboard", Price = 149.99m, Stock = 50 },
            new Product { Name = "Monitor", Price = 399.99m, Stock = 25 },
            new Product { Name = "Mouse", Price = 49.99m, Stock = 100 },
            new Product { Name = "Webcam", Price = 79.99m, Stock = 30 }
        );

        await db.SaveChangesAsync();
    }
}
