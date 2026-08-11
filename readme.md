# CRUD.API

## Overview

- `CRUD.API` is a `.NET 9` Web API that provides 3 user endpoints: create, update, and get by id.
- `CRUD.API.DataAccess` contains Dapper-based SQL data access logic.
- `CRUD.API.SQLDB` contains SQL database artifacts, including table and stored procedures under:
  - `dbo\Tables`
  - `dbo\StoredProcedures`
- `CRUD.API.UnitTests` contains unit tests for controller and service logic.
- `CRUD.API.IntegrationTests` contains end-to-end API tests using LocalDB.

## Runtime dependency

- The project expects SQL Server/LocalDB on Windows (SQL tooling).
- On API startup, the app automatically creates the configured database (if missing), then ensures the `dbo.Users` table and required stored procedures exist.

## API endpoints

- `POST /api/users` - create user (`409 Conflict` when email already exists)
- `PUT /api/users/{id}` - update user
- `GET /api/users/{id}` - get user by id

## Test summary

### Integration tests

- `CreateThenGet_ShouldReturnCreatedUser`: verifies create followed by get returns the same persisted user data.
- `Update_ShouldPersistChanges`: verifies update persists changes and subsequent get returns updated fields.

### Unit tests

- `GetById_Returns404_WhenServiceReturnsNull`: verifies controller returns `404` when the service returns no user.
- `GetById_Returns200WithPayload_WhenFound`: verifies controller returns `200` and the expected payload when user exists.
- `Create_Returns201Created_WithCreatedAtAction`: verifies controller returns `201` with `CreatedAtAction` and route id.
- `Create_Returns409Conflict_WhenEmailAlreadyExists`: verifies controller returns `409` when create fails due to duplicate email.
- `CreateAsync_GeneratesNewId_AndPassesExpectedFieldsToRepository`: verifies service creates a new id and passes expected fields to repository.
- `CreateAsync_ThrowsDuplicateEmailException_WhenRepositoryRejectsDuplicateEmail`: verifies service propagates duplicate-email conflict from repository.
- `UpdateAsync_PassesCorrectIdAndRequestToRepository_AndReturnsRepositoryResult(true)`: verifies service passes correct update payload and returns `true`.
- `UpdateAsync_PassesCorrectIdAndRequestToRepository_AndReturnsRepositoryResult(false)`: verifies service passes correct update payload and returns `false`.


## Postman manual testing

Use one of:

- `http://localhost:5208`
- `https://localhost:7066`

Set `Content-Type: application/json` for `POST` and `PUT`.

### 1) Create user

**POST** `{{baseUrl}}/api/users`

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane.doe+1@example.com",
  "dob": "1990-01-01"
}
```

Expected: `201 Created` with response body containing `id`.

### 2) Get user

**GET** `{{baseUrl}}/api/users/{{userId}}`

Use `userId` from create response.

Expected: `200 OK` with created user payload.

### 3) Update user

**PUT** `{{baseUrl}}/api/users/{{userId}}`

```json
{
  "firstName": "Janet",
  "lastName": "Doe",
  "email": "janet.doe+1@example.com",
  "dob": "1990-01-01"
}
```

Expected: `204 No Content`.

### 4) Get user again

**GET** `{{baseUrl}}/api/users/{{userId}}`

Expected: `200 OK` with updated values.

### 5) Duplicate email check

Call create again with the same email:

**POST** `{{baseUrl}}/api/users`

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane.doe+1@example.com",
  "dob": "1990-01-01"
}
```

Expected: `409 Conflict`.
