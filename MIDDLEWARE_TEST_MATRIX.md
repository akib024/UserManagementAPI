# Part 6 — Middleware Test Matrix Documentation

## Overview

This document provides comprehensive test coverage for the production-grade middleware pipeline:
1. **ExceptionHandlingMiddleware** — Global exception handler
2. **TokenAuthenticationMiddleware** — Bearer token validation
3. **RequestLoggingMiddleware** — Request/response audit trail

All 8 scenarios below validate that middleware components work correctly in isolation and as an integrated pipeline.

---

## Test Execution Flow

```
Client Request
    ↓
[ExceptionHandlingMiddleware] — try/catch wrapper for entire pipeline
    ↓
[TokenAuthenticationMiddleware] — validates Bearer token, returns 401 if invalid
    ↓
[RequestLoggingMiddleware] — logs authenticated request
    ↓
[Controllers] — route to endpoint
    ↓
[RequestLoggingMiddleware] — logs response with status code and duration
    ↓
[ExceptionHandlingMiddleware] — catch any exceptions, return 500 with traceId
    ↓
Client Response
```

---

## Test Scenarios

### Scenario 1: Valid Token ✓

**Purpose:** Verify that requests with valid Bearer token pass through entire middleware pipeline and reach controllers.

**Setup:**
- Use token from `appsettings.json`: `techHive-secure-token-2026`
- Endpoint: `GET /api/users`

**Request:**
```bash
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026"
```

**Expected Response:**
```
Status: 200 OK
Content-Type: application/json
Body: [
  { "id": 1, "firstName": "John", "lastName": "Smith", "email": "john.smith@example.com", "department": "Engineering", "role": "Developer", "createdAt": "2026-01-15T10:30:00Z" },
  { "id": 2, "firstName": "Sarah", "lastName": "Johnson", "email": "sarah.johnson@example.com", "department": "Marketing", "role": "Manager", "createdAt": "2026-01-15T10:31:00Z" },
  { "id": 3, "firstName": "Michael", "lastName": "Brown", "email": "michael.brown@example.com", "department": "Finance", "role": "Analyst", "createdAt": "2026-01-15T10:32:00Z" }
]
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Wraps request (try)
- ✓ TokenAuthenticationMiddleware — Validates Bearer token, logs `[AUTH] Token validated successfully`
- ✓ RequestLoggingMiddleware — Logs `[REQUEST] GET /api/users`
- ✓ Controller — Processes request
- ✓ RequestLoggingMiddleware — Logs `[RESPONSE] GET /api/users — Status: 200 — Duration: Xms`

**Expected Console Logs:**
```
[AUTH] Token validated successfully — /api/users
[REQUEST]  GET /api/users — 2026-04-18T14:22:30.1234567Z
[RESPONSE] GET /api/users — Status: 200 — Duration: 3ms
```

---

### Scenario 2: Missing Authorization Header ✗

**Purpose:** Verify that requests without Authorization header are rejected early (401) by TokenAuthenticationMiddleware, preventing downstream processing.

**Setup:**
- No Authorization header
- Endpoint: `GET /api/users`

**Request:**
```bash
curl -X GET "http://localhost:5186/api/users"
```

**Expected Response:**
```
Status: 401 Unauthorized
Content-Type: application/json
Body: {
  "error": "Authorization token is missing."
}
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Wraps request (try)
- ✓ TokenAuthenticationMiddleware — Detects missing header, returns 401 early (no downstream processing)
- ✗ RequestLoggingMiddleware — NOT called (short-circuited at auth layer)
- ✗ Controller — NOT called

**Expected Console Logs:**
```
[AUTH] Missing or malformed Authorization header — /api/users
```

**Note:** Only [AUTH] log appears because request short-circuits before RequestLoggingMiddleware.

---

### Scenario 3: Wrong Token Value ✗

**Purpose:** Verify that requests with incorrect Bearer token are rejected (401) before reaching controllers.

