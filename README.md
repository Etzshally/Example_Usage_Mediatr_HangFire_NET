# MH: CQRS, MediatR, and Hangfire Example

A basic .NET 10 Web API that demonstrates:

- **CQRS** with separate command and query types
- **MediatR** for dispatching commands and queries
- **Entity Framework Core** with PostgreSQL
- **Hangfire** for background jobs
- A Hangfire dashboard for viewing queued and processed jobs

This example uses users as a simple domain. Creating a user saves it to PostgreSQL and then queues a background job that simulates sending a welcome notification.

## How It Works

The request flow is:

```text
HTTP controller
    -> MediatR sender.Send(...)
        -> command/query handler
            -> EF Core database operation
            -> optional Hangfire background job
```

For example, `POST /api/User`:

1. `UserController` creates a `CreateUserCommand`.
2. MediatR finds `CreateUserHandler`.
3. The handler checks for a duplicate email and saves the new user.
4. The handler queues `UserBackgroundJobs.SendWelcomeNotificationAsync`.
5. Hangfire runs the job in the background.
6. The API returns the created user with HTTP `201 Created`.

The background job reads the user from PostgreSQL, logs the start of the welcome notification, waits four seconds to simulate an external provider, and logs completion.

## Prerequisites

- .NET 10 SDK
- Docker with Docker Compose
- `dotnet-ef` CLI tool for applying migrations

Install the EF CLI tool if it is not already available:

```bash
dotnet tool install --global dotnet-ef
```

## Run the Example

### 1. Start PostgreSQL

From the project directory, start the PostgreSQL service:

```bash
docker compose up -d postgres
```

The development connection string in `appsettings.Development.json` expects:

```text
Host=localhost
Port=5432
Database=mhdb
Username=postgres
Password=admin
```

### 2. Restore Packages

```bash
dotnet restore
```

### 3. Apply the Database Migrations

```bash
dotnet ef database update
```

This creates the `mhdb` database schema from the migrations in the `Migrations` directory.

### 4. Start the API

```bash
dotnet run --launch-profile http
```

The API runs at:

```text
http://localhost:5021
```

The Hangfire dashboard is available at:

```text
http://localhost:5021/hangfire
```

## Try the API

The following examples use `curl`.

### Check the API

```bash
curl http://localhost:5021/
```

Expected response:

```text
Welcome to API
```

### Create a User

```bash
curl -i http://localhost:5021/api/User \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Max Max",
    "age": 28,
    "email": "max.max@example.com",
    "isActive": true,
    "userRole": 1
  }'
```

The request returns HTTP `201 Created` and includes the new user's generated GUID.

`userRole` is a numeric enum:

- `1` - `User`
- `2` - `Moderator`
- `3` - `Admin`

The command handler rejects duplicate emails with HTTP `409 Conflict`.

### Get All Users

```bash
curl http://localhost:5021/api/User
```

This query uses `AsNoTracking()` because it only reads data.

### Get a User by ID or Email

The API also exposes:

```text
GET /api/User/lookup?id=<guid>
GET /api/User/lookup?email=<email>
```

The query handler is present, but it currently returns `null` after finding a user. As a result, the endpoint currently returns HTTP `404 Not Found` even when the user exists.

## Observe the Background Job

After creating a user:

1. Open `http://localhost:5021/hangfire`.
2. Find the queued `UserBackgroundJobs.SendWelcomeNotificationAsync` job.
3. Watch the application terminal for logs showing the job starting and finishing.

The job waits four seconds before logging completion, making it easy to see that it runs asynchronously.

## Project Structure

```text
Controllers/
  UserController.cs       HTTP endpoints; sends MediatR requests
Features/Users/
  Commands/
    CreateUser.cs         Create-user command and handler
  Queries/
    GetAllUsers.cs        Get-all-users query and handler
    GetUserByIdOrEmail.cs Get-user query and handler
Data/
  AppDbContext.cs         EF Core database context
Models/
  User.cs                 User entity
Services/
  UserBackgroundJobs.cs   Hangfire job methods
Program.cs                Dependency injection and service configuration
compose.yaml              PostgreSQL and pgAdmin containers
Migrations/               EF Core database migrations
```

## Useful URLs

| Purpose | URL |
| --- | --- |
| API root | `http://localhost:5021/` |
| Create/list users | `http://localhost:5021/api/User` |
| Lookup user | `http://localhost:5021/api/User/lookup` |
| Hangfire dashboard | `http://localhost:5021/hangfire` |
| OpenAPI JSON (Development) | `http://localhost:5021/openapi/v1.json` |

## Stop the Example

Stop the API with `Ctrl+C`, then stop PostgreSQL:

```bash
docker compose down
```

To remove the PostgreSQL data volume as well:

```bash
docker compose down -v
```
