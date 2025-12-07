# TrustFrame - Setup Guide

## Prerequisites

- **.NET 10.0 SDK** or later ([Download](https://dotnet.microsoft.com/download))
- **SQL Server** (or SQLite for development)
- **Visual Studio 2022** or **VS Code** (recommended)
- **Git** (for cloning the repository)

## Quick Start

### 1. Clone and Restore

```bash
# Navigate to project directory
cd TrustFrame-main

# Restore NuGet packages
dotnet restore
```

### 2. Configure Database

#### Option A: SQLite (Development - Easiest)

Update `appsettings.json` in `TrustFrame.Web`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=trustframe.db"
  }
}
```

#### Option B: SQL Server

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TrustFrame;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Create Database

```bash
# Navigate to Infrastructure project
cd src/TrustFrame.Infrastructure

# Create migration
dotnet ef migrations add InitialCreate --startup-project ../TrustFrame.Web

# Apply migration
dotnet ef database update --startup-project ../TrustFrame.Web
```

### 4. Run the Application

```bash
# Navigate to Web project
cd src/TrustFrame.Web

# Run the application
dotnet run
```

The application will be available at:
- **Web UI**: `https://localhost:5001` or `http://localhost:5000`
- **API**: `https://localhost:5001/api` or `http://localhost:5000/api`

### 5. Initial Setup

1. Navigate to the application in your browser
2. Register a new user (first user becomes admin)
3. Log in and access the Admin Panel
4. Configure security settings as needed

## Project Structure

```
TrustFrame/
├── src/
│   ├── TrustFrame.Core/              # Domain layer
│   ├── TrustFrame.Infrastructure/    # Data access
│   ├── TrustFrame.Security/          # Security modules
│   ├── TrustFrame.Shared/            # Shared code
│   ├── TrustFrame.Web/               # Blazor Web App
│   └── TrustFrame.Api/               # RESTful API
├── tests/                            # Test projects
└── docs/                             # Documentation
```

## Configuration

### Security Modes

By default, all vulnerabilities are set to **Secure** mode. To enable vulnerable mode for demonstrations:

1. Log in as admin
2. Navigate to Admin Panel > Security Settings
3. Toggle the security mode for specific vulnerabilities

**⚠️ Warning:** Vulnerable mode should only be used in development/demo environments!

### Environment Variables

Create `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=trustframe.db"
  }
}
```

## Development

### Building the Solution

```bash
# Build all projects
dotnet build

# Build specific project
dotnet build src/TrustFrame.Web/TrustFrame.Web.csproj
```

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/TrustFrame.UnitTests/
```

### Adding a New Migration

```bash
cd src/TrustFrame.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../TrustFrame.Web
```

### Updating Database

```bash
cd src/TrustFrame.Infrastructure
dotnet ef database update --startup-project ../TrustFrame.Web
```

## Troubleshooting

### Database Connection Issues

- Ensure SQL Server is running (if using SQL Server)
- Check connection string in `appsettings.json`
- Verify database exists

### Migration Issues

- Delete `Migrations` folder and recreate
- Ensure database is accessible
- Check EF Core tools are installed: `dotnet tool install --global dotnet-ef`

### Port Already in Use

Change ports in `Properties/launchSettings.json`:

```json
{
  "applicationUrl": "http://localhost:5001;https://localhost:5002"
}
```

## Next Steps

1. **Explore Vulnerabilities**: Navigate to the Vulnerability Labs section
2. **Review Documentation**: Check `docs/vulnerabilities/` for detailed explanations
3. **Test API**: Use Swagger UI at `/swagger`
4. **Monitor Security Events**: Check the Security Dashboard

## Support

For issues or questions:
- Check the documentation in `docs/`
- Review `ARCHITECTURE.md` for design decisions
- See `IMPLEMENTATION_PLAN.md` for development roadmap

---

*Happy secure coding!*

