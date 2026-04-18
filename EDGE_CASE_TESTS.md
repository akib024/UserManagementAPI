# Edge Case Test Matrix - Quick Reference

## Overview

This document provides a quick reference for testing the 10 critical edge cases in the User Management API. All test cases are available in:
- **REST Client** (`UserManagementAPI.http`) — Click "Send Request" in VS Code
- **Postman** — Import `PostmanCollection.json`
- **Swagger UI** — Available at `http://localhost:5186/swagger`
- **cURL** — Command-line examples provided below

---

## Edge Case Test Matrix

| # | Type | Test Name | Expected Status | Test Command |
|---|------|-----------|-----------------|--------------|
| 1 | Validation | Empty FirstName | 400 Bad Request | `POST /api/users` with `"firstName": ""` |
| 2 | Validation | Invalid Email Format | 400 Bad Request | `POST /api/users` with `"email": "not-an-email"` |
| 3 | Business Logic | Duplicate Email | 409 Conflict | `POST /api/users` with existing email |
| 4 | Not Found | GET Non-existent User | 404 Not Found | `GET /api/users/999` |
| 5 | Not Found | PUT Non-existent User | 404 Not Found | `PUT /api/users/999` |
| 6 | Business Logic | PUT Duplicate Email | 409 Conflict | `PUT /api/users/1` with user 2's email |
| 7 | Not Found | DELETE Non-existent User | 404 Not Found | `DELETE /api/users/999` |
| 8 | Pagination | Invalid Page (0) | 400 Bad Request | `GET /api/users?page=0` |
| 9 | Pagination | PageSize Exceeds Max (500) | 400 Bad Request | `GET /api/users?pageSize=500` |
| 10 | Success | Valid POST | 201 Created | `POST /api/users` with valid data |

---

## Testing Each Case

### Case 1: Empty FirstName (Validation Error)

**HTTP:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "",
  "lastName": "Smith",
  "email": "test1@techhive.com"
}
```

**cURL:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "",
    "lastName": "Smith",
    "email": "test1@techhive.com"
  }'
```

**Expected Response (400 Bad Request):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "FirstName": ["First name must be 2–50 characters."]
  }
}
```

---

### Case 2: Invalid Email Format

**HTTP:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "Test",
  "lastName": "User",
  "email": "not-an-email"
}
```

**cURL:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Test",
    "lastName": "User",
    "email": "not-an-email"
  }'
```

**Expected Response (400 Bad Request):**
```json
{
  "status": 400,
  "errors": {
    "Email": ["Invalid email format."]
  }
}
```

---

### Case 3: Duplicate Email (409 Conflict)

**HTTP:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "Duplicate",
  "lastName": "Email",
  "email": "john.smith@techhive.com"
}
```

**cURL:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Duplicate",
    "lastName": "Email",
    "email": "john.smith@techhive.com"
  }'
```

**Expected Response (409 Conflict):**
```json
{
  "error": "A user with this email already exists."
}
```

---

### Case 4: GET Non-existent User (404 Not Found)

**HTTP:**
```
GET /api/users/999
```

**cURL:**
```bash
curl -X GET "http://localhost:5186/api/users/999" \
  -H "Accept: application/json"
```

**Expected Response (404 Not Found):**
```json
{
  "error": "User with ID 999 not found."
}
```

---

### Case 5: PUT Non-existent User (404 Not Found)

**HTTP:**
```
PUT /api/users/999
Content-Type: application/json

{
  "firstName": "Ghost",
  "lastName": "User",
  "email": "ghost@techhive.com"
}
```

**cURL:**
```bash
curl -X PUT "http://localhost:5186/api/users/999" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Ghost",
    "lastName": "User",
    "email": "ghost@techhive.com"
  }'
```

**Expected Response (404 Not Found):**
```json
{
  "error": "User with ID 999 not found."
}
```

---

### Case 6: PUT Duplicate Email (409 Conflict)

**Note:** This test assumes user 2 (Sarah Johnson with email sarah.johnson@techhive.com) exists.

**HTTP:**
```
PUT /api/users/1
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Smith",
  "email": "sarah.johnson@techhive.com",
  "department": "IT",
  "role": "Admin"
}
```

**cURL:**
```bash
curl -X PUT "http://localhost:5186/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Smith",
    "email": "sarah.johnson@techhive.com",
    "department": "IT",
    "role": "Admin"
  }'
