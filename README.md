# WinningProductsHub

A complete, production-ready B2C SaaS platform for discovering curated "winning products" - a subscription-based database of e-commerce product opportunities with metadata, scoring, images, markets, and supplier links.

## 🏗️ Architecture

```
/workspace
├── backend/                     # .NET 8 Backend
│   ├── src/
│   │   ├── WinningProductsHub.Api/           # Minimal API endpoints
│   │   ├── WinningProductsHub.Application/   # Business logic, DTOs, interfaces
│   │   ├── WinningProductsHub.Domain/        # Domain entities, enums
│   │   └── WinningProductsHub.Infrastructure/ # EF Core, services, billing
│   └── tests/
│       └── WinningProductsHub.Tests/         # xUnit tests
├── frontend/                    # Angular 20 Frontend
│   └── src/
│       ├── app/
│       │   ├── core/           # Services, guards, interceptors, models
│       │   ├── features/       # Feature modules (auth, products, billing, admin)
│       │   └── shared/         # Shared components
│       └── environments/
└── ops/                         # DevOps & Infrastructure
    ├── docker-compose.yml
    └── scripts/
```

## 🚀 Quick Start

### Prerequisites

- Docker & Docker Compose
- .NET 8 SDK (for local development)
- Node.js 20+ (for frontend development)

### Option 1: Docker Compose (Recommended)

```bash
# Start all services
cd ops
docker-compose up -d

# View logs
docker-compose logs -f
```

This starts:
- PostgreSQL database on port 5432
- Backend API on port 5000
- Frontend on port 4200
- Redis on port 6379 (optional)

### Option 2: Local Development

#### Backend

```bash
cd backend

# Install EF Core tools
dotnet tool install --global dotnet-ef

# Start PostgreSQL (if not using Docker)
docker run -d --name wph-db -p 5432:5432 \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=winningproductshub \
  postgres:16-alpine

# Apply migrations
dotnet ef database update \
  --project src/WinningProductsHub.Infrastructure \
  --startup-project src/WinningProductsHub.Api

# Run the API
dotnet run --project src/WinningProductsHub.Api
```

The API will be available at http://localhost:5000

#### Frontend

```bash
cd frontend

# Install dependencies
npm install

# Start development server
ng serve
```

The frontend will be available at http://localhost:4200

## 🔑 Admin Login

On first startup, a Super Admin user is seeded from environment variables:

- **Email**: `admin@winningproductshub.com` (or value of `SuperAdmin__Email`)
- **Password**: `Admin123!@#` (or value of `SuperAdmin__Password`)

⚠️ **Important**: Change these credentials in production!

## 📚 API Documentation

When running in development, Swagger UI is available at:

http://localhost:5000/swagger

### Key Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/auth/register` | POST | Register new user |
| `/auth/login` | POST | Login and get tokens |
| `/auth/refresh` | POST | Refresh access token |
| `/products` | GET | List products (with optional auth) |
| `/products/{id}` | GET | Get product details |
| `/billing/plans` | GET | Get subscription plans |
| `/billing/checkout-session` | POST | Create checkout session |
| `/admin/dashboard` | GET | Admin metrics (Admin only) |
| `/admin/users` | GET | List users (Admin only) |

## 💳 Billing Integration

The platform supports multiple billing providers through an abstraction layer:

### Mock Provider (Default)

For local development and testing. Checkout URLs redirect back with mock subscription data.

```bash
# Test checkout flow
1. Login as a user
2. Go to /pricing
3. Click "Subscribe Now" on any plan
4. You'll be redirected back with an active subscription
```

### Stripe Provider

Set these environment variables:

```env
Billing__Provider=Stripe
Billing__Stripe__SecretKey=sk_test_...
Billing__Stripe__PublishableKey=pk_test_...
Billing__Stripe__WebhookSecret=whsec_...
Billing__Stripe__PriceIds__monthly=price_...
Billing__Stripe__PriceIds__quarterly=price_...
Billing__Stripe__PriceIds__biannual=price_...
Billing__Stripe__PriceIds__annual=price_...
```

### Testing Webhooks Locally

Using the Mock provider:

```bash
# Simulate a webhook event
curl -X POST http://localhost:5000/billing/webhooks/mock \
  -H "Content-Type: application/json" \
  -H "X-Webhook-Signature: mock_signature" \
  -d '{
    "event": "subscription.created",
    "event_id": "evt_123",
    "data": {
      "customer_id": "cust_123",
      "subscription_id": "sub_123",
      "plan_code": "monthly",
      "status": "active"
    }
  }'
```

## 🔐 Security Features

- **Password Hashing**: BCrypt with work factor 12
- **JWT Tokens**: Access (15min) + Refresh (7 days) with rotation
- **Rate Limiting**: 10 req/min on auth endpoints, 100 req/min general
- **Email Verification**: Required for new accounts
- **Audit Logging**: All admin actions logged

## 🛡️ Subscription Access Policy

Access is determined by a single source of truth (`SubscriptionAccessService`):

