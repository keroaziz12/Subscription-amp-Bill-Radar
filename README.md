# Subscription & Bill Radar

Subscription & Bill Radar is an ASP.NET Core MVC web application for tracking recurring subscriptions and bills. It provides a dashboard for managing services, billing cycles, due dates, and active or inactive subscriptions.

## Features

- Add subscriptions and recurring bills.
- Store monthly and yearly billing cycles.
- Calculate the estimated monthly total, including yearly bills divided over 12 months.
- Display the next due date for active subscriptions.
- Filter subscriptions by all, active, or inactive status.
- Activate, deactivate, and delete subscriptions.
- Persist data with Entity Framework Core and SQL Server.

## Technology Stack

- .NET 10
- ASP.NET Core MVC with Razor views
- Entity Framework Core 10
- SQL Server 2025
- Bootstrap

## Prerequisites

- .NET 10 SDK
- SQL Server (local instance or a free MSSQL database on MonsterASP.NET)
- Visual Studio 2026 or another .NET-compatible IDE



   Set the `ConnectionStrings__DefaultConnection` environment variable to your SQL Server connection string (see [DEPLOY.md](DEPLOY.md)). The app applies migrations automatically at startup.

3. Apply the existing Entity Framework Core migrations:

   ```bash
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open the HTTPS URL displayed in the terminal. The subscriptions dashboard is the default route.

## Database Migrations

After changing an entity or the database context, create a migration and apply it:

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

## Project Structure

```text
Controllers/       MVC controllers
Date/              Entity Framework Core database context
Models/            Subscription entities
ViewModels/        Dashboard view models
Views/             Razor views
Migrations/        Entity Framework Core migrations
wwwroot/           CSS, JavaScript, and frontend libraries
```

## Deployment

See [DEPLOY.md](DEPLOY.md) for a step-by-step guide to deploying to MonsterASP.NET from GitHub with a free MSSQL database.

## Build

```bash
dotnet build
```

## License

No license has been specified for this project yet.
