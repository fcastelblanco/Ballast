# Ballast

Full-stack web application built with .NET 10 and Angular 19, orchestrated by .NET Aspire.

## Tech Stack

| Layer | Technology |
|---|---|
| Orchestration | .NET Aspire 9.5.2 |
| API | ASP.NET Core 10, FastEndpoints 8.1 |
| API Docs | Scalar (via `/scalar/v1`) |
| Architecture | Clean Architecture |
| Auth | JWT Bearer — `IOptionsMonitor<JwtSettings>` with startup validation |
| Database | SQLite — raw ADO.NET (`Microsoft.Data.Sqlite`) |
| Frontend | Angular 19, Bootstrap 5 |
| Tests | xUnit 2.9, NSubstitute 5.3, WebApplicationFactory |

## Project Structure

```
Ballast/
├── src/
│   ├── backend/
│   │   ├── aspire/              # .NET Aspire AppHost — orchestrates api + frontend
│   │   ├── api/
│   │   │   ├── Features/Users/  # FastEndpoints grouped by operation
│   │   │   │   ├── DeleteUser/
│   │   │   │   ├── GetAllUsers/
│   │   │   │   ├── GetUserById/
│   │   │   │   ├── Login/
│   │   │   │   ├── Register/
│   │   │   │   └── UpdateUser/
│   │   │   └── Options/         # IConfigureNamedOptions<JwtBearerOptions>
│   │   ├── application/
│   │   │   ├── Common/
│   │   │   │   ├── Exceptions/  # NotFoundException, DuplicateEmailException, InvalidCredentialsException
│   │   │   │   └── Interfaces/  # IUserRepository, IUserService, IJwtService, IPasswordHasher
│   │   │   └── Users/           # UserService, UserDto, AuthTokenDto
│   │   ├── domain/
│   │   │   └── Entities/        # User
│   │   ├── infrastructure/
│   │   │   ├── Data/            # SqliteConnectionFactory, DatabaseInitializer (schema + seed)
│   │   │   ├── Repositories/    # UserRepository (raw ADO.NET)
│   │   │   ├── Services/        # JwtService, PasswordHasher
│   │   │   └── Settings/        # JwtSettings (options pattern)
│   │   └── serviceDefaults/     # Shared Aspire defaults (OpenTelemetry, health checks)
│   └── frontend/
│       └── app/                 # Angular 19 standalone components
│           ├── core/
│           │   ├── guards/      # auth.guard.ts
│           │   ├── interceptors/# auth + loading interceptors
│           │   ├── models/      # user.model.ts, auth.model.ts
│           │   └── services/    # AuthService, UserService, LoadingService
│           ├── features/
│           │   ├── auth/        # Login, Register
│           │   └── users/       # UserList, UserForm
│           └── shared/
│               └── components/  # LoadingSpinner
└── test/
    ├── unitTest/                # UserService in isolation — NSubstitute mocks
    ├── integrationTest/         # UserRepository against a real SQLite file
    └── endpointTest/            # Full HTTP cycle via WebApplicationFactory
```

## Architecture

The backend follows Clean Architecture with a plain service layer (no CQRS bus):

```
HTTP Request
  → FastEndpoints endpoint
  → IUserService (Application layer)
  → IUserRepository (interface in Application, implemented in Infrastructure)
  → UserRepository — raw ADO.NET SQL
  → SQLite file
```

**Dependency direction:** `api` → `application` → `domain` ← `infrastructure`

- `domain` — no dependencies, pure entities
- `application` — defines interfaces and `UserService` business logic
- `infrastructure` — implements interfaces with ADO.NET; no ORM
- `api` — wires everything together via FastEndpoints

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) with npm
- [Angular CLI](https://angular.io/cli): `npm install -g @angular/cli`

## Getting Started

### 1. Install frontend dependencies

```bash
cd src/frontend/app
npm install
```

### 2. Run via Aspire (recommended)

Launches the API and Angular dev server together with the Aspire dashboard:

```bash
cd src/backend/aspire
dotnet run
```

| Service | URL |
|---|---|
| Aspire Dashboard | http://localhost:15097 |
| API | assigned by Aspire |
| Angular | assigned by Aspire |
| API docs (Scalar) | `{api-url}/scalar/v1` |

### 3. Run services manually

**API** (from solution root):

```bash
dotnet run --project src/backend/api/api.csproj --launch-profile http
```

The database (`ballast.db`) is created automatically in `src/backend/api/` on first run, and the schema and seed data are applied.

**Frontend** (from `src/frontend/app/`):

```bash
npm start
```

Angular dev server starts at `http://localhost:4200`. API calls are proxied to `http://localhost:5247` via `proxy.conf.json`.

## Demo Credentials

The database is seeded automatically on first startup:

| Email | Password | Name |
|---|---|---|
| admin@ballast.dev | Admin1234! | Admin User |
| alice@ballast.dev | Alice1234! | Alice Smith |
| bob@ballast.dev | Bob12345! | Bob Jones |

## API Endpoints

### Auth (anonymous)

| Method | Path | Description |
|---|---|---|
| `POST` | `/auth/register` | Register a new user, returns JWT |
| `POST` | `/auth/login` | Authenticate, returns JWT |

### Users (requires JWT)

| Method | Path | Description |
|---|---|---|
| `GET` | `/users` | Returns all users |
| `GET` | `/users/{id}` | Returns a user by ID |
| `PUT` | `/users/{id}` | Updates a user's details |
| `DELETE` | `/users/{id}` | Deletes a user |

### System

| Method | Path | Description |
|---|---|---|
| `GET` | `/scalar/v1` | Interactive API docs (development only) |
| `GET` | `/openapi/v1.json` | Raw OpenAPI spec (development only) |
| `GET` | `/health` | Health check |
| `GET` | `/alive` | Liveness probe |

## Configuration

JWT settings are bound to `JwtSettings` via the Options pattern and validated at startup — the application will not start if any required value is missing or invalid.

```json
"Jwt": {
  "Secret": "<min-32-char-secret>",
  "Issuer": "Ballast",
  "Audience": "BallastUsers",
  "ExpiryMinutes": 60
}
```

`JwtSettings` is consumed via `IOptionsMonitor<JwtSettings>`, so configuration changes are picked up at runtime without a restart.

The SQLite database path is resolved at startup relative to the API's content root (`src/backend/api/ballast.db`), so it is consistent regardless of the working directory from which `dotnet run` is invoked.

## Running Tests

Run each test project from the solution root:

```bash
dotnet test test/unitTest
dotnet test test/integrationTest
dotnet test test/endpointTest
```

| Project | What it tests | Approach |
|---|---|---|
| `unitTest` | `UserService` business logic | NSubstitute mocks for all dependencies |
| `integrationTest` | `UserRepository` SQL operations | Real SQLite file, isolated per test run |
| `endpointTest` | Full HTTP request/response cycle | `WebApplicationFactory<Program>` with isolated SQLite |
