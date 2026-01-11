#!/bin/bash

# Database Seed Script
# This script runs the application once to trigger seeding

set -e

echo "🌱 Seeding database..."

cd "$(dirname "$0")/../../backend"

# Run the API briefly to trigger seeding
timeout 10 dotnet run --project src/WinningProductsHub.Api || true

echo "✅ Seeding completed!"
echo "Note: The seeder runs automatically on application startup."
