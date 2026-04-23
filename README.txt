================================================================================
                    EMPLOYEE MANAGEMENT SYSTEM
                         MINI PROJECT 2
================================================================================

STUDENT INFORMATION
================================================================================
Name: Paila Nookambika
Batch: Batch 7
Course: .NET8 FSD Python
Date: 17-04-2026

================================================================================
PROJECT OVERVIEW
================================================================================
The Employee Management System is a full-stack web application that allows 
HR administrators to manage employee records efficiently. It features 
user authentication, role-based access control, and complete CRUD operations 
for employee management.

This is Mini Project 2 - the evolution of Mini Project 1, where the frontend 
has been connected to a real .NET 8 Web API backend with SQL Server database.

================================================================================
TECHNOLOGY STACK
================================================================================
Backend:
  - .NET 8 Web API
  - Entity Framework Core (Code First)
  - SQL Server / LocalDB
  - JWT Authentication
  - BCrypt for password hashing

Frontend:
  - HTML5
  - CSS3 / Bootstrap 5
  - JavaScript (ES6+)
  - jQuery 3.x

Testing:
  - NUnit + Moq (Backend)
  - Jest (Frontend - from MP1)

================================================================================
PROJECT STRUCTURE
================================================================================
EMS-MiniProject2/
├── EMS.API/                    # Backend .NET 8 Web API
│   ├── Controllers/            # API endpoints
│   ├── Models/                 # Employee and AppUser entities
│   ├── DTOs/                   # Data transfer objects
│   ├── Data/                   # Database context
│   ├── Services/               # Business logic layer
│   └── Program.cs              # Application configuration
│
└── frontend/                   # Frontend application
    ├── index.html              # Main HTML file
    ├── css/                    # Stylesheets
    └── js/                     # JavaScript modules
        ├── config.js           # API configuration
        ├── authService.js      # Authentication service
        ├── storageService.js   # API communication layer
        └── app.js              # Main application logic

================================================================================
FEATURES IMPLEMENTED
================================================================================

1. USER AUTHENTICATION
   - Admin Signup with validation
   - Admin Login with JWT token
   - Password hashing using BCrypt
   - Session management

2. ROLE-BASED ACCESS CONTROL
   - Admin: Full CRUD access (Add, Edit, Delete, View)
   - Viewer: Read-only access (View only)
   - Role-based UI (buttons show/hide based on role)

3. DASHBOARD
   - Total Employees Count
   - Active Employees Count
   - Inactive Employees Count
   - Total Departments Count
   - Department-wise breakdown with percentages
   - Recent Employees list (last 5 added)

4. EMPLOYEE MANAGEMENT (CRUD)
   - Add new employee with validation
   - View employee details in modal
   - Edit existing employee information
   - Delete employee with confirmation

5. SEARCH & FILTER
   - Real-time search by name or email
   - Department filter dropdown
   - Status filter (All/Active/Inactive)
   - All filters work together (AND logic)

6. SORTING
   - Sort by Name (A-Z / Z-A)
   - Sort by Salary (Low-High / High-Low)
   - Sort by Join Date (Newest/Oldest)

7. PAGINATION
   - Server-side pagination
   - Page size of 10 records per page
   - Previous/Next navigation
   - Page number buttons

8. API DOCUMENTATION
   - Swagger / OpenAPI integration
   - Interactive API testing interface

================================================================================
DATABASE DESIGN
================================================================================

Employee Table:
  - Id (Primary Key, auto-increment)
  - FirstName, LastName
  - Email (Unique)
  - Phone
  - Department (Engineering, Marketing, HR, Finance, Operations)
  - Designation
  - Salary
  - JoinDate
  - Status (Active/Inactive)
  - CreatedAt, UpdatedAt (audit fields)

AppUser Table:
  - Id (Primary Key, auto-increment)
  - Username (Unique)
  - PasswordHash (BCrypt encrypted)
  - Role (Admin/Viewer)
  - CreatedAt

================================================================================
API ENDPOINTS
================================================================================

Authentication:
  POST   /api/Auth/register     - Register new user
  POST   /api/Auth/login        - Login and get JWT token

Employees:
  GET    /api/Employees         - Get paginated employee list (with filters)
  GET    /api/Employees/{id}    - Get employee by ID
  GET    /api/Employees/dashboard - Get dashboard statistics
  POST   /api/Employees         - Create new employee (Admin only)
  PUT    /api/Employees/{id}    - Update employee (Admin only)
  DELETE /api/Employees/{id}    - Delete employee (Admin only)

