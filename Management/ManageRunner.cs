using System.Reflection;

namespace net_app.Management;

public static class ManageRunner
{
    // Auto-discovers all IManageCommand implementations in this assembly at startup.
    // Command name is derived from the class name, lowercased (e.g. Migrate → "migrate").
    // To add a command: create a class implementing IManageCommand — no registration needed.
    private static readonly Dictionary<string, IManageCommand> _commands = Assembly
        .GetExecutingAssembly()
        .GetTypes()
        .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IManageCommand).IsAssignableFrom(t))
        .ToDictionary(
            t => t.Name.ToLowerInvariant(),
            t => (IManageCommand)Activator.CreateInstance(t)!
        );

    // Usage: dotnet run manage <command> [args]
    // Returns true if a command was matched and run — callers should exit instead of starting the web server.
    public static async Task<bool> TryRunAsync(string[] args, IServiceProvider services)
    {
        if (args.FirstOrDefault() != "manage")
            return false;

        var commandName = args.ElementAtOrDefault(1);
        if (commandName is null || !_commands.TryGetValue(commandName, out var command))
        {
            Console.Error.WriteLine($"Unknown command: '{commandName ?? "(none)"}'");
            PrintAvailable();
            return false;
        }

        // Create a child scope so scoped services (e.g. AppDbContext) can be resolved safely.
        // Resolving them from the root container would make them live for the app's lifetime — effectively singletons,
        // which would cause long living connections - bad practice - that runtime anyway kills
        var commandArgs = args.Skip(2).ToArray();
        using var scope = services.CreateScope();
        await command.RunAsync(scope.ServiceProvider, commandArgs);
        return true;
    }

    public static void PrintAvailable()
    {
        Console.WriteLine("Available commands:");
        foreach (var name in _commands.Keys)
            Console.WriteLine($"  {name}");
    }
}
