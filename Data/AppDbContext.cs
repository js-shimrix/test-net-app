using Microsoft.EntityFrameworkCore;
using net_app.Models;

namespace net_app.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
