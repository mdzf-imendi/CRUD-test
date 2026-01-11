#!/bin/bash

# Add Migration Script
# Usage: ./add-migration.sh MigrationName

set -e

if [ -z "$1" ]; then
    echo "Usage: ./add-migration.sh <MigrationName>"
    exit 1
fi

MIGRATION_NAME=$1

echo "📝 Adding migration: $MIGRATION_NAME"

cd "$(dirname "$0")/../../backend"

dotnet ef migrations add "$MIGRATION_NAME" \
  --project src/WinningProductsHub.Infrastructure \
  --startup-project src/WinningProductsHub.Api \
  --context AppDbContext \
  --output-dir Data/Migrations

echo "✅ Migration '$MIGRATION_NAME' created successfully!"
