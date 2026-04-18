# User Management API - Test Cases Documentation

## Setup & Prerequisites

1. Ensure the API is running: `dotnet run` from the project directory
2. Default API URL: `http://localhost:5186`
3. Swagger UI accessible at: `http://localhost:5186/swagger`

## Testing Tools

### Option 1: REST Client Extension (VS Code)
- Use the provided `UserManagementAPI.http` file
- Install "REST Client" extension by Huachao Guo
- Click "Send Request" above each test case

### Option 2: Postman
- Import the test cases below
- Set base URL variable: `{{base_url}}` = `http://localhost:5186`

### Option 3: Swagger UI
- Navigate to `http://localhost:5186/swagger`
- Interact with endpoints directly in the browser

---

## Test Cases Summary

| # | Method | Endpoint | Expected Status | Notes |
|---|--------|----------|-----------------|-------|
| 1 | GET | `/api/users` | 200 OK | Returns array of all users (pre-seeded with 3) |
| 2 | GET | `/api/users/1` | 200 OK | Returns single user object |
| 3 | GET | `/api/users/999` | 404 Not Found | User ID doesn't exist |
| 4 | POST | `/api/users` | 201 Created | Valid user, includes Location header |
| 5 | POST | `/api/users` | 400 Bad Request | Missing required Email field |
| 6 | POST | `/api/users` | 400 Bad Request | Invalid email format |
| 7 | POST | `/api/users` | 400 Bad Request | FirstName exceeds 100 characters |
| 8 | PUT | `/api/users/1` | 200 OK | Successfully updates user |
| 9 | PUT | `/api/users/999` | 404 Not Found | User ID doesn't exist |
| 10 | DELETE | `/api/users/1` | 204 No Content | Successfully deletes user |
| 11 | DELETE | `/api/users/999` | 404 Not Found | User ID doesn't exist |

---

## Pre-Seeded Users

The API starts with 3 sample users:

```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@techhive.com",
  "department": "HR",
  "role": "Admin",
  "createdAt": "2026-04-18T00:00:00Z"
}
```

```json
{
  "id": 2,
  "firstName": "Sarah",
  "lastName": "Johnson",
  "email": "sarah.johnson@techhive.com",
  "department": "IT",
  "role": "Admin",
  "createdAt": "2026-04-18T00:00:00Z"
}
```

```json
{
  "id": 3,
  "firstName": "Michael",
  "lastName": "Brown",
  "email": "michael.brown@techhive.com",
  "department": "Finance",
  "role": "Viewer",
  "createdAt": "2026-04-18T00:00:00Z"
}
```

---

## Validation Rules

### Required Fields
- `FirstName` - must not be empty, max 100 characters
- `LastName` - must not be empty, max 100 characters
- `Email` - must not be empty and must be valid email format

### Optional Fields
- `Department` - string (e.g., "HR", "IT", "Finance")
- `Role` - string (e.g., "Admin", "Viewer")

### Automatic Fields
- `Id` - auto-generated on creation (incremental)
- `CreatedAt` - auto-set to UTC timestamp on creation

---

## Example Request/Response Pairs

### ✅ GET /api/users (Success)

**Request:**
```
GET /api/users
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Smith",
    "email": "john.smith@techhive.com",
    "department": "HR",
    "role": "Admin",
    "createdAt": "2026-04-18T00:00:00Z"
  },
  {
    "id": 2,
    "firstName": "Sarah",
    "lastName": "Johnson",
    "email": "sarah.johnson@techhive.com",
    "department": "IT",
    "role": "Admin",
    "createdAt": "2026-04-18T00:00:00Z"
  }
]
```

---

### ✅ POST /api/users (Success)

**Request:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "Emily",
  "lastName": "Davis",
  "email": "emily.davis@techhive.com",
  "department": "Marketing",
  "role": "Viewer"
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "firstName": "Emily",
  "lastName": "Davis",
  "email": "emily.davis@techhive.com",
  "department": "Marketing",
  "role": "Viewer",
  "createdAt": "2026-04-18T12:30:45.123Z"
}
```

**Headers:**
```
Location: http://localhost:5186/api/users/4
```

---

### ❌ POST /api/users (Validation Error)

**Request:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "Robert",
  "lastName": "Wilson"
}
```

**Response (400 Bad Request):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": [
      "The Email field is required."
    ]
  }
}
```

---

### ✅ PUT /api/users/{id} (Success)

**Request:**
```
PUT /api/users/1
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Updated",
  "email": "john.updated@techhive.com",
  "department": "IT",
  "role": "Manager"
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Updated",
  "email": "john.updated@techhive.com",
  "department": "IT",
  "role": "Manager",
  "createdAt": "2026-04-18T00:00:00Z"
}
```

---

### ❌ PUT /api/users/{id} (Not Found)

**Request:**
```
PUT /api/users/999
Content-Type: application/json

{
  "firstName": "Test",
  "lastName": "User",
  "email": "test@techhive.com"
}
```

**Response (404 Not Found):**
```json
{}
```

---

### ✅ DELETE /api/users/{id} (Success)

**Request:**
```
DELETE /api/users/1
```

**Response (204 No Content):**
```
(empty body)
```

---

### ❌ DELETE /api/users/{id} (Not Found)

**Request:**
```
DELETE /api/users/999
```

**Response (404 Not Found):**
```json
{}
```

---

## Running Tests Programmatically

### Using cURL

```bash
# Get all users
curl -X GET "http://localhost:5186/api/users" -H "Accept: application/json"