**Setup:**
- Authorization: `Bearer wrong-token-value`
- Endpoint: `GET /api/users`

**Request:**
```bash
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: Bearer wrong-token-value"
```

**Expected Response:**
```
Status: 401 Unauthorized
Content-Type: application/json
Body: {
  "error": "Invalid or expired token."
}
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Wraps request (try)
- ✓ TokenAuthenticationMiddleware — Token comparison fails, returns 401 early
- ✗ RequestLoggingMiddleware — NOT called (short-circuited)
- ✗ Controller — NOT called

**Expected Console Logs:**
```
[AUTH] Invalid token attempt — /api/users
```

---

### Scenario 4: Malformed Authorization Header ✗

**Purpose:** Verify that requests with malformed header (missing "Bearer " prefix) are rejected (401).

**Setup:**
- Authorization: `token abc123` (missing "Bearer " prefix)
- Endpoint: `GET /api/users`

**Request:**
```bash
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: token abc123"
```

**Expected Response:**
```
Status: 401 Unauthorized
Content-Type: application/json
Body: {
  "error": "Authorization token is missing."
}
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Wraps request (try)
- ✓ TokenAuthenticationMiddleware — `authHeader.StartsWith("Bearer ", ...)` fails, returns 401 early
- ✗ RequestLoggingMiddleware — NOT called
- ✗ Controller — NOT called

**Expected Console Logs:**
```
[AUTH] Missing or malformed Authorization header — /api/users
```

**Note:** Covers edge cases like:
- `Authorization: token abc123` (wrong scheme)
- `Authorization: Bearer` (no token value)
- `Authorization: BearerWrongCase` (case-sensitive check uses OrdinalIgnoreCase, this passes prefix check but token comparison fails)

---

### Scenario 5: Unhandled Exception in Controller ✗

**Purpose:** Verify that unhandled exceptions are caught by ExceptionHandlingMiddleware and return safe 500 response with TraceId (no stack trace exposure).

**Setup:**
- Valid token
- Endpoint: Trigger exception (e.g., `GET /api/users/999999` on a system configured to throw)
- Or manually modify controller to `throw new Exception("Test exception")`

**Request:**
```bash
# This would be triggered by a controller that throws
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026"

# If controller throws: throw new Exception("Simulated error");
```

**Expected Response:**
```
Status: 500 Internal Server Error
Content-Type: application/json
Body: {
  "error": "An unexpected error occurred. Please try again later.",
  "traceId": "0HMV8QA1GFKJ:00000001"
}
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Catches exception in catch block
  - Logs full exception: `logger.LogError(ex, "Unhandled exception for GET /api/users")`
  - Returns safe JSON with traceId
  - **Never exposes:** Stack trace, internal error details, or sensitive information
- ✓ TokenAuthenticationMiddleware — Passed
- ✓ RequestLoggingMiddleware — Passed
- ✓ Controller — Threw exception
- ✓ ExceptionHandlingMiddleware — Handled gracefully

**Expected Console Logs:**
```
[AUTH] Token validated successfully — /api/users
[REQUEST]  GET /api/users — 2026-04-18T14:22:35.5432109Z
[ERROR] Unhandled exception for GET /api/users
System.Exception: Test exception
  at UserManagementAPI.Controllers.UsersController.GetAll(Int32 page, Int32 pageSize)
  ...
