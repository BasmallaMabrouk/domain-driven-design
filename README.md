# Products Management API

A robust Products Management API built with .NET 8, Clean Architecture, CQRS, MediatR, and Domain Events.

## Architecture Overview

This project implements **Clean Architecture** with strict separation of concerns:

### Layers:
- **Domain** - Core business entities and domain events
- **Application** - Business logic, CQRS with MediatR, validation
- **Infrastructure** - Data access (Entity Framework Core), external services
- **API** - RESTful endpoints, dependency injection setup

### Key Architectural Decisions:
1. **CQRS Pattern** - Separate commands (write) and queries (read) using MediatR
2. **Domain Events** - Inter-aggregate communication without direct relationships
3. **No Direct Relationships** - Products and Categories are independent aggregates
4. **Fluent Validation** - Centralized validation using pipeline behaviors
5. **Repository Pattern** - Abstraction over data access

## Features

- Clean Architecture with 4-layer separation
- CQRS implementation using MediatR
- Domain Events for inter-aggregate communication
- Fluent Validation with pipeline behaviors
- Entity Framework Core with SQL Server
- RESTful API with proper HTTP conventions
- Swagger/OpenAPI documentation
- No direct foreign keys between aggregates

## Prerequisites

- .NET 8 SDK
- SQL Server Express (or LocalDB)
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/username/brace-products-management.git
cd brace-products-management
