# ElectroParts

## Overview

ElectroParts is an ASP.NET Core MVC web application for browsing and managing a catalog of electronic devices, spare parts, and manufacturers.

The application uses Entity Framework Core and Microsoft SQL Server for data persistence. ASP.NET Core Identity provides user authentication, role-based authorization, and account management.

**Project status:** This is an intermediate development version. Further improvements and testing are planned before the final submission for the Retake Exam on December 18, 2026.

## Technologies

- C# and ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- Microsoft SQL Server LocalDB
- ASP.NET Core Identity
- Razor Views and Tag Helpers
- Bootstrap
- Dependency Injection
- LINQ and asynchronous database operations

## Prerequisites

- Visual Studio 2022 with ASP.NET and web development tools
- .NET 8 SDK
- SQL Server LocalDB
- Required NuGet packages

## Database Setup

The application uses Microsoft SQL Server LocalDB for local development.

The active connection string is named `ElectroPartsDbContext` and is configured in `appsettings.json`.

Example configuration:

```json
{
  "ConnectionStrings": {
    "ElectroPartsDbContext": "Server=(localdb)\\mssqllocaldb;Database=ElectroPartsDbContext;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

The application uses Windows authentication.

To initialize the database:

1. Open the solution in Visual Studio.
2. Set `ElectroParts` as the startup project.
3. Open **Tools → NuGet Package Manager → Package Manager Console**.
4. Set **Default project** to `ElectroParts.Data`.
5. Run:

   ```powershell
   Update-Database
   ```

This applies the existing Entity Framework Core migrations and creates or updates the database schema.

The application also initializes the required Identity roles when necessary.

For another environment, configure the appropriate connection string in the relevant application settings file.

## Running the Application

1. Open the solution in Visual Studio.
2. Restore the NuGet packages.
3. Configure the database connection string.
4. Apply the existing migrations.
5. Set `ElectroParts` as the startup project.
6. Run the application.

## Main Features

### Catalog Management

- Browse electronic devices and their details.
- Browse electronic parts and their details.
- Browse manufacturers.
- Create and edit catalog entries as an authenticated user.
- Associate parts with devices and manage these relationships.
- Search and filter devices by name, model, and device type.
- Search and filter parts by name, short description, and part type.
- Paginate device and part listings.

### Authentication and Authorization

- User registration, login, and logout through ASP.NET Core Identity.
- Role-based authorization with `User` and `Administrator` roles.
- The first registered user is assigned the Administrator role; subsequent users receive the User role.
- Restricted access to administrative functionality.

### Administration

- Administrative dashboard with application statistics.
- User listing with pagination.
- User role management.
- Protection against administrators removing their own privileges and demoting the last administrator.

### Validation and Error Handling

- Client-side and server-side validation.
- Service-layer business-rule validation.
- Structured service responses.
- Custom error pages for common HTTP status codes.
- Exception logging through `ILogger`.

## Architecture and Project Structure

The solution is organized into the following projects:

- **ElectroParts** — ASP.NET Core MVC presentation layer, including controllers, Razor views, Areas, middleware, and application configuration.
- **ElectroParts.Common** — shared constants and common definitions.
- **ElectroParts.Data** — Entity Framework Core database context, repositories, repository contracts, configurations, and migrations.
- **ElectroParts.Data.Models** — database entity models.
- **ElectroParts.Services.Core** — business logic, service implementations, service contracts, validation utilities, and common service functionality.
- **ElectroParts.Services.Core.Data** — service request and response DTOs.
- **ElectroParts.Web.ViewModels** — ViewModels used by the MVC presentation layer.

The application follows a layered architecture that separates presentation, business logic, and data access.

Controllers communicate with the service layer through service contracts. Services use repositories to access and manipulate application data. Request and response DTOs define the service boundaries, while ViewModels transfer data between controllers and Razor views without exposing database entities directly to the presentation layer.

The solution also uses dependency injection to manage application services and repositories.

Some projects are grouped into Visual Studio Solution Folders. These folders are organizational and do not necessarily represent physical directories on disk.

## Database Models

The application currently includes the following main entities:

- Device
- DeviceType
- DevicePart
- Part
- PartType
- Manufacturer

Entity relationships and database constraints are configured through Entity Framework Core.

## Security

- ASP.NET Core Identity handles authentication.
- Role-based authorization protects administrative functionality.
- Authorized operations are restricted according to user roles.
- Razor forms use anti-forgery protection for state-changing requests.
- Entity Framework Core parameterizes LINQ queries.
- Razor provides automatic HTML encoding for ordinary displayed values.
- Validation is performed on both client and server sides.

## Notes

This README describes an intermediate development version of ElectroParts.

The application is still under development. Additional improvements and unit testing are planned before the final submission.

The default database configuration is intended for local development. Before deploying to another environment, configure an appropriate database connection string and review the authentication and security settings.