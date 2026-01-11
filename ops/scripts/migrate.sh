#!/bin/bash

# Database Migration Script
# Usage: ./migrate.sh [environment]

set -e

ENVIRONMENT=${1:-Development}

echo "🗄️  Running database migrations for $ENVIRONMENT environment..."

cd "$(dirname "$0")/../../backend"

# Install EF Core tools if not installed
dotnet tool restore 2>/dev/null || dotnet tool install --global dotnet-ef

# Run migrations
dotnet ef database update \
  --project src/WinningProductsHub.Infrastructure \
  --startup-project src/WinningProductsHub.Api \
  --context AppDbContext

echo "✅ Migrations completed successfully!"