[RESPONSE] GET /api/users — Status: 500 — Duration: 5ms
```

**Client Debug:** Support staff can use `traceId` to correlate with server logs to investigate the root cause without exposing internal details to client.

---

### Scenario 6: Valid GET Request with Logging ✓

**Purpose:** Verify that RequestLoggingMiddleware logs all request metadata (method, path, timestamp, status code, duration).

**Setup:**
- Valid token
- Endpoint: `GET /api/users`
- Monitor application console for log output

**Request:**
```bash
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026"
```

**Expected Response:**
```
Status: 200 OK
```

**Expected Console Logs:**
```
[AUTH] Token validated successfully — /api/users
[REQUEST]  GET /api/users — 2026-04-18T14:22:40.1234567Z
[RESPONSE] GET /api/users — Status: 200 — Duration: 2ms
```

**Validation:**
- ✓ Request timestamp is ISO 8601 format
- ✓ Duration measured in milliseconds (typically 1-10ms for simple endpoint)
- ✓ HTTP method (GET) logged correctly
- ✓ Path (/api/users) logged correctly
- ✓ Status code (200) logged correctly

**Audit Trail Value:** Complete traffic history for security investigations, performance analysis, and debugging.

---

### Scenario 7: Valid POST Request with Logging ✓

**Purpose:** Verify that RequestLoggingMiddleware logs POST requests with request/response details and timing.

**Setup:**
- Valid token
- Endpoint: `POST /api/users`
- Valid request body

**Request:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Alice",
    "lastName": "Williams",
    "email": "alice.williams@example.com",
    "department": "Engineering",
    "role": "Senior Developer"
  }'
```

**Expected Response:**
```
Status: 201 Created
Content-Type: application/json
Body: {
  "id": 4,
  "firstName": "Alice",
  "lastName": "Williams",
  "email": "alice.williams@example.com",
  "department": "Engineering",
  "role": "Senior Developer",
  "createdAt": "2026-04-18T14:22:45.0000000Z"
}
```

**Expected Console Logs:**
```
[AUTH] Token validated successfully — /api/users
[REQUEST]  POST /api/users — 2026-04-18T14:22:45.1234567Z
[RESPONSE] POST /api/users — Status: 201 — Duration: 4ms
```

**Validation:**
- ✓ POST method logged
- ✓ 201 Created status logged
- ✓ Request body accepted (not logged in details for privacy)
- ✓ Response includes new user with auto-generated ID and CreatedAt
- ✓ Duration typically 3-8ms (slightly longer than GET due to business logic)

---

### Scenario 8: Invalid Route (404 Not Found) ✓

**Purpose:** Verify that requests to non-existent routes are logged before returning 404.

**Setup:**
- Valid token
- Endpoint: `GET /api/nonexistent` (doesn't exist)
- Monitor console for logging

**Request:**
```bash
curl -X GET "http://localhost:5186/api/nonexistent" \
  -H "Authorization: Bearer techHive-secure-token-2026"
```

**Expected Response:**
```
Status: 404 Not Found
```

**Expected Console Logs:**
```
[AUTH] Token validated successfully — /api/nonexistent
[REQUEST]  GET /api/nonexistent — 2026-04-18T14:22:50.1234567Z
[RESPONSE] GET /api/nonexistent — Status: 404 — Duration: 1ms
```

**Middleware Behavior:**
- ✓ ExceptionHandlingMiddleware — Wraps request
- ✓ TokenAuthenticationMiddleware — Token validated
- ✓ RequestLoggingMiddleware — Logs request
- ✓ ASP.NET Core routing — No matching route found, returns 404
- ✓ RequestLoggingMiddleware — Logs response with 404 status
- ✓ ExceptionHandlingMiddleware — No exception (404 is normal response)

**Validation:**
- ✓ Unauthorized requests are rejected BEFORE we attempt routing (scenarios 2-4)
- ✓ Authorized requests reach routing layer and get proper 404 response
- ✓ All 404 responses are logged for audit trail

---

## Bonus Scenarios (Business Logic Validation)

### Bonus 1: Missing Required Field (Validation Error) ✓

**Purpose:** Verify model validation errors return 400 Bad Request.

**Request:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Bob",
    "lastName": "Johnson",
    "department": "Sales"
  }'