# Create a user
curl -X POST "http://localhost:5186/api/users" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Emily","lastName":"Davis","email":"emily.davis@techhive.com"}'

# Update a user
curl -X PUT "http://localhost:5186/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Updated","email":"john.updated@techhive.com"}'

# Delete a user
curl -X DELETE "http://localhost:5186/api/users/1"
```

---

## Edge Case Test Matrix

Comprehensive validation of error conditions and boundary cases:

| # | Method | Endpoint | Input Scenario | Expected Status | Expected Response |
|---|--------|----------|-----------------|-----------------|-------------------|
| 1 | POST | `/api/users` | Empty FirstName | 400 Bad Request | `{ errors: { FirstName: [...] } }` |
| 2 | POST | `/api/users` | Invalid email format (e.g., "not-an-email") | 400 Bad Request | `{ errors: { Email: [...] } }` |
| 3 | POST | `/api/users` | Duplicate email (existing: john.smith@techhive.com) | 409 Conflict | `{ error: "A user with this email already exists." }` |
| 4 | GET | `/api/users/999` | Non-existent ID | 404 Not Found | `{ error: "User with ID 999 not found." }` |
| 5 | PUT | `/api/users/999` | Non-existent ID | 404 Not Found | `{ error: "User with ID 999 not found." }` |
| 6 | PUT | `/api/users/1` | Update with email from user 2 | 409 Conflict | `{ error: "Email already in use." }` |
| 7 | DELETE | `/api/users/999` | Non-existent ID | 404 Not Found | `{ error: "User with ID 999 not found." }` |
| 8 | GET | `/api/users?page=0` | Invalid page (< 1) | 400 Bad Request | `{ error: "Page must be ≥ 1 and pageSize..." }` |
| 9 | GET | `/api/users?pageSize=500` | PageSize exceeds max (> 100) | 400 Bad Request | `{ error: "Page must be ≥ 1 and pageSize..." }` |
| 10 | POST | `/api/users` | Valid full user object | 201 Created | User object + Location header |

### Test Execution Details

#### Test #1: Empty FirstName
```json
POST /api/users
{
  "firstName": "",
  "lastName": "Smith",
  "email": "test@techhive.com"
}

Response (400 Bad Request):
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "FirstName": ["First name must be 2–50 characters."]
  }
}
```

#### Test #2: Invalid Email Format
```json
POST /api/users
{
  "firstName": "Test",
  "lastName": "User",
  "email": "not-an-email"
}

Response (400 Bad Request):
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["Invalid email format."]
  }
}
```

#### Test #3: Duplicate Email
```json
POST /api/users
{
  "firstName": "Duplicate",
  "lastName": "Email",
  "email": "john.smith@techhive.com"
}

Response (409 Conflict):
{
  "error": "A user with this email already exists."
}
```

#### Test #6: PUT with Duplicate Email
```json
PUT /api/users/1
{
  "firstName": "John",
  "lastName": "Smith",
  "email": "sarah.johnson@techhive.com"
}

Response (409 Conflict):
{
  "error": "Email already in use."
}
```

#### Test #8: Invalid Page
```
GET /api/users?page=0&pageSize=20

Response (400 Bad Request):
{
  "error": "Page must be ≥ 1 and pageSize must be between 1 and 100."
}
```

#### Test #9: PageSize Exceeds Maximum
```
GET /api/users?page=1&pageSize=500

Response (400 Bad Request):
{
  "error": "Page must be ≥ 1 and pageSize must be between 1 and 100."
}
```

#### Test #10: Valid POST
```json
POST /api/users
{
  "firstName": "Alice",
  "lastName": "Cooper",
  "email": "alice.cooper@techhive.com",
  "department": "Security",
  "role": "Analyst"
}

Response (201 Created):
Headers:
  Location: http://localhost:5186/api/users/4

Body:
{
  "id": 4,
  "firstName": "Alice",
  "lastName": "Cooper",
  "email": "alice.cooper@techhive.com",
  "department": "Security",
  "role": "Analyst",
  "createdAt": "2026-04-18T14:30:45.123Z"
}
```

---

## Validation Rules Summary

### First Name
- **Required**: Yes
- **Min Length**: 2 characters
- **Max Length**: 50 characters
- **Error Message**: "First name must be 2–50 characters."

### Last Name
- **Required**: Yes
- **Min Length**: 2 characters
- **Max Length**: 50 characters
- **Error Message**: "Last name must be 2–50 characters."

### Email
- **Required**: Yes
- **Format**: Valid email address (RFC 5322)
- **Uniqueness**: Case-insensitive, no duplicates allowed
- **Error Message**: "Invalid email format."

### Department
- **Required**: No
- **Max Length**: 100 characters
- **Examples**: "HR", "IT", "Finance", "Marketing", "Security"

### Role
- **Required**: No
- **Max Length**: 50 characters
- **Examples**: "Admin", "Viewer", "Analyst", "Manager"

### Pagination
- **page**: Default 1, must be ≥ 1
- **pageSize**: Default 20, must be 1-100
- **Validation Error**: "Page must be ≥ 1 and pageSize must be between 1 and 100."

---

## Notes

- The service uses **in-memory storage**, so data is **reset when the application restarts**
- All timestamps are in **UTC format** (ISO 8601)
- IDs are **auto-incremented** (never reused in a session)
- The API is **case-sensitive** for the Content-Type header
- Swagger UI provides interactive API documentation and testing
- Email uniqueness check is **case-insensitive** (alice@test.com == ALICE@TEST.COM)
- Duplicate email detection prevents same user being registered twice
- Updating email to one already in use by another user returns 409 Conflict