================================================================================
HOW TO RUN THE APPLICATION
================================================================================

PREREQUISITES:
  - .NET 8 SDK installed
  - SQL Server or LocalDB
  - Web browser (Chrome/Firefox/Edge recommended)

STEP 1: START THE BACKEND API
  Open Command Prompt / Terminal
  cd D:\EMS-MiniProject2\EMS.API
  dotnet run

  Expected output:
  Now listening on: http://localhost:5218
  Application started.

STEP 2: START THE FRONTEND
  Option A: Using VS Code Live Server
    - Open frontend folder in VS Code
    - Right-click index.html → Open with Live Server
  
  Option B: Using Python HTTP Server
    cd D:\EMS-MiniProject2\frontend
    python -m http.server 5500
  
  Option C: Double-click index.html (if CORS configured)

STEP 3: LOGIN
  Open browser to: http://localhost:5500
  Login with:
    Username: admin
    Password: admin123

================================================================================
HOW TO RUN TESTS
================================================================================

BACKEND TESTS (NUnit + Moq):
  cd D:\EMS-MiniProject2\EMS.Tests
  dotnet test

FRONTEND TESTS (Jest - from Mini Project 1):
  cd D:\EMS-MiniProject2\frontend
  npm install
  npm test

================================================================================
DEFAULT LOGIN CREDENTIALS
================================================================================

| Role    | Username | Password  | Access Level           |
|---------|----------|-----------|------------------------|
| Admin   | admin    | admin123  | Full CRUD access       |
| Viewer  | viewer   | viewer123 | Read-only access       |

================================================================================
VALIDATION RULES
================================================================================

Employee Form Validation:
  - All fields are required
  - Email must be valid format and unique
  - Phone must be 10 digits
  - Salary must be a positive number
  - Join Date cannot be in the future

Authentication Validation:
  - Username minimum 3 characters
  - Password minimum 6 characters
  - Password and Confirm Password must match
  - Username must be unique

================================================================================
TROUBLESHOOTING
================================================================================

Issue: API won't start
Solution: Make sure port 5218 is not in use. Change port in launchSettings.json

Issue: Frontend cannot connect to API
Solution: Check config.js has correct API_BASE_URL (http://localhost:5218/api)

Issue: Login returns 401 Unauthorized
Solution: Run database migrations first (dotnet ef database update)

Issue: CORS error in browser
Solution: API has CORS configured to allow all origins for development

Issue: Database connection error
Solution: Update connection string in appsettings.json for your SQL Server

================================================================================
WHAT'S NEW IN MINI PROJECT 2 (vs Mini Project 1)
================================================================================

| Feature           | Mini Project 1        | Mini Project 2                    |
|-------------------|-----------------------|-----------------------------------|
| Data Storage      | In-memory (data.js)   | SQL Server Database               |
| Authentication    | Local object          | JWT + BCrypt hashed passwords     |
| Authorization     | Not implemented       | Role-based (Admin/Viewer)         |
| Search/Filter     | Client-side (JS)      | Server-side (SQL)                 |
| Sorting           | Client-side (JS)      | Server-side (SQL ORDER BY)        |
| Pagination        | Not implemented       | Server-side (SQL Skip/Take)       |
| API Documentation | None                  | Swagger / OpenAPI                 |
| Backend Tests     | None                  | NUnit + Moq                       |

================================================================================
KEY ARCHITECTURAL DECISIONS
================================================================================

1. Service Layer Pattern:
   - Business logic separated from controllers
   - AuthService and EmployeeService handle all operations

2. Repository Pattern:
   - IEmployeeRepository interface for data access
   - Allows unit testing with Moq

3. JWT Authentication:
   - Stateless authentication
   - Token stored in memory (not localStorage for security)

4. CORS Configuration:
   - Allows frontend (port 5500) to communicate with API (port 5218)

5. DTOs (Data Transfer Objects):
   - Prevents over-posting and exposure of entity models

================================================================================
FUTURE ENHANCEMENTS
================================================================================

- Add profile picture upload for employees
- Export employee data to Excel/PDF
- Email notifications for employee actions
- Advanced reporting and analytics
- Audit log for tracking changes
- Two-factor authentication


================================================================================
                                  *THANK YOU*
================================================================================