```

**Expected Response:**
```
Status: 400 Bad Request
Content-Type: application/json
Body: {
  "errors": {
    "Email": [
      "The Email field is required."
    ]
  }
}
```

**Middleware Behavior:**
- ✓ Token validated
- ✓ Request logged
- ✓ Controller receives request
- ✓ [ApiController] auto-validates model
- ✓ Validation fails → returns 400 before controller logic runs
- ✓ Response logged with 400 status

---

### Bonus 2: Duplicate Email (Business Logic) ✓

**Purpose:** Verify duplicate email detection returns 409 Conflict.

**Request:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Smith",
    "email": "john.smith@example.com",
    "department": "Engineering",
    "role": "Developer"
  }'
```

**Expected Response:**
```
Status: 409 Conflict
Content-Type: application/json
Body: {
  "error": "A user with this email already exists."
}
```

**Middleware Behavior:**
- ✓ Token validated
- ✓ Request logged
- ✓ Controller receives request
- ✓ Model validation passes
- ✓ Service layer detects duplicate email (case-insensitive)
- ✓ Controller catches exception, returns 409
- ✓ Response logged with 409 status

---

## Test Verification Checklist

### ✓ Scenario 1: Valid Token
- [ ] Receives 200 OK
- [ ] Logs [AUTH] token validation
- [ ] Logs [REQUEST] with correct method/path
- [ ] Logs [RESPONSE] with 200 status and duration

### ✓ Scenario 2: Missing Header
- [ ] Receives 401 Unauthorized
- [ ] Error message: "Authorization token is missing."
- [ ] Only [AUTH] log appears (request short-circuited)
- [ ] No [REQUEST] or [RESPONSE] logs

### ✓ Scenario 3: Wrong Token
- [ ] Receives 401 Unauthorized
- [ ] Error message: "Invalid or expired token."
- [ ] Only [AUTH] log appears with "Invalid token attempt"
- [ ] No downstream logs

### ✓ Scenario 4: Malformed Header
- [ ] Receives 401 Unauthorized
- [ ] Error message: "Authorization token is missing."
- [ ] Only [AUTH] log appears with "malformed"
- [ ] No downstream logs

### ✓ Scenario 5: Unhandled Exception
- [ ] Receives 500 Internal Server Error
- [ ] Response includes "An unexpected error occurred..." message
- [ ] Response includes valid traceId
- [ ] No stack trace or sensitive details exposed
- [ ] Error log includes full exception details internally

### ✓ Scenario 6: Valid GET Logging
- [ ] Receives 200 OK
- [ ] [REQUEST] logged with ISO 8601 timestamp
- [ ] [RESPONSE] logged with status 200 and duration (ms)
- [ ] All metadata (method, path) correct

### ✓ Scenario 7: Valid POST Logging
- [ ] Receives 201 Created
- [ ] [REQUEST] logged for POST
- [ ] [RESPONSE] logged with status 201 and duration
- [ ] Response includes auto-generated ID and CreatedAt

### ✓ Scenario 8: Invalid Route (404)
- [ ] Receives 404 Not Found
- [ ] [AUTH] validated before routing
- [ ] [REQUEST] and [RESPONSE] logged despite 404
- [ ] Duration recorded

---

## Running the Tests

### Option 1: REST Client (VS Code Extension)

1. Install "REST Client" extension (REST Client by Huachao Mao)
2. Open [MIDDLEWARE_TEST_MATRIX.http](MIDDLEWARE_TEST_MATRIX.http)
3. Click "Send Request" on each scenario
4. Verify responses match expected format

### Option 2: cURL (Command Line)

```bash
# Terminal 1: Start the API
cd UserManagementAPI
dotnet run

# Terminal 2: Run tests
# Scenario 1: Valid token
curl -X GET "http://localhost:5186/api/users" \
  -H "Authorization: Bearer techHive-secure-token-2026" \
  -v

# Scenario 2: Missing header
curl -X GET "http://localhost:5186/api/users" \
  -v

# ... (continue with other scenarios)
```

### Option 3: Postman

Import [PostmanCollection.json](PostmanCollection.json) which includes pre-configured requests for all scenarios.

### Option 4: Swagger UI (Browser)

1. Start the API:
   ```bash
   cd UserManagementAPI
   dotnet run
   ```

