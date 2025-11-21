# Authentication & Authorization Guide

## Overview

The Leave Management system now includes JWT-based authentication and authorization. All endpoints (except registration and login) require authentication.

## Authentication Flow

1. **Register** - Create a new user account
2. **Login** - Authenticate and receive a JWT token
3. **Use Token** - Include the token in the Authorization header for protected endpoints

## API Endpoints

### Public Endpoints

#### Register
```
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "SecurePassword123!",
  "managerId": null,  // Optional
  "isManager": false
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "guid",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "isManager": false
}
```

#### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecurePassword123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "guid",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "isManager": false
}
```

### Protected Endpoints

All protected endpoints require the JWT token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

#### Create Leave Request
```
POST /api/leaverequests
Authorization: Bearer <token>
Content-Type: application/json

{
  "leaveTypeId": "guid",
  "startDate": "2024-01-15",
  "endDate": "2024-01-20",
  "reason": "Family vacation"
}
```

**Note:** The employee ID is automatically extracted from the JWT token.

#### Approve/Reject Leave Request (Manager Only)
```
POST /api/leaverequests/{id}/approve
Authorization: Bearer <manager-token>
Content-Type: application/json

{
  "isApproved": true,
  "rejectionReason": null  // Required if isApproved is false
}
```

**Note:** Only users with `IsManager = true` can access this endpoint.

#### Cancel Leave Request
```
POST /api/leaverequests/{id}/cancel
Authorization: Bearer <token>
```

**Note:** Users can only cancel their own leave requests.

#### Get Leave Summary
```
GET /api/leaverequests/summary?year=2024
Authorization: Bearer <token>
```

**Note:** Returns summary for the authenticated user.

#### Get Pending Approvals (Manager Only)
```
GET /api/leaverequests/pending
Authorization: Bearer <manager-token>
```

**Note:** Only managers can access this endpoint. Returns pending approvals for the authenticated manager.

## JWT Token Structure

The JWT token contains the following claims:
- `UserId` - The employee's unique identifier
- `Email` - The employee's email address
- `Name` - Full name (FirstName LastName)
- `IsManager` - Boolean indicating if the user is a manager

## Authorization Policies

### ManagerOnly Policy
Endpoints marked with `[Authorize(Policy = "ManagerOnly")]` require:
- Valid JWT token
- `IsManager` claim set to "True"

## Configuration

JWT settings are configured in `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!",
    "Issuer": "LeaveManagement",
    "Audience": "LeaveManagementUsers",
    "ExpiryMinutes": "60"
  }
}
```

**Important:** In production, use a strong, randomly generated secret key and store it securely (e.g., in environment variables or Azure Key Vault).

## Security Notes

1. **Password Hashing**: Passwords are hashed using SHA256 before storage. In production, consider using bcrypt or Argon2 for better security.

2. **Token Expiry**: Tokens expire after 60 minutes by default. Implement refresh token mechanism for production.

3. **HTTPS**: Always use HTTPS in production to protect tokens in transit.

4. **Secret Key**: Never commit the secret key to version control. Use environment variables or secure configuration management.

## Example Usage with cURL

```bash
# Register
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe","email":"john@example.com","password":"Password123!","isManager":false}'

# Login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"john@example.com","password":"Password123!"}'

# Create Leave Request (use token from login response)
curl -X POST https://localhost:5001/api/leaverequests \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{"leaveTypeId":"guid","startDate":"2024-01-15","endDate":"2024-01-20","reason":"Vacation"}'
```

## Example Usage with Postman

1. Create a new request
2. Set the method (POST, GET, etc.)
3. Enter the URL
4. Go to the "Authorization" tab
5. Select "Bearer Token" type
6. Paste your JWT token
7. Add request body if needed (JSON format)
8. Send the request

