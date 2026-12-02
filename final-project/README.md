# Gym REST API (Final Project)

A REST API built with ASP.NET Core (.NET 10) following Clean Architecture principles, persisting data in PostgreSQL via Entity Framework Core, and covered by integration tests using Testcontainers.

## Theme & Domain Role Mapping

**Theme:** Gym

| Requirement Role            | Domain Entity / Value Object  | Description                                                               |
| --------------------------- | ----------------------------- | ------------------------------------------------------------------------- |
| **Main entity**             | `Exercise`                    | Core workout exercise with title, description, timestamps, and attributes |
| **Group entity**            | `MuscleGroup` (or `Category`) | Muscle group / category that exercises belong to                          |
| **Link entity**             | `ExerciseMuscleGroup`         | Many-to-many join entity between `Exercise` and `MuscleGroup`             |
| **Attachment entity**       | `ExerciseImage`               | Uploaded image/attachment belonging to an `Exercise`                      |
| **Attributes value object** | `ExerciseAttributes`          | Owned value object stored as a `jsonb` column                             |

## Tech Stack

- **Runtime:** .NET 10
- **Web:** ASP.NET Core Controllers
- **CQRS / Mediator:** MediatR
- **Validation:** FluentValidation
- **Functional Types:** LanguageExt.Core (`Option<T>`, `Either<L, R>`)
- **Persistence:** Entity Framework Core + PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`), code-first migrations
- **API Documentation:** OpenAPI / Swagger UI
- **Testing:** xUnit, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.PostgreSql`, FluentAssertions
