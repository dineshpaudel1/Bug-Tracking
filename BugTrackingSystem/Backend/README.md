# Bug Tracking System - Backend API

## Overview
This is a .NET 8 Web API for a Bug Tracking System with ASP.NET Core Identity, JWT authentication, Entity Framework Core, and clean architecture.

## Architecture
The solution follows a clean architecture pattern with three main projects:

- **BugTrackingSystem.Core**: Domain entities, DTOs, interfaces, and enums
- **BugTrackingSystem.Infrastructure**: Data access, repositories, and services implementation
- **BugTrackingSystem.API**: Web API controllers, middleware, and configuration

## Features
- User authentication and registration
- Role-based authorization (User, Developer)
- Bug reporting with attachments
- Bug assignment and status tracking
- Search functionality for unassigned bugs
- Global exception handling
- JWT token-based authentication

## Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full SQL Server)
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Install .NET 8 SDK
Download and install from: https://dotnet.microsoft.com/download/dotnet/8.0

### 2. Update Database Connection String
Edit `BugTrackingSystem.API/appsettings.json` and update the connection string if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BugTrackingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### 3. Run Database Migrations
Open a terminal in the `Backend` directory and run:
```bash
cd BugTrackingSystem.API
dotnet ef migrations add InitialCreate --project ../BugTrackingSystem.Infrastructure/BugTrackingSystem.Infrastructure.csproj
dotnet ef database update
```

### 4. Run the API
```bash
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and get JWT token

### Bugs
- `GET /api/bugs` - Get all bugs
- `GET /api/bugs/{id}` - Get bug by ID
- `POST /api/bugs` - Create a new bug
- `GET /api/bugs/my-reported` - Get bugs reported by current user
- `GET /api/bugs/my-assigned` - Get bugs assigned to current developer
- `GET /api/bugs/unassigned` - Get unassigned bugs (Developer only)
- `GET /api/bugs/search?searchTerm=text` - Search unassigned bugs (Developer only)
- `POST /api/bugs/{id}/assign` - Assign bug to current developer
- `PATCH /api/bugs/{id}/status` - Update bug status
- `POST /api/bugs/{id}/attachments` - Upload attachment to bug

## User Roles
- **User**: Can report bugs and view their own reported bugs
- **Developer**: Can assign bugs to themselves, update bug status, and search bugs

## Technologies Used
- ASP.NET Core 8.0
- Entity Framework Core 8.0
- ASP.NET Core Identity
- JWT Authentication
- SQL Server
- Swagger/OpenAPI

## Project Structure
```
Backend/
├── BugTrackingSystem.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Program.cs
│   └── appsettings.json
├── BugTrackingSystem.Core/
│   ├── Entities/
│   ├── DTOs/
│   ├── Enums/
│   └── Interfaces/
├── BugTrackingSystem.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── Services/
└── BugTrackingSystem.sln
```

## Security Notes
- Change the JWT secret key in `appsettings.json` before deploying to production
- Use environment variables for sensitive configuration
- Enable HTTPS in production
- Implement rate limiting and other security measures