```

**Expected Response (409 Conflict):**
```json
{
  "error": "Email already in use."
}
```

---

### Case 7: DELETE Non-existent User (404 Not Found)

**HTTP:**
```
DELETE /api/users/999
```

**cURL:**
```bash
curl -X DELETE "http://localhost:5186/api/users/999"
```

**Expected Response (404 Not Found):**
```json
{
  "error": "User with ID 999 not found."
}
```

---

### Case 8: Invalid Page (0) - Pagination Error

**HTTP:**
```
GET /api/users?page=0&pageSize=20
```

**cURL:**
```bash
curl -X GET "http://localhost:5186/api/users?page=0&pageSize=20" \
  -H "Accept: application/json"
```

**Expected Response (400 Bad Request):**
```json
{
  "error": "Page must be ≥ 1 and pageSize must be between 1 and 100."
}
```

---

### Case 9: PageSize Exceeds Maximum (500) - Pagination Error

**HTTP:**
```
GET /api/users?page=1&pageSize=500
```

**cURL:**
```bash
curl -X GET "http://localhost:5186/api/users?page=1&pageSize=500" \
  -H "Accept: application/json"
```

**Expected Response (400 Bad Request):**
```json
{
  "error": "Page must be ≥ 1 and pageSize must be between 1 and 100."
}
```

---

### Case 10: Valid POST (201 Created - Success)

**HTTP:**
```
POST /api/users
Content-Type: application/json

{
  "firstName": "Alice",
  "lastName": "Cooper",
  "email": "alice.cooper@techhive.com",
  "department": "Security",
  "role": "Analyst"
}
```

**cURL:**
```bash
curl -X POST "http://localhost:5186/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Alice",
    "lastName": "Cooper",
    "email": "alice.cooper@techhive.com",
    "department": "Security",
    "role": "Analyst"
  }'
```

**Expected Response (201 Created):**
```
HTTP/1.1 201 Created
Location: http://localhost:5186/api/users/4
Content-Type: application/json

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

## Running All Tests at Once

### With REST Client (VS Code)
1. Open `UserManagementAPI.http`
2. Scroll to the "EDGE CASE TEST MATRIX" section
3. Click "Send Request" for each test case
4. Review responses

### With Postman
1. Import `PostmanCollection.json`
2. Add all 10 edge case requests to a new folder
3. Create a test script to run all requests and validate responses
4. Run the collection

### With cURL (Batch Script)
Create `test_edge_cases.sh`:
```bash
#!/bin/bash
BASE_URL="http://localhost:5186"

echo "=== Test 1: Empty FirstName ==="
curl -X POST "$BASE_URL/api/users" -H "Content-Type: application/json" \
  -d '{"firstName":"","lastName":"Smith","email":"test1@techhive.com"}'

echo -e "\n\n=== Test 2: Invalid Email ==="
curl -X POST "$BASE_URL/api/users" -H "Content-Type: application/json" \
  -d '{"firstName":"Test","lastName":"User","email":"not-an-email"}'

echo -e "\n\n=== Test 3: Duplicate Email ==="
curl -X POST "$BASE_URL/api/users" -H "Content-Type: application/json" \
  -d '{"firstName":"Dup","lastName":"Email","email":"john.smith@techhive.com"}'

# Continue for remaining tests...
```

---

## Success Criteria

✅ **All 10 tests pass when:**
- Cases 1-2: Return 400 Bad Request with validation error details
- Cases 3, 6: Return 409 Conflict with descriptive error messages
- Cases 4-5, 7: Return 404 Not Found with descriptive error messages
- Cases 8-9: Return 400 Bad Request with pagination validation error
- Case 10: Returns 201 Created with Location header and user object

---

## Validation Constraints Reference

| Field | Constraint | Error Message |
|-------|-----------|----------------|
| FirstName | Min 2, Max 50 chars | "First name must be 2–50 characters." |
| LastName | Min 2, Max 50 chars | "Last name must be 2–50 characters." |
| Email | Valid email format | "Invalid email format." |
| Email | No duplicates (case-insensitive) | "A user with this email already exists." (POST) / "Email already in use." (PUT) |
| Department | Max 100 chars | — |
| Role | Max 50 chars | — |
| page | ≥ 1 | "Page must be ≥ 1 and pageSize..." |
| pageSize | 1-100 | "Page must be ≥ 1 and pageSize..." |

---

## Notes

- All pre-seeded users are available at startup (IDs 1-3)
- Email uniqueness is **case-insensitive**: `alice@test.com` ≠ `ALICE@TEST.COM` (will fail POST, will succeed PUT to same user)
- Pagination defaults: `page=1`, `pageSize=20`
- Maximum `pageSize` is 100 to prevent performance issues
- In-memory storage resets on application restart
- All error responses include JSON objects with `error` or `errors` keys
