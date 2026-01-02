# Bug Tracking System - Frontend

## Overview
This is a React + TypeScript frontend for the Bug Tracking System, built with Vite for fast development.

## Features
- User authentication (Login/Register)
- Role-based access (User, Developer)
- Bug reporting with file attachments
- Bug listing and filtering
- Bug assignment (Developer only)
- Bug status updates (Developer only)
- Search functionality for unassigned bugs
- Responsive design

## Tech Stack
- React 18
- TypeScript
- React Router DOM (for routing)
- Axios (for API calls)
- Vite (build tool)

## Prerequisites
- Node.js 18+ and npm

## Setup Instructions

### 1. Install Dependencies
```bash
npm install
```

### 2. Configure API URL
The API URL is configured in `src/services/api.ts`. By default, it points to `http://localhost:5000/api`.

If your backend runs on a different port, update the `API_URL` constant:
```typescript
const API_URL = 'http://localhost:YOUR_PORT/api';
```

### 3. Run Development Server
```bash
npm run dev
```

The application will be available at http://localhost:3000

### 4. Build for Production
```bash
npm run build
```

The production build will be created in the `dist` folder.

## Project Structure
```
Frontend/
├── src/
│   ├── components/        # Reusable components
│   │   ├── Login.tsx
│   │   ├── Register.tsx
│   │   ├── Navbar.tsx
│   │   ├── CreateBug.tsx
│   │   ├── BugList.tsx
│   │   └── BugDetails.tsx
│   ├── pages/            # Page components
│   │   ├── AllBugs.tsx
│   │   ├── MyBugs.tsx
│   │   ├── AssignedBugs.tsx
│   │   └── UnassignedBugs.tsx
│   ├── contexts/         # React Context providers
│   │   └── AuthContext.tsx
│   ├── services/         # API services
│   │   └── api.ts
│   ├── types/           # TypeScript type definitions
│   │   └── index.ts
│   ├── App.tsx          # Main app component
│   ├── main.tsx         # Entry point
│   └── index.css        # Global styles
├── package.json
├── vite.config.ts
└── tsconfig.json
```

## Available Routes

### Public Routes
- `/login` - User login
- `/register` - User registration

### Protected Routes (Authenticated Users)
- `/` - All bugs list
- `/my-bugs` - User's reported bugs
- `/create-bug` - Report a new bug
- `/bugs/:id` - Bug details

### Developer-Only Routes
- `/assigned-bugs` - Bugs assigned to the developer
- `/unassigned-bugs` - Unassigned bugs with search functionality

## User Roles

### User
- Report bugs
- View all bugs
- View their own reported bugs
- Upload attachments

### Developer
- All User permissions
- View unassigned bugs
- Search bugs
- Assign bugs to themselves
- Update bug status
- View assigned bugs

## Features Overview

### Authentication
- JWT token-based authentication
- Token stored in localStorage
- Automatic token inclusion in API requests
- Automatic redirect on token expiration

### Bug Management
- Create bugs with title, description, severity, and reproduction steps
- Upload attachments (images, PDFs, logs, etc.)
- View bug details
- Filter bugs by assignment status
- Search functionality

### Developer Features
- Search unassigned bugs by title, description, or steps
- Assign bugs with one click
- Update bug status (Open → In Progress → Resolved → Closed)

## Environment Variables
You can create a `.env` file in the root directory:
```
VITE_API_URL=http://localhost:5000/api
```

Then update `src/services/api.ts` to use:
```typescript
const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';
```

## Troubleshooting

### CORS Issues
Make sure the backend API has CORS enabled for `http://localhost:3000` (or your frontend URL).

### API Connection Issues
- Verify the backend is running on the correct port
- Check the API URL in `src/services/api.ts`
- Check browser console for error messages

### Build Issues
- Clear node_modules and reinstall: `rm -rf node_modules && npm install`
- Clear Vite cache: `rm -rf node_modules/.vite`
