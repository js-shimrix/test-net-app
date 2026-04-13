using Microsoft.EntityFrameworkCore;
using net_app.Data;

namespace net_app.Management.Commands;

public class Migrate : IManageCommand
{
    public async Task RunAsync(IServiceProvider services, string[] args)
    {
        var db = services.GetRequiredService<AppDbContext>();
        Console.WriteLine("Applying migrations...");
        await db.Database.MigrateAsync();
        Console.WriteLine("Done.");
    }
}
