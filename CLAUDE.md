# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Development Commands

### Build and Run
- **Build Solution**: `dotnet build "Core System.sln"`
- **Run API**: `dotnet run --project CoreSystem.API`
- **Run with specific configuration**: `dotnet run --project CoreSystem.API --configuration Development`

### Testing
- **Run all tests**: `dotnet test "Core System.sln"`
- **Run tests with coverage**: `dotnet test "Core System.sln" --collect:"XPlat Code Coverage"`

### Database Operations
- **Update database**: `dotnet ef database update --project CoreSystem.DAL --startup-project CoreSystem.API`
- **Add migration**: `dotnet ef migrations add <MigrationName> --project CoreSystem.DAL --startup-project CoreSystem.API`
- **Remove last migration**: `dotnet ef migrations remove --project CoreSystem.DAL --startup-project CoreSystem.API`

## Architecture Overview

This is a .NET 9 multi-layered e-commerce/marketplace integration system with the following structure:

### Core Projects
- **CoreSystem.API**: Main Web API project with controllers and Program.cs configuration
- **CoreSystem.BL**: Business Logic layer containing services, repositories, and AutoMapper profiles
- **CoreSystem.DAL**: Data Access Layer with Entity Framework models and DbContext
- **CoreSystem.Shared**: Shared DTOs, enums, extensions, and configuration classes
- **CoreSystem.Identity**: Identity management with custom Users model and JWT authentication

### Key Integrations
- **Odoo ERP**: Primary ERP system integration via JSON-RPC (localhost:8083)
- **Shopify**: E-commerce platform integration
- **Kaufland**: German marketplace integration
- **Otto**: German marketplace integration
- **eBay**: Marketplace integration (configured but not fully implemented)

### Technology Stack
- **.NET 9** with nullable reference types enabled
- **PostgreSQL** database with Entity Framework Core
- **JWT Bearer Authentication** with ASP.NET Core Identity
- **AutoMapper** for object mapping
- **Swagger/OpenAPI** for API documentation (available at root in development)
- **Dapper** for performance-critical database operations
- **Newtonsoft.Json** for JSON serialization

### Business Domain
The system manages:
- **Products**: Catalog management with attributes, descriptions, images, and stock
- **Orders**: Multi-marketplace order processing and fulfillment
- **Customers**: Customer data across different sales channels
- **Marketplaces**: Configuration and mapping for various sales platforms
- **Suppliers**: Supplier management and invoicing
- **Categories**: Product categorization with marketplace-specific mappings

### Key Service Patterns
- Repository pattern for data access
- Service layer for business logic
- AutoMapper profiles for DTO transformations
- HttpClient factory pattern for external API integrations
- Hosted services for background processing (e.g., OdooImportScheduler)

### Configuration Notes
- Database connection string configured in appsettings.json as "DefaultConnection"
- JWT settings require Jwt:Key, Jwt:Issuer, and Jwt:Audience in configuration
- Odoo connection hardcoded to localhost:8083/db_test3 with admin/admin credentials
- Swagger UI serves at root (/) in development environment

### Important Conventions
- All controllers inherit standard API controller patterns
- DTOs follow consistent naming with DTO suffix
- Services are scoped and injected via constructor
- Repository pattern used for all database operations
- AutoMapper handles entity-to-DTO transformations

### Api References
[Otto Api Documentation](https://api.otto.market/docs/api-docs)