# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY src/WinningProductsHub.Domain/WinningProductsHub.Domain.csproj src/WinningProductsHub.Domain/
COPY src/WinningProductsHub.Application/WinningProductsHub.Application.csproj src/WinningProductsHub.Application/
COPY src/WinningProductsHub.Infrastructure/WinningProductsHub.Infrastructure.csproj src/WinningProductsHub.Infrastructure/
COPY src/WinningProductsHub.Api/WinningProductsHub.Api.csproj src/WinningProductsHub.Api/

RUN dotnet restore src/WinningProductsHub.Api/WinningProductsHub.Api.csproj

# Copy everything else and build
COPY . .
WORKDIR /src/src/WinningProductsHub.Api
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

# Create non-root user
RUN useradd -m appuser && chown -R appuser:appuser /app
USER appuser

EXPOSE 5000

ENTRYPOINT ["dotnet", "WinningProductsHub.Api.dll"]
