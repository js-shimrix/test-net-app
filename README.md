# net-app

## Getting Started

After cloning, restore NuGet packages before running or opening the project in an IDE:

```bash
dotnet restore
```

Run this again whenever you add or update a package in `.csproj`. Without it, the IDE linter won't resolve dependencies and will show false errors.

## Database Migrations

Use the `migrate` Docker Compose service to manage EF Core migrations without any local .NET tooling setup:

```bash
# Generate a new migration
docker compose run migrate migrations add <MigrationName>

# Apply migrations
docker compose run migrate database update

# List migrations
docker compose run migrate migrations list

# Remove last migration
docker compose run migrate migrations remove
```

The service requires the `db` container to be running (`docker compose up -d db`). Generated migration files are written directly to your local `./Migrations` folder via the bind mount.

## Management Commands

Run a management command instead of starting the web server:

```bash
# Locally
dotnet run manage <command> [args]

# Via Docker
docker compose run web dotnet run manage <command> [args]
```

| Command | Description |
|---|---|
| `migrate` | Apply pending EF Core migrations |
| `seed` | Seed the database with initial data |

Adding a new command: create a class in `Management/Commands/` that implements `IManageCommand`. It is picked up automatically — no registration needed.
