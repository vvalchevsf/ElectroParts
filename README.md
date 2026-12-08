# ElectroParts

## Overview

ElectroParts is an ASP.NET Core MVC web application for browsing and managing a catalog of electronic devices, spare parts, and manufacturers.

The application uses Entity Framework Core and Microsoft SQL Server for data persistence. ASP.NET Core Identity provides user authentication and access control.

**Project status:** This is an intermediate development version and not the final submission. Further development and improvements are planned for the **Retake Exam on December 18, 2026**.

## Technologies

- C# and ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- Microsoft SQL Server LocalDB
- ASP.NET Core Identity
- Razor Views
- Bootstrap
- Dependency Injection
- LINQ and asynchronous database operations

## Prerequisites

- Visual Studio 2022 with ASP.NET and web development tools
- .NET 8 SDK
- SQL Server LocalDB
- The required NuGet packages restored

## Database Setup

The application uses SQL Server LocalDB for local development.

The connection string is configured in `appsettings.json`. Make sure its name matches the connection string requested in `Program.cs`.

The default configuration uses Windows authentication.

1. Open the solution in Visual Studio.
2. Ensure that `ElectroParts` is selected as the startup project.
3. Open **Tools → NuGet Package Manager → Package Manager Console**.
4. Set **Default project** to `ElectroParts.Data`.
5. Run the following command to apply the existing migrations:

   ```powershell
   Update-Database
   ```

The migrations initialize the database, create the application and Identity tables, and apply the configured seed data.

For a different environment, update the connection string in the application configuration as needed.

## Running the Application

1. Open the solution in Visual Studio.
2. Restore the NuGet packages.
3. Configure the database and apply the migrations as described above.
4. Set `ElectroParts` as the startup project.
5. Run the application using Visual Studio.

## Main Features

- Browse electronic devices and their details.
- Browse electronic parts and their details.
- Browse manufacturers.
- Manage devices and parts through the application interface.
- Add and edit catalog entries as an authenticated user.
- Associate parts with devices and manage these relationships.
- Validate submitted data on both the client and server sides.
- Use service-layer validation and structured service responses.
- Handle application errors through custom error pages.
- Restrict selected pages and actions to authenticated users.

## Architecture and Project Structure

The solution is organized into the following projects:

- **ElectroParts** — ASP.NET Core MVC web application, including controllers, Razor views, middleware, and application configuration.
- **ElectroParts.Common** — shared constants and common definitions.
- **ElectroParts.Data** — Entity Framework Core database context, repositories, repository contracts, and migrations.
- **ElectroParts.Data.Models** — database entity models.
- **ElectroParts.Services.Core** — application services, service contracts, request and response DTOs, validation utilities, and common service functionality.
- **ElectroParts.Web.ViewModels** — ViewModels used by the MVC presentation layer.

The application follows a layered structure that separates the presentation layer, business logic, and data access.

Controllers communicate with the service layer through service contracts. Services use repositories to access and manipulate application data. ViewModels are used to transfer data between controllers and Razor views without exposing database entities directly to the presentation layer.

The solution groups some projects into Solution Folders in Visual Studio. These Solution Folders are organizational and do not necessarily represent physical directories on disk.

## Error Handling and Validation

- DataAnnotations are used for model validation.
- Validation is performed on both the client and server sides.
- Services perform additional business-rule validation.
- Unexpected exceptions are logged through `ILogger`.
- Global exception handling and status-code handling provide custom error pages for common HTTP errors.

## Notes

This README describes an intermediate development version of ElectroParts.

The application is still under development. Additional functionality, architectural improvements, security features, and testing will be addressed before the final version.

The completed version is planned for the **Retake Exam on December 18, 2026**.

The default database configuration is intended for local development. Before deploying to another environment, configure an appropriate database connection string and review the authentication and security settings.