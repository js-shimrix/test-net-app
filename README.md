# net-app

## Management Commands

Run a management command instead of starting the web server:

```bash
dotnet run manage <command> [args]
```

| Command | Description |
|---|---|
| `migrate` | Apply pending EF Core migrations |
| `seed` | Seed the database with initial data |

Adding a new command: create a class in `Management/Commands/` that implements `IManageCommand`. It is picked up automatically — no registration needed.
