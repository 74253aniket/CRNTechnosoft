# Product Management REST API

Production-ready **Product Management REST API** built with **.NET 8**, **Clean Architecture**, **JWT Authentication**, **Entity Framework Core**, and enterprise best practices.

## Architecture

```mermaid
flowchart TB
    subgraph Presentation["API Layer"]
        Controllers
        Middleware
        Filters
    end

    subgraph Application["Application Layer"]
        Services
        DTOs
        Validators
        Mapping
    end

    subgraph Domain["Domain Layer"]
        Entities
        Exceptions
        Events
    end

    subgraph Infrastructure["Infrastructure Layer"]
        EFCore[(SQL Server)]
        Identity
        Repositories
        UnitOfWork
        Serilog
    end

    Controllers --> Services
    Services --> Repositories
    Repositories --> EFCore
    Services --> Domain
    Infrastructure --> Application
    Application --> Domain
```

## Solution Structure

```text
ProductManagement.slnx
├── src
│   ├── API                 # Controllers, Middleware, Filters, Extensions
│   ├── Application         # DTOs, Services, Validators, Mapping
│   ├── Domain              # Entities, Enums, Events, Exceptions
│   └── Infrastructure      # EF Core, Repositories, Identity, Logging
├── tests
│   ├── API.Tests           # Integration tests (WebApplicationFactory)
│   ├── Application.Tests   # Unit tests (xUnit + Moq)
│   └── Infrastructure.Tests
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2022](https://www.microsoft.com/sql-server) (or Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (optional)

## Setup Instructions

### 1. Clone and restore

```bash
git clone <repository-url>
cd "CRN ASSIGNMENT"
dotnet restore ProductManagement.slnx
```

### 2. Configure connection string

Update `src/API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=ProductManagementDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
}
```

### 3. Apply migrations

```bash
dotnet ef database update --project src/Infrastructure/Infrastructure.csproj --startup-project src/API/API.csproj
```

Migrations are applied automatically on API startup when using a relational database.

### 4. Run the API

```bash
dotnet run --project src/API/API.csproj
```

Swagger UI: `https://localhost:7xxx/swagger` (Development)

### Default Admin User

| Field    | Value                        |
|----------|------------------------------|
| Email    | admin@productmanagement.com  |
| Password | Admin@12345                  |
| Role     | Admin                        |

## Docker Commands

```bash
# Start SQL Server + API
docker compose up --build -d

# View logs
docker compose logs -f api

# Stop services
docker compose down
```

### Environment Variables (docker-compose.yml)

| Variable                  | Default                                              |
|---------------------------|------------------------------------------------------|
| `DB_PASSWORD`             | YourStrong@Passw0rd                                  |
| `DB_NAME`                 | ProductManagementDb                                  |
| `API_PORT`                | 8080                                                 |
| `JWT_SECRET_KEY`          | (see appsettings.json)                               |
| `ADMIN_EMAIL`             | admin@productmanagement.com                          |
| `ADMIN_PASSWORD`          | Admin@12345                                          |

## Authentication Flow

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant AuthService
    participant DB

    Client->>API: POST /api/v1/auth/login
    API->>AuthService: LoginAsync
    AuthService->>DB: Validate credentials
    AuthService-->>Client: Access Token + Refresh Token

    Client->>API: POST /api/v1/auth/refresh-token
    API->>AuthService: RefreshTokenAsync (rotation)
    AuthService->>DB: Revoke old token, store new
    AuthService-->>Client: New Access + Refresh tokens

    Client->>API: POST /api/v1/auth/logout
    AuthService->>DB: Revoke refresh token
```

1. **Register** – Creates user with `User` role.
2. **Login** – Returns JWT access token (15 min) + refresh token (7 days).
3. **Refresh** – Rotates refresh token and issues new access token.
4. **Logout** – Revokes refresh token.

Include header: `Authorization: Bearer {accessToken}`

## API Endpoints

### Authentication

| Method | Endpoint                      | Auth     |
|--------|-------------------------------|----------|
| POST   | `/api/v1/auth/register`       | Public   |
| POST   | `/api/v1/auth/login`          | Public   |
| POST   | `/api/v1/auth/refresh-token`  | Public   |
| POST   | `/api/v1/auth/logout`         | Public   |

### Products

| Method | Endpoint                   | Auth              |
|--------|----------------------------|-------------------|
| GET    | `/api/v1/products`         | User / Admin      |
| GET    | `/api/v1/products/{id}`    | User / Admin      |
| POST   | `/api/v1/products`         | Admin             |
| PUT    | `/api/v1/products/{id}`    | Admin             |
| DELETE | `/api/v1/products/{id}`    | Admin             |

**Query parameters:** `page`, `pageSize`, `search`, `sortBy`, `sortDescending`

Example:

```http
GET /api/v1/products?page=1&pageSize=10&search=laptop&sortBy=ProductName
```

### Items

| Method | Endpoint                                    | Auth         |
|--------|---------------------------------------------|--------------|
| GET    | `/api/v1/products/{productId}/items`      | User / Admin |
| POST   | `/api/v1/products/{productId}/items`        | Admin        |
| PUT    | `/api/v1/items/{id}`                        | Admin        |
| DELETE | `/api/v1/items/{id}`                        | Admin        |

## API Response Format

**Success:**

```json
{
  "success": true,
  "message": "Request completed successfully.",
  "data": { },
  "correlationId": "guid"
}
```

**Error:**

```json
{
  "success": false,
  "message": "Validation failed.",
  "errors": { "ProductName": ["ProductName is required."] },
  "correlationId": "guid",
  "traceId": "trace-id"
}
```

## Testing Commands

```bash
# Run all tests
dotnet test ProductManagement.slnx

# Run with code coverage
dotnet test ProductManagement.slnx --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/Application.Tests/Application.Tests.csproj
dotnet test tests/API.Tests/API.Tests.csproj
```

### Test Coverage

- **Unit Tests:** `ProductService`, `ItemService`, `AuthService`
- **Integration Tests:** Authentication, Product CRUD, Item CRUD
- **Target:** 80%+ coverage

## Migration Commands

```bash
# Add migration
dotnet ef migrations add MigrationName --project src/Infrastructure/Infrastructure.csproj --startup-project src/API/API.csproj --output-dir Data/Migrations

# Update database
dotnet ef database update --project src/Infrastructure/Infrastructure.csproj --startup-project src/API/API.csproj

# Remove last migration
dotnet ef migrations remove --project src/Infrastructure/Infrastructure.csproj --startup-project src/API/API.csproj
```

## NuGet Packages

| Layer          | Packages |
|----------------|----------|
| **Domain**     | Microsoft.Extensions.Identity.Stores |
| **Application**| FluentValidation, AutoMapper, EF Identity, JWT |
| **Infrastructure** | EF Core SqlServer, Identity EF, JwtBearer, Serilog |
| **API**        | Asp.Versioning, Swashbuckle, Serilog |
| **Tests**      | xUnit, Moq, FluentAssertions, Mvc.Testing |

## Key Features

- Clean Architecture with SOLID principles
- Repository + Unit of Work patterns
- JWT + Refresh Token rotation
- Role-based authorization (Admin / User)
- FluentValidation
- Global exception handling
- Correlation ID tracking
- Pagination, sorting, search
- Soft delete support
- Serilog structured logging
- API versioning (`/api/v1/...`)
- Docker & Docker Compose
- Swagger with JWT authorization

## License

Technical assessment project – CRN Technosoft.
