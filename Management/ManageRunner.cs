using System.Reflection;

namespace net_app.Management;

public static class ManageRunner
{
    private static readonly Dictionary<string, IManageCommand> _commands = Assembly
        .GetExecutingAssembly()
        .GetTypes()
        .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IManageCommand).IsAssignableFrom(t))
        .ToDictionary(
            t => t.Name.ToLowerInvariant(),
            t => (IManageCommand)Activator.CreateInstance(t)!
        );

    public static async Task<bool> TryRunAsync(string[] args, IServiceProvider services)
    {
        var commandName = args.FirstOrDefault();
        if (commandName is null || !_commands.TryGetValue(commandName, out var command))
            return false;

        // Create a child scope so scoped services (e.g. AppDbContext) can be resolved safely.
        // Resolving them from the root container would make them live for the app's lifetime — effectively singletons,
        // which would cause long living connections - bad practice - that runtime anyway kills
        using var scope = services.CreateScope();
        await command.RunAsync(scope.ServiceProvider);
        return true;
    }

    public static void PrintAvailable()
    {
        Console.WriteLine("Available commands:");
        foreach (var name in _commands.Keys)
            Console.WriteLine($"  {name}");
    }
}
