# Bug Tracking System - Complete Setup Guide

This guide will walk you through setting up and running the Bug Tracking System on your local machine.

## Prerequisites Installation

### 1. Install .NET 8 SDK
1. Visit https://dotnet.microsoft.com/download/dotnet/8.0
2. Download the .NET 8 SDK for Windows
3. Run the installer and follow the prompts
4. Verify installation by opening Command Prompt and running:
   ```bash
   dotnet --version
   ```
   You should see version 8.0.x

### 2. Install Node.js
1. Visit https://nodejs.org/
2. Download the LTS version (18.x or higher)
3. Run the installer and follow the prompts
4. Verify installation by opening Command Prompt and running:
   ```bash
   node --version
   npm --version
   ```

### 3. Install SQL Server
You have two options:

**Option A: SQL Server LocalDB (Recommended for development)**
- Usually installed with Visual Studio
- Verify by running: `sqllocaldb info`

**Option B: SQL Server Express**
1. Download from https://www.microsoft.com/en-us/sql-server/sql-server-downloads
2. Choose "Express" edition
3. Run the installer and follow the prompts

## Backend Setup

### Step 1: Navigate to Backend Directory
```bash
cd "c:\Users\Dinesh Paudel\Desktop\Parkash task\BugTrackingSystem\Backend\BugTrackingSystem.API"
```

### Step 2: Restore NuGet Packages
```bash
dotnet restore
```

### Step 3: Update Database Connection String (if needed)
Open `appsettings.json` and verify/update the connection string:

For LocalDB:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BugTrackingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

For SQL Server Express:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BugTrackingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### Step 4: Create Database
Run these commands from the `BugTrackingSystem.API` directory:

```bash
dotnet ef migrations add InitialCreate --project ../BugTrackingSystem.Infrastructure/BugTrackingSystem.Infrastructure.csproj

dotnet ef database update
```

If you get an error about `dotnet ef` not being found, install it:
```bash
dotnet tool install --global dotnet-ef
```

### Step 5: Run the Backend
```bash
dotnet run
```

You should see output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### Step 6: Verify Backend
Open your browser and go to:
- https://localhost:5001/swagger

You should see the Swagger API documentation page.

**Keep this terminal window open!** The backend needs to keep running.

## Frontend Setup

### Step 1: Open a New Terminal
Open a new Command Prompt or PowerShell window.

### Step 2: Navigate to Frontend Directory
```bash
cd "c:\Users\Dinesh Paudel\Desktop\Parkash task\BugTrackingSystem\Frontend"
```

### Step 3: Install Dependencies
```bash
npm install
```

This may take a few minutes.

### Step 4: Run the Frontend
```bash
npm run dev
```

You should see output like:
```
  VITE v5.0.8  ready in 500 ms

  ➜  Local:   http://localhost:3000/
  ➜  Network: use --host to expose
```

### Step 5: Open the Application
Open your browser and go to:
- http://localhost:3000

You should see the Bug Tracking System login page.

## First Time Usage

### 1. Register Your First User
1. Click "Register here"
2. Fill in the form:
   - Full Name: Your Name
   - Email: your.email@example.com
   - Password: password123 (minimum 6 characters)
   - Role: Select "User" or "Developer"
3. Click "Register"

### 2. Login
You'll be automatically logged in after registration, or you can:
1. Go to Login page
2. Enter your email and password
3. Click "Login"

### 3. Report Your First Bug
1. Click "Report Bug" in the navigation
2. Fill in the bug details:
   - Title: Test bug
   - Description: This is a test bug
   - Reproduction Steps: Step 1, Step 2, Step 3
   - Severity: Select Low, Medium, or High
   - Attachment (optional): Upload a screenshot
3. Click "Submit Bug Report"

### 4. Test Developer Features (if you registered as Developer)
1. Go to "Unassigned Bugs"
2. Search for bugs using the search bar
3. Click "Assign to Me" on a bug
4. Go to "My Assigned Bugs"
5. Click on a bug to view details
6. Update the status using the dropdown

## Troubleshooting

### Backend Issues

**Problem: Port already in use**
```
Error: Unable to bind to https://localhost:5001
```
Solution: Change the port in `Properties/launchSettings.json`

**Problem: Database connection failed**
```
Error: A network-related or instance-specific error occurred
```
Solution:
1. Verify SQL Server is running: `sqllocaldb info`
2. Start it if needed: `sqllocaldb start mssqllocaldb`
3. Check your connection string in `appsettings.json`

**Problem: Migration fails**
```
Error: Build failed
```
Solution:
1. Make sure you're in the `BugTrackingSystem.API` directory
2. Run: `dotnet build`
3. Fix any compilation errors
4. Try the migration again

### Frontend Issues

**Problem: npm install fails**
```
Error: ENOENT: no such file or directory
```
Solution:
1. Make sure you're in the correct directory
2. Try deleting `node_modules` and `package-lock.json`
3. Run `npm install` again

**Problem: API connection failed**
```
Error: Network Error
```
Solution:
1. Verify the backend is running (check http://localhost:5000/api/bugs)
2. Check CORS settings in backend `Program.cs`
3. Verify API URL in `src/services/api.ts`

**Problem: Login/Register doesn't work**
```
Error: 401 Unauthorized or CORS error
```
Solution:
1. Check browser console for detailed error
2. Verify backend is running
3. Clear browser cache and localStorage
4. Check backend logs for errors

### General Issues

**Problem: Changes not reflecting**
- Backend: Stop the server (Ctrl+C) and run `dotnet run` again
- Frontend: Clear browser cache (Ctrl+Shift+R) or restart dev server

**Problem: White screen in browser**
- Check browser console for errors (F12)
- Verify frontend is running on http://localhost:3000
- Check for JavaScript errors

## Testing the Application

### Test Scenario 1: User Flow
1. Register as User
2. Report a bug with attachment
3. View "My Reported Bugs"
4. View bug details

### Test Scenario 2: Developer Flow
1. Register as Developer
2. View "Unassigned Bugs"
3. Search for a bug
4. Assign bug to yourself
5. Go to "My Assigned Bugs"
6. Update bug status to "In Progress"
7. Update status to "Resolved"

### Test Scenario 3: Full Workflow
1. User reports a bug
2. Developer searches and finds the bug
3. Developer assigns the bug
4. Developer updates status through workflow
5. Bug is resolved and closed

## Next Steps

Now that your application is running, you can:
1. Explore all the features
2. Test different user roles
3. Try the search functionality
4. Upload different types of attachments
5. Modify the code to add new features

## Production Deployment

For production deployment:
1. Update JWT secret key in `appsettings.json`
2. Use environment variables for sensitive data
3. Enable HTTPS
4. Use a production SQL Server database
5. Build frontend: `npm run build`
6. Publish backend: `dotnet publish -c Release`
7. Deploy to hosting service (Azure, AWS, etc.)

## Support

If you encounter any issues:
1. Check this guide's Troubleshooting section
2. Review the README.md files in Backend and Frontend folders
3. Check the API documentation at https://localhost:5001/swagger
4. Review browser console and backend logs for errors

Happy bug tracking!
