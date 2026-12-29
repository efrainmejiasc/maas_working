# MAAS Route Planner - Agent Guide

This document provides essential information for agents working on the MAAS (Mobility as a Service) Route Planner project.

## Project Overview

**Technology Stack**: C# .NET 6 Web API with PostgreSQL and MongoDB
**Primary Purpose**: Transportation route planning service integrating with HAFAS European public transit data
**Architecture**: Clean N-tier architecture with microservices patterns

## Project Structure

```
Vettica.Maas.App.RoutePlanner/
├── Api/                    # Web API controllers and endpoints
├── Business/               # Business logic and service orchestration
├── Infrastructure/         # External service integrations (HAFAS API)
├── Dtos/                   # Data Transfer Objects (Request/Response models)
├── DataRelationalModel/    # PostgreSQL EF Core models and repositories
├── DataDocumentalModel/    # MongoDB document storage and repositories
├── Common/                 # Shared utilities and logging
└── Constants/              # Configuration classes and constants
```

## Key Development Commands

### Build and Run
```bash
dotnet build Vettica.Maas.App.RoutePlanner.sln
dotnet run --project Vettica.Maas.App.RoutePlanner.Api
```

### Database Operations
```bash
# Apply migrations (PostgreSQL)
dotnet ef database update --project Vettica.Maas.App.RoutePlanner.DataRelationalModel

# Create new migration
dotnet ef migrations add MigrationName --project Vettica.Maas.App.RoutePlanner.DataRelationalModel
```

### Testing
```bash
dotnet test Vettica.Maas.App.RoutePlanner.sln
```

## Core Components

### API Controllers
- **RoutePlannerTripSearchController**: Trip planning and routing endpoints
- **RoutePlannerLocationController**: Location search and geocoding
- **RoutePlannerBoardController**: Departure/arrival boards
- **RoutePlannerGisController**: GIS route information
- **RoutePlannerCustomerTripController**: Customer trip management

### Authentication
- JWT Bearer authentication with RSA key validation
- Multiple policy-based authorization (Board, Customer, Gis, Information, Location, Trip, GTFS)

### External Integrations
- **HAFAS API**: European public transit data provider
- **PostgreSQL**: Customer data, trips, favorite places
- **MongoDB**: Flexible document storage for various data types

## Configuration Files

### appsettings.json Structure
```json
{
  "ConnectionStrings": {
    "PostgreSQL": "...",
    "MongoDB": "..."
  },
  "HafasConfiguration": {
    "ApiUrl": "...",
    "ApiKey": "...",
    "SecretKey": "..."
  },
  "JwtConfiguration": {
    "PublicKey": "...",
    "Issuer": "...",
    "Audience": "..."
  },
  "GtfsFileConfiguration": {
    "BaseUrl": "...",
    "ApiKey": "..."
  }
}
```

## Database Schema

### PostgreSQL Tables
- **RPClient**: Client management and authentication
- **RPCustomerTrip**: Customer trip history
- **RPCustomerFavoritePlace**: User favorite locations

### MongoDB Collections
- Flexible document storage for various transit-related data

## Development Guidelines

### Code Style
- Follow C# naming conventions (PascalCase for public members, camelCase for private)
- Use async/await patterns for I/O operations
- Implement proper error handling with custom exceptions
- Use AutoMapper for DTO transformations

### Security Best Practices
- Never commit sensitive data (API keys, connection strings)
- Use environment variables for configuration in production
- Implement proper input validation on all API endpoints
- Follow OWASP security guidelines

### Testing Requirements
- Unit tests for business logic
- Integration tests for API endpoints
- Mock external service dependencies (HAFAS API)

## Deployment

### Environment Configuration
- Development: Local development environment
- Staging: AWS ECS staging environment
- Production: AWS ECS production environment

### CI/CD Pipeline
- GitHub Actions for automated builds and deployments
- Blue/Green deployment strategy on AWS ECS
- Container-based deployment with Docker

## Common Issues and Solutions

### Database Connection Issues
- Check PostgreSQL connection string format
- Verify MongoDB connection and authentication
- Ensure database migrations are applied

### HAFAS API Integration
- Validate API credentials and rate limits
- Handle HTTP request timeouts gracefully
- Implement proper error responses for API failures

### Authentication Problems
- Verify JWT token configuration
- Check RSA key pair generation and storage
- Ensure proper policy configuration

## Performance Considerations

- Implement caching for frequently accessed route data
- Use connection pooling for database operations
- Optimize HAFAS API calls with proper request batching
- Monitor memory usage for large route calculations

## Monitoring and Logging

- Structured logging with Serilog
- Health check endpoints for monitoring
- Performance metrics collection
- Error tracking and alerting

## Contributing

When making changes:
1. Create feature branch from main
2. Follow existing code patterns and architecture
3. Add comprehensive tests for new functionality
4. Update documentation as needed
5. Ensure all tests pass before creating PR