# Product Management API

A production-style RESTful backend for managing **Products** and their inventory **Items**, built with **.NET 8**, **ASP.NET Core Web API**, **Entity Framework Core**, and **JWT authentication** (with refresh-token rotation).

The solution follows **Clean Architecture** (Domain → Application → Infrastructure → API) and demonstrates the repository + unit-of-work patterns, FluentValidation, API versioning, structured logging, Swagger/OpenAPI docs, containerization, and automated tests.

---

## Table of Contents

- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Running Locally (quickest)](#running-locally-quickest)
- [Running with Docker](#running-with-docker)
- [Default Credentials](#default-credentials)
- [Authentication Flow](#authentication-flow)
- [API Endpoints](#api-endpoints)
- [Configuration](#configuration)
- [Testing](#testing)
- [Security Measures](#security-measures)
- [Performance Considerations](#performance-considerations)
- [Deployment](#deployment)

---

## Architecture

The code is split into four layers with dependencies pointing inward, so business rules never depend on frameworks or the database:

```
API  ─────────►  Application  ─────────►  Domain
 │                    ▲
 └──►  Infrastructure ┘  (implements Application interfaces)
```

- **Domain** – entities, value rules, and custom exceptions. No external dependencies.
- **Application** – use cases (services), DTOs, interfaces, validators, and mapping. Depends only on Domain.
- **Infrastructure** – EF Core `DbContext`, repositories, unit of work, JWT/password services. Implements the Application interfaces.
- **API** – controllers, middleware, filters, DI composition, and configuration.

## Tech Stack

| Concern | Choice |
|---|---|
| Framework | .NET 8 / ASP.NET Core Web API |
| Data access | Entity Framework Core 8 |
| Database | SQL Server (Docker/production) · SQLite (local dev) |
| Auth | JWT access tokens + rotating refresh tokens, role-based authorization |
| Validation | FluentValidation |
| Docs | Swagger / OpenAPI (Swashbuckle) |
| Logging | Serilog (console + rolling file) |
| Versioning | Asp.Versioning (URL segment `v1`) |
| Tests | xUnit, Moq, FluentAssertions, WebApplicationFactory |
| Container | Docker + Docker Compose |

## Project Structure

```
ProductApi/
├── src/
│   ├── Domain/              # Entities, enums, exceptions
│   ├── Application/         # DTOs, interfaces, services, validators, mapping
│   ├── Infrastructure/      # EF Core, repositories, UnitOfWork, JWT/identity
│   └── API/                 # Controllers, middleware, filters, extensions, Program.cs
├── tests/
│   ├── Application.Tests/   # Unit tests for services (Moq)
│   ├── Infrastructure.Tests/# Repository tests (EF Core InMemory)
│   └── API.Tests/           # Integration tests (WebApplicationFactory)
├── Dockerfile
├── docker-compose.yml
└── ProductApi.sln
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Optional: [Docker Desktop](https://www.docker.com/products/docker-desktop/) (only needed for the SQL Server / container route)

## Running Locally (quickest)

No database server required — local development uses a self-contained **SQLite** file and seeds sample data automatically.

```bash
dotnet restore
dotnet run --project src/API
```

Then open Swagger UI in your browser:

```
http://localhost:5080/swagger
```

The interactive API documentation looks like this:

![Swagger UI](docs/swagger-ui.png)

> The exact port is printed in the console. To force it, run:
> `dotnet run --project src/API --urls http://localhost:5080`

The database (`productapi.db`) is created and seeded on first start with an admin user and two sample products.

## Running with Docker

This spins up **SQL Server 2022** and the API together:

```bash
docker compose up --build
```

- API: `http://localhost:8080/swagger`
- SQL Server: `localhost:1433` (user `sa`)

Stop and remove everything with `docker compose down` (add `-v` to drop the database volume).

## Default Credentials

A seeded administrator account is available immediately:

| Username | Password | Role |
|---|---|---|
| `admin` | `Admin@123` | Admin |

You can also self-register via `POST /api/v1/auth/register` (new users get the `User` role).

## Authentication Flow

1. **Login** (`POST /api/v1/auth/login`) with username/password → receive a short-lived **access token** and a **refresh token**.
2. Send the access token on protected requests: `Authorization: Bearer <accessToken>`.
3. When the access token expires, call **`POST /api/v1/auth/refresh`** with the refresh token to get a new pair. The used refresh token is **revoked (rotated)**.
4. Authorization is **role-based**: reads require any authenticated user; create/update/delete require the **Admin** role.

In Swagger UI, click **Authorize**, paste the access token, and all requests will include it.

## API Endpoints

All endpoints are versioned under `/api/v1`.

### Auth
| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/auth/register` | Anonymous | Register a new user |
| POST | `/api/v1/auth/login` | Anonymous | Log in and get tokens |
| POST | `/api/v1/auth/refresh` | Anonymous | Rotate refresh token |

### Products
| Method | Route | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/products?pageNumber=1&pageSize=10&search=` | Authenticated | Paged list with optional search |
| GET | `/api/v1/products/{id}` | Authenticated | Get a product |
| POST | `/api/v1/products` | Admin | Create a product |
| PUT | `/api/v1/products/{id}` | Admin | Update a product |
| DELETE | `/api/v1/products/{id}` | Admin | Delete a product |

### Items (nested under a product)
| Method | Route | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/products/{productId}/items` | Authenticated | List a product's items |
| GET | `/api/v1/products/{productId}/items/{itemId}` | Authenticated | Get an item |
| POST | `/api/v1/products/{productId}/items` | Admin | Add an item |
| PUT | `/api/v1/products/{productId}/items/{itemId}` | Admin | Update item quantity |
| DELETE | `/api/v1/products/{productId}/items/{itemId}` | Admin | Delete an item |

### Consistent response envelope

```json
{
  "success": true,
  "message": "Product created.",
  "data": { "id": 3, "productName": "Keyboard", "createdBy": "admin", "totalQuantity": 0 },
  "errors": null
}
```

Errors use the same shape with `success: false` and an `errors` array for validation failures.

## Configuration

Configuration lives in `src/API/appsettings.json` (SQL Server defaults) and `src/API/appsettings.Development.json` (SQLite). Every setting can be overridden with environment variables (e.g. `Jwt__Key`, `ConnectionStrings__DefaultConnection`).

| Key | Purpose |
|---|---|
| `DatabaseProvider` | `SqlServer` or `Sqlite` |
| `ConnectionStrings:DefaultConnection` | Database connection string |
| `Jwt:Key` | Signing key (use a long random secret; **override in production**) |
| `Jwt:AccessTokenMinutes` | Access token lifetime |
| `Jwt:RefreshTokenDays` | Refresh token lifetime |

## Testing

Run the full test suite (unit + integration):

```bash
dotnet test
```

- **Application.Tests** – service logic with mocked dependencies (Moq).
- **Infrastructure.Tests** – repository behavior against EF Core InMemory.
- **API.Tests** – end-to-end HTTP tests via `WebApplicationFactory` (auth, RBAC, validation, CRUD).

## Security Measures

- JWT authentication with short-lived access tokens and **refresh-token rotation**.
- **Role-based authorization** on mutating endpoints (Admin only).
- Passwords hashed with ASP.NET Core Identity's `PasswordHasher` (PBKDF2).
- Input validation with FluentValidation on all write endpoints.
- Security response headers (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`).
- CORS policy and HTTPS redirection configured.

> Note: the sample `Jwt:Key` values are for demo only. Provide a strong secret via environment variables/secret store in real deployments.

## Performance Considerations

- `AsNoTracking()` on all read-only queries.
- **Pagination** on the products collection endpoint.
- Indexes on `Product.ProductName`, `Item.ProductId`, and unique indexes on user `Username`/`Email`.
- **Response compression** (gzip) middleware.
- Async/await end-to-end with `CancellationToken` propagation.

## Deployment

- **Container**: the multi-stage `Dockerfile` publishes a trimmed runtime image; `docker compose up --build` runs the API with SQL Server.
- **Configuration**: supply secrets (JWT key, connection string) via environment variables or a secret manager.
- **Database**: on startup the app ensures the schema exists and seeds initial data. For controlled schema changes in production, EF Core migrations can be layered on top of the existing model.
