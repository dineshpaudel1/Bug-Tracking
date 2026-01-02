# Bug Tracking System

A full-stack bug tracking application built with React (TypeScript) frontend and .NET 8 Web API backend.

## Overview

This Bug Tracking System allows users to report bugs, developers to assign and track them, and provides comprehensive bug management features with role-based access control.

## Features

### Core Features
- **User Authentication & Authorization**: JWT-based authentication with role-based access (User, Developer)
- **Bug Reporting**: Users can report bugs with detailed information including title, description, severity levels, and reproduction steps
- **File Attachments**: Support for uploading screenshots, logs, and other files
- **Bug Assignment**: Developers can assign bugs to themselves
- **Status Tracking**: Track bug progress through statuses (Open, In Progress, Resolved, Closed)
- **Search Functionality**: Search unassigned bugs by multiple fields
- **Clean Architecture**: Separation of concerns with layered architecture

### User Roles

#### User
- Report bugs with detailed information
- View all bugs in the system
- View their own reported bugs
- Attach files to bug reports

#### Developer
- All User permissions
- View and search unassigned bugs
- Assign bugs to themselves
- Update bug status
- View bugs assigned to them

## Tech Stack

### Backend
- .NET 8 Web API
- ASP.NET Core Identity (Authentication)
- Entity Framework Core 8 (ORM)
- SQL Server (Database)
- JWT Bearer Authentication
- Swagger/OpenAPI (API Documentation)

### Frontend
- React 18
- TypeScript
- React Router DOM
- Axios
- Vite

## Architecture

The solution follows **Clean Architecture** principles:

```
Backend/
├── BugTrackingSystem.API/          # Presentation Layer
│   ├── Controllers/                # API endpoints
│   ├── Middleware/                 # Exception handling
│   └── Program.cs                  # App configuration
├── BugTrackingSystem.Core/         # Domain Layer
│   ├── Entities/                   # Domain models
│   ├── DTOs/                       # Data transfer objects
│   ├── Enums/                      # Enumerations
│   └── Interfaces/                 # Contracts
└── BugTrackingSystem.Infrastructure/ # Infrastructure Layer
    ├── Data/                       # DbContext
    ├── Repositories/               # Data access
    └── Services/                   # Business logic

Frontend/
├── src/
│   ├── components/                 # Reusable components
│   ├── pages/                      # Page components
│   ├── contexts/                   # React contexts
│   ├── services/                   # API services
│   └── types/                      # TypeScript types
```

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- SQL Server (LocalDB or full SQL Server)

### Backend Setup

1. Navigate to the backend directory:
```bash
cd BugTrackingSystem/Backend/BugTrackingSystem.API
```

2. Update the database connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BugTrackingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

3. Run database migrations:
```bash
dotnet ef migrations add InitialCreate --project ../BugTrackingSystem.Infrastructure/BugTrackingSystem.Infrastructure.csproj
dotnet ef database update
```

4. Run the API:
```bash
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

### Frontend Setup

1. Navigate to the frontend directory:
```bash
cd BugTrackingSystem/Frontend
```

2. Install dependencies:
```bash
npm install
```

3. Run the development server:
```bash
npm run dev
```

The frontend will be available at http://localhost:3000

## API Documentation

Once the backend is running, visit the Swagger UI at https://localhost:5001/swagger for complete API documentation.

### Key Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

#### Bugs
- `GET /api/bugs` - Get all bugs
- `GET /api/bugs/{id}` - Get bug by ID
- `POST /api/bugs` - Create new bug
- `GET /api/bugs/my-reported` - Get user's reported bugs
- `GET /api/bugs/my-assigned` - Get developer's assigned bugs
- `GET /api/bugs/unassigned` - Get unassigned bugs
- `GET /api/bugs/search?searchTerm={term}` - Search bugs
- `POST /api/bugs/{id}/assign` - Assign bug to developer
- `PATCH /api/bugs/{id}/status` - Update bug status
- `POST /api/bugs/{id}/attachments` - Upload attachment

## Database Schema

### Main Tables
- **AspNetUsers** - User accounts with Identity
- **Bugs** - Bug reports
- **BugAttachments** - File attachments
- **BugComments** - Comments on bugs
- **AspNetRoles** - User roles
- **AspNetUserRoles** - User-role relationships

### Key Relationships
- Bug → User (ReportedBy): Many-to-One
- Bug → User (AssignedTo): Many-to-One (nullable)
- Bug → BugAttachments: One-to-Many
- Bug → BugComments: One-to-Many

## Security Features
- JWT token-based authentication
- Role-based authorization
- Password hashing with ASP.NET Core Identity
- Global exception handling
- Input validation
- File upload restrictions

## Default Test Users

After running the application, you can register users with different roles:

**User Role:**
- Can report bugs and view their reported bugs

**Developer Role:**
- Can do everything a User can do
- Can assign bugs and update status

## Development

### Backend Development
```bash
cd Backend/BugTrackingSystem.API
dotnet watch run
```

### Frontend Development
```bash
cd Frontend
npm run dev
```

## Building for Production

### Backend
```bash
cd Backend/BugTrackingSystem.API
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd Frontend
npm run build
```

The production build will be in the `dist` folder.

## Project Highlights

✅ Clean Architecture with separation of concerns
✅ Repository Pattern and Unit of Work
✅ Dependency Injection throughout
✅ Entity Framework Core Code-First approach
✅ JWT Authentication with role-based authorization
✅ Global exception handling middleware
✅ File upload functionality
✅ TypeScript for type safety
✅ Responsive UI design
✅ RESTful API design
✅ Swagger API documentation

## Future Enhancements
- Email notifications
- Bug comments system
- Advanced filtering and sorting
- Bug priority levels
- Audit logs
- Dashboard with statistics
- Real-time updates with SignalR
- Unit and integration tests

## License
This project is for educational purposes.

## Support
For issues and questions, please create an issue in the repository.
