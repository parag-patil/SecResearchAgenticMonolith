# SecResearch Agentic Monolith - Project Standards

## Project Overview
A modern .NET monolith designed for SEC Edgar financial report research using Agentic AI. The goal is to combine high-performance data processing with autonomous AI reasoning.

## Tech Stack
- **Runtime:** .NET 8 or 9
- **Frontend:** Blazor (WebAssembly/Auto mode)
- **Backend:** ASP.NET Core Minimal APIs
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **AI Orchestration:** Microsoft Semantic Kernel
- **PDF Processing:** `PdfPig` or `iText7`
- **Background Processing:** .NET `BackgroundService` or `Hangfire`
- **Resilience:** `Polly` (for SEC API rate limiting)

## Architecture: Clean Architecture
The solution is organized into the following layers to ensure high cohesion and low coupling:

1.  **Domain:** Pure C# logic. Contains Entities (Company, Filing, Report), Value Objects, Domain Exceptions, and Domain-driven logic. No dependencies on other layers.
2.  **Application:** Use cases and orchestration. Contains Interfaces (`IEdgarClient`, `IFileParser`, `IRepository`), DTOs, and Application services. Depends only on **Domain**.
3.  **Infrastructure:** Technical implementations. Contains `EdgarClient`, `PostgresRepository`, `PdfService`, and external integrations. Depends on **Application** and **Domain**.
4.  **API:** The entry point for the system. Minimal APIs that expose endpoints for the UI. Depends on **Application** and **Infrastructure**.
5.  **Presentation (Blazor):** The user interface. Depends on **API** (via HTTP) or directly on **Application** if using a unified monolith approach.

## Coding Standards

### C# Modern Features
To keep the codebase modern and expressive, we strictly use:
- **File-scoped namespaces** (e.g., `namespace MyProject;`)
- **Primary Constructors** for dependency injection.
- **Required members** for DTOs and data models.
- **Collection expressions** (e.g., `[1, 2, 3]`).
- **Records** for immutable data structures and DTOs.

### General Principles
- **Minimalist Comments:** Only write comments when the *why* is non-obvious. Avoid describing the *what*.
- **Error Handling:** Validate at system boundaries. Use domain-specific exceptions for business logic failures.
- **Naming:** Use clear, intention-revealing identifiers.

## Design Patterns
- **Repository Pattern:** All database interactions must go through repositories defined in the Application layer and implemented in Infrastructure.
- **Dependency Injection:** Use the built-in .NET DI container. Prefer constructor injection.
- **Agentic Reasoning Loop:** Implement AI logic using Semantic Kernel "Tools/Plugins" to enable autonomous decision-making.

## Development Workflow
- **Testing:** Use xUnit for unit and integration tests.
- **Database Migrations:** Use EF Core Migrations for all schema changes.
- **Git:** Create new commits for every logical change. Follow the project's commit style.
