# Leave Management System

A comprehensive Leave Management backend system built with Clean Architecture and Domain-Driven Design (DDD) principles using .NET 9.0.

## Architecture

The solution follows Clean Architecture with the following layers:

- **Domain Layer** (`LeaveManagement.Domain`): Core business entities, value objects, domain services, and repository interfaces
- **Application Layer** (`LeaveManagement.Application`): Use cases, DTOs, and application services using MediatR (CQRS pattern)
- **Infrastructure Layer** (`LeaveManagement.Infrastructure`): Data access (EF Core with SQL Server), repository implementations, and external services
- **Presentation Layer** (`LeaveManagment`): Web API controllers and application configuration

## Features

### 1. Leave Types
- Support for multiple leave types (Annual, Sick, Unpaid, etc.)
- Configurable rules per leave type:
  - Maximum days per year
  - Approval requirements
  - Advance notice requirements
  - Carry-forward capability

### 2. Employee Leave Balances
- Track leave balances per employee per leave type per year
- Automatic balance deduction on approval
- Balance restoration on cancellation
- Support for carry-forward from previous year

### 3. Leave Application
- Employees can apply for leave with:
  - Leave type selection
  - Start and end dates
  - Reason
- Automatic validations:
  - Sufficient balance check
  - Overlapping leave detection
  - Advance notice requirements
  - Maximum days per year enforcement

### 4. Approval Workflow
- Manager approval for leave types requiring approval
- Auto-approval for leave types not requiring approval
- Approval/rejection with optional reason

### 5. Leave Cancellation
- Employees can cancel approved leaves
- Automatic balance restoration on cancellation

### 6. Leave History & Summary
- View past leaves
- View pending leaves
- View upcoming approved leaves
- View leave balances by type

### 7. Leave Reminder Job
- Background jobs using Hangfire:
  - Upcoming leave reminders (sent to employees)
  - Pending approval reminders (sent to managers)

## Technology Stack

- **.NET 9.0**
- **Entity Framework Core 9.0.1** with SQL Server
- **MediatR** for CQRS pattern
- **Hangfire** for background job processing
- **SQL Server** database

## Database Setup

1. Install SQL Server (LocalDB, Express, or Full version)
2. Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LeaveManagement;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

   For LocalDB, you can use:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LeaveManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

3. Run migrations (automatic on startup) or manually:
```bash
dotnet ef database update --project LeaveManagement.Infrastructure --startup-project LeaveManagment
```

## Authentication

The system uses JWT (JSON Web Tokens) for authentication. All endpoints except registration and login require authentication.

### Authentication Endpoints
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and receive JWT token

### Protected Endpoints

All endpoints require JWT token in the Authorization header: `Authorization: Bearer <token>`

- `POST /api/leaverequests` - Create a leave request (uses authenticated user ID)
- `POST /api/leaverequests/{id}/approve` - Approve/Reject a leave request (Manager only)
- `POST /api/leaverequests/{id}/cancel` - Cancel a leave request (own requests only)
- `GET /api/leaverequests/summary?year={year}` - Get leave summary (authenticated user)
- `GET /api/leaverequests/pending` - Get pending approvals (Manager only)

See [AUTHENTICATION.md](AUTHENTICATION.md) for detailed authentication guide.

## Domain Model

### Entities
- **Employee**: Represents an employee with manager relationship
- **LeaveType**: Defines leave types with rules and limits
- **LeaveRequest**: Represents a leave application with status tracking
- **LeaveBalance**: Tracks leave balance per employee per leave type per year

### Value Objects
- **LeaveStatus**: Enum (Pending, Approved, Rejected, Cancelled)
- **DateRange**: Value object for date range operations

## Assumptions Made

1. **Employee Management**: Basic employee structure with manager relationship. In a full system, this would integrate with an HR system.
2. **Notifications**: Currently logged. In production, integrate with email/SMS services.
3. **Authentication/Authorization**: JWT authentication implemented with role-based authorization (Manager policy).
4. **Password Security**: SHA256 hashing used. In production, consider bcrypt or Argon2.
5. **Leave Balance Initialization**: Balances are initialized on-demand. In production, consider a yearly initialization job.
6. **Holiday Calendar**: Not considered. Overlapping checks only consider other leave requests.
7. **Partial Day Leaves**: Not supported. All leaves are full-day.
8. **Multi-level Approvals**: Only single-level manager approval is implemented.

## Running the Application

1. Ensure SQL Server is running
2. Update connection string in `appsettings.json`
3. Run the application:
```bash
dotnet run --project LeaveManagment
```

4. Access:
   - API: `https://localhost:5001` or `http://localhost:5000`
   - Hangfire Dashboard: `http://localhost:5000/hangfire`
   - OpenAPI/Swagger: Available in development mode

## Project Structure

```
LeaveManagment/
├── LeaveManagement.Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Repositories/
│   └── Services/
├── LeaveManagement.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── UseCases/
├── LeaveManagement.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   ├── Services/
│   └── Jobs/
└── LeaveManagment/
    ├── Controllers/
    └── Program.cs
```

## Future Enhancements

1. Authentication and Authorization
2. Email/SMS notification integration
3. Holiday calendar integration
4. Multi-level approval workflows
5. Partial day leave support
6. Leave reports and analytics
7. Integration with payroll systems
8. Mobile API support
9. Real-time notifications
10. Leave policy templates

