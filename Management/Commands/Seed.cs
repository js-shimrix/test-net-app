using net_app.Data;

namespace net_app.Management.Commands;

public class Seed : IManageCommand
{
    public async Task RunAsync(IServiceProvider services, string[] args)
    {
        var db = services.GetRequiredService<AppDbContext>();
        Console.WriteLine("Seeding database...");
        await DbSeeder.SeedAsync(db);
        Console.WriteLine("Done.");
    }
}