```
IF subscription.status IN (Active, Trialing) AND current_period_end > NOW
  → Premium Access
ELSE IF subscription.status = Canceled AND current_period_end > NOW
  → Premium Access (until period end)
ELSE
  → Preview Only (limited product details)
```

## 👥 Role-Based Access Control

| Role | Permissions |
|------|-------------|
| `SUPER_ADMIN` | Full access to everything |
| `ADMIN` | Manage products, view users (no system settings) |
| `SUPPORT` | Read-only access to users & subscriptions |
| `USER` | Normal subscriber access |

## 🧪 Running Tests

```bash
cd backend
dotnet test
```

Tests cover:
- Auth service (registration, login, token verification)
- Subscription access policy
- Product queries and gating

## 📁 Database Schema

### Core Tables

- `users` - User accounts with credentials and status
- `roles` - Role definitions (User, Support, Admin, SuperAdmin)
- `user_roles` - User-role assignments
- `products` - Winning product catalog
- `product_images` - Product image gallery
- `favorites` - User saved products
- `product_notes` - User notes on products
- `subscriptions` - Subscription records
- `audit_logs` - Admin action audit trail
- `processed_webhook_events` - Webhook idempotency tracking

### Database Indexes

Recommended indexes for production:
- `users.email` (unique)
- `products.category`, `products.platform`, `products.is_published`
- `subscriptions.user_id`, `subscriptions.status`, `subscriptions.current_period_end`
- `audit_logs.actor_user_id`, `audit_logs.action`, `audit_logs.created_at`

## ⚙️ Configuration

### Backend (`backend/.env.example`)

```env
# Database
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=winningproductshub;Username=postgres;Password=postgres

# JWT
Jwt__SecretKey=YOUR_SUPER_SECRET_JWT_KEY_MIN_32_CHARACTERS_LONG
Jwt__Issuer=WinningProductsHub
Jwt__Audience=WinningProductsHub

# Super Admin
SuperAdmin__Email=admin@winningproductshub.com
SuperAdmin__Password=Admin123!@#

# Billing
Billing__Provider=Mock
```

### Frontend (`frontend/src/environments/environment.ts`)

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000',
  appName: 'WinningProductsHub'
};
```

## 🔄 Subscription Plans

| Plan | Duration | Price | Discount |
|------|----------|-------|----------|
| Monthly | 1 month | $29.99 | - |
| Quarterly | 3 months | $74.97 | 16.7% |
| Biannual | 6 months | $119.94 | 33.3% |
| Annual | 12 months | $179.88 | 50% |

## 📝 Static Pages

The following pages are included with placeholder content:

- `/terms` - Terms of Service
- `/privacy` - Privacy Policy
- `/refund` - Refund Policy (14-day window)

## 🎨 Frontend Features

- **Responsive Design**: TailwindCSS with mobile-first approach
- **State Management**: Angular Signals for reactive state
- **Route Guards**: Authentication and role-based access control
- **Token Refresh**: Automatic token refresh on 401 responses
- **Optimistic Updates**: Immediate UI feedback for actions

## 🔧 Customization

### Changing App Name

1. Update `App__AppName` in backend configuration
2. Update `appName` in `frontend/src/environments/environment.ts`

### Adding New Product Categories

Update the category options in:
- `frontend/src/app/features/products/product-list.component.ts`
- `frontend/src/app/features/admin/product-form.component.ts`

### Modifying Refund Window

Update `App__RefundWindowDays` in backend configuration and the corresponding display in `refund.component.ts`.

## 📊 E2E Smoke Test Instructions

1. **Start the application** using Docker Compose or local development setup

2. **Register a new user**:
   - Navigate to http://localhost:4200/auth/register
   - Fill in the form and submit
   - Check console logs for verification email link

3. **Login and browse products**:
   - Navigate to http://localhost:4200/auth/login
   - Login with your credentials
   - Browse products at http://localhost:4200/products
   - Note: Premium fields are blurred without subscription

4. **Subscribe**:
   - Go to http://localhost:4200/pricing
   - Click "Subscribe Now" on any plan
   - Complete mock checkout
   - Verify premium access unlocked

5. **Admin Dashboard** (login as admin):
   - Navigate to http://localhost:4200/admin
   - View dashboard metrics
   - Manage products, users, subscriptions
   - View audit logs

## 🚀 Production Deployment

### Environment Variables

Ensure all secrets are set via environment variables, not in code:

```bash
export ConnectionStrings__DefaultConnection="Host=prod-db;..."
export Jwt__SecretKey="production-secret-key-very-long-and-random"
export SuperAdmin__Password="strong-production-password"
export Billing__Provider="Stripe"
export Billing__Stripe__SecretKey="sk_live_..."
```

### Health Check

```bash
curl http://localhost:5000/health
```

### Database Migrations

```bash
cd ops/scripts
./migrate.sh Production
```

## 📄 License

This project is proprietary. All rights reserved.

## 🤝 Support

For support inquiries, contact support@example.com
