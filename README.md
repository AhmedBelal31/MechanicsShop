# MechanicsShop

A .NET Web API & Blazor Client for managing an auto repair shop (customers, vehicles, work orders, repair tasks, parts, employees, and invoicing), built following **Clean Architecture** principles.

## Architecture

The solution is structured into the following layers:

- **`MechanicsShop.Domain`** – Core entities, value objects, constants, and domain logic.
- **`MechanicsShop.Application`** – Use cases, application interfaces, and business workflows.
- **`MechanicsShop.Infrastructure`** – Data persistence, external services, and technical implementations.
- **`MechanicsShop.Contracts`** – Shared DTOs and API request/response contracts.
- **`MechanicsShop.Api`** – ASP.NET Core Web API entry point.
- **`MechanicsShop.Client`** – Blazor WebAssembly client application.

## Getting Started

```bash
dotnet restore
dotnet build
dotnet run --project src/MechanicsShop.Api
```