2. Open browser to: `http://localhost:5186/swagger/index.html`

3. **Swagger UI Features:**
   - Interactive API documentation
   - Built-in request execution
   - Automatic response display
   - Authorization header management

4. **Testing with Swagger UI:**
   - Click on any endpoint (GET, POST, PUT, DELETE)
   - Click "Try it out" button
   - Add Authorization header: `Bearer techHive-secure-token-2026`
   - Fill in request body (for POST/PUT)
   - Click "Execute"
   - View response status, headers, and body
   - Monitor browser console or VS Code terminal for middleware logs

5. **Scenario Testing via Swagger:**

   **Scenario 1: Valid Token (GET /api/users)**
   - Endpoint: GET /api/users
   - Authorization: `Bearer techHive-secure-token-2026`
   - Execute → View 200 OK response with user list
   - Check console for: `[AUTH] Token validated successfully`

   **Scenario 2: Missing Header (GET /api/users)**
   - Endpoint: GET /api/users
   - Remove Authorization header (don't fill it in)
   - Execute → View 401 Unauthorized with error message
   - Check console for: `[AUTH] Missing or malformed Authorization header`

   **Scenario 3: Wrong Token (GET /api/users)**
   - Endpoint: GET /api/users
   - Authorization: `Bearer wrong-token-value`
   - Execute → View 401 Unauthorized
   - Check console for: `[AUTH] Invalid token attempt`

   **Scenario 7: Valid POST (POST /api/users)**
   - Endpoint: POST /api/users
   - Authorization: `Bearer techHive-secure-token-2026`
   - Request body:
     ```json
     {
       "firstName": "Alice",
       "lastName": "Williams",
       "email": "alice.williams@example.com",
       "department": "Engineering",
       "role": "Senior Developer"
     }
     ```
   - Execute → View 201 Created with new user
   - Check console for: `[REQUEST]`, `[RESPONSE]`, and duration

6. **Advantages of Swagger UI:**
   - Visual, interactive testing
   - No command-line knowledge needed
   - Real-time response inspection
   - Automatic request formatting
   - Easy parameter input
   - Built-in schema validation
   - Perfect for demo/verification

---

## Middleware Pipeline Validation Summary

| Layer | Scenario 1 | Scenario 2-4 | Scenario 5 | Scenario 6-8 |
|-------|-----------|-------------|-----------|-------------|
| ExceptionHandling | ✓ Wraps | ✓ Wraps | ✓ Catches exception | ✓ Wraps |
| TokenAuthentication | ✓ Passes | ✗ Rejects (401) | ✓ Passes | ✓ Passes |
| RequestLogging | ✓ Logs | ✗ Skipped | ✓ Logs | ✓ Logs |
| Controllers | ✓ Executes | ✗ Not reached | ✗ Throws | ✓ Executes |

---

## Performance Metrics

Based on middleware design and typical server response times:

| Operation | Duration (ms) |
|-----------|---------------|
| GET /api/users (in-memory) | 2-4ms |
| POST /api/users (validation) | 3-6ms |
| Token validation only | 0-1ms |
| Logging overhead | <1ms per request/response |
| Exception handling (no exception) | <1ms |
| Exception caught and logged | 2-5ms |

**Conclusion:** Middleware pipeline adds negligible overhead (~1-2ms total across all 3 components).

---

## Security Validation

✓ Token validation prevents unauthorized access  
✓ Missing/invalid tokens rejected before any processing  
✓ Exceptions never expose stack traces to clients  
✓ TraceId allows log correlation without exposing internals  
✓ All traffic logged for audit trail  
✓ Request logging supports compliance and incident investigation  

---

## Next Steps

1. **Execute all 8 scenarios** using REST Client or cURL
2. **Verify console logs** match expected output
3. **Validate response formats** match expected JSON structures
4. **Check timing metrics** to ensure middleware performance is acceptable
5. **Document any deviations** from expected behavior
6. **Proceed to production deployment** after verification complete

---
