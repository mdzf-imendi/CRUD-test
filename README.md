# WinningProductsHub

A complete B2C SaaS for discovering winning products.

## Tech Stack

- **Backend:** .NET 8 (Minimal API, EF Core, PostgreSQL)
- **Frontend:** Angular 19/20 (Standalone, TailwindCSS)
- **Database:** PostgreSQL
- **Infrastructure:** Docker Compose

## Prerequisites

- .NET 8 SDK
- Node.js & npm
- Docker & Docker Compose
- dotnet-ef tool (`dotnet tool install --global dotnet-ef`)

## Setup

1.  **Clone the repository**

2.  **Start Infrastructure**
    ```bash
    docker compose -f ops/docker-compose.yml up -d
    ```

3.  **Backend Setup**
    ```bash
    cd backend
    # Restore dependencies
    dotnet restore
    
    # Run Migrations (ensure DB is running)
    dotnet ef database update -p src/WinningProductsHub.Infrastructure/WinningProductsHub.Infrastructure.csproj -s src/WinningProductsHub.Api/WinningProductsHub.Api.csproj
    
    # Run API
    cd src/WinningProductsHub.Api
    dotnet run
    ```
    API runs at `http://localhost:5000`.
    Swagger: `http://localhost:5000/swagger`.

4.  **Frontend Setup**
    ```bash
    cd frontend
    npm install
    ng serve
    ```
    App runs at `http://localhost:4200`.

## Configuration

### Backend
Configuration is in `appsettings.json` or Environment Variables.

Key Variables:
- `ConnectionStrings:DefaultConnection`: PostgreSQL connection string.
- `Jwt:Key`: Secret key for JWT signing.
- `SuperAdmin:Email`: Email for the initial Super Admin.
- `SuperAdmin:Password`: Password for the initial Super Admin.

### Frontend
Update `src/app/services/auth.ts` and others with your API URL if not `localhost:5000`.

## Default Login
Super Admin (seeded on first run):
- **Email:** admin@example.com
- **Password:** AdminPassword123!

## Features

- **Authentication:** Register, Login, JWT with Refresh Tokens.
- **RBAC:** Super Admin, Admin, User roles.
- **Product Catalog:** List, Search, Filter.
- **Subscription Gating:** Premium products hidden for non-subscribers.
- **Billing:** Mock Billing Provider implemented (can be swapped for Stripe/Paddle).
  - Simulate Checkout: Go to Billing -> Select Plan -> Mock Checkout -> Redirects back.
  - Simulate Webhook: Use the "Simulate Webhook" button (not implemented in UI but API exists at `POST /api/billing/webhooks/mock`).

## Development

- **Migrations:**
  ```bash
  dotnet ef migrations add <Name> -p src/WinningProductsHub.Infrastructure -s src/WinningProductsHub.Api
  ```

## Tests

Run backend tests:
```bash
dotnet test backend/tests/WinningProductsHub.Tests
```
