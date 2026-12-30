---
description: Crevya project architecture, DDD, Error handling, Feature structure, and coding rules. Always follow these rules when generating or modifying code in this repository.
---

# Crevya — Coding & Architecture Rules

Follow these rules strictly whenever writing or modifying code in the **Crevya** solution.

---

## 1. Feature Folder Structure & DTO Placement (`Crevya.Application`)
- Organize features under `src/Crevya.Application/Features/<FeatureName>/` using:
  - `Commands/`
  - `Queries/`
  - `Dtos/`
  - `Events/` *(only when domain/application events are actually needed)*
- **Feature-specific DTOs (`Features/<Feature>/Dtos/`):**
  - Place a DTO inside a feature's `Dtos/` folder **only** if it is directly coupled to that feature's Commands or Queries.
- **Common / Shared DTOs (`Crevya.Domain`):**
  - Any general/shared DTO used across multiple features or generally in the system **must be placed in `Crevya.Domain`** (e.g., `Crevya.Domain/Common/Dtos/`) rather than duplicated across features.

---

## 2. Centralized Error Definitions (No Inline Error Strings)
- **Never** instantiate `new Error("Code", "Description", ...)` with inline strings inside Entities, Handlers, or Services.
- Define all errors as static, strongly-typed `Error` objects inside **`Crevya.Domain/Common/Errors/`** (e.g., `BrandErrors.cs`, `ChatSessionErrors.cs`, `ContentGenerationErrors.cs`, `AiErrors.cs`, `AuthErrors.cs`).
- Reference those centralized `Error` objects when returning `Result.Failure(...)` or `Result.Failure<T>(...)`.

Example:
```csharp
namespace Crevya.Domain.Common.Errors;

public static class BrandErrors
{
    public static readonly Error InvalidUserId =
        new("Brand.InvalidUserId", "User id cannot be empty.", ErrorType.Validation);

    public static readonly Error EmptyName =
        new("Brand.EmptyName", "Brand name cannot be empty.", ErrorType.Validation);
}
```

---

## 3. Domain-Driven Design (DDD) Rules (`Crevya.Domain`)
- **Private Constructors:** Every Domain Entity must have a `private` parameterless constructor (`private Entity() { }`) for EF Core and to prevent creating invalid instances directly.
- **Factory Methods:** Create entities through static factory methods (e.g., `Create(...)`) returning `Result<TEntity>` with domain validation using centralized `Error` objects.
- **Encapsulated State (No Public Setters):**
  - Entity properties must use `private set;` (controlled mutation only through explicit domain methods).
- **Immutable Collections (Lists):**
  - Never expose mutable `List<T>` or `ICollection<T>` publicly on Domain Entities.
  - Always use a private backing field and expose a read-only view:
    ```csharp
    private readonly List<ContentGeneration> _generations = [];
    public IReadOnlyCollection<ContentGeneration> Generations => _generations.AsReadOnly();
    ```

---

## 4. Strict YAGNI — Do Not Add Unused Methods (Always Ask First)
- **Never** add speculative methods, extra helper methods, or unused domain behavior methods to Entities, Services, or Interfaces.
- Only implement methods that are **actively used** by the current task or explicitly requested.
- **Always ask the user before adding any additional method** that was not explicitly agreed upon.

---

## 5. Avoid Long Parameter Lists (Parameter Object Pattern)
- Never pass long lists of loosely grouped primitive/enum parameters into factory methods, constructors, or service methods.
- Group cohesive parameters into immutable `public sealed record` Parameter Objects (placed in `Crevya.Domain/Common/Dtos/` when shared or used by Domain entities).

Example:
```csharp
public sealed record GenerationOptions(
    ContentType ContentType,
    SocialPlatform Platform,
    ContentLength ContentLength,
    ToneOfVoice ToneOfVoice,
    ContentLanguage ContentLanguage);

public sealed record AiTelemetry(
    string ProviderUsed,
    string ModelUsed,
    int ResponseTimeMs);

public static Result<ContentGeneration> Create(
    Guid chatSessionId,
    Guid batchId,
    GenerationOptions options,
    string userPrompt,
    string generatedText,
    AiTelemetry telemetry,
    string? inputImageUrl = null,
    string? suggestedImagePrompt = null,
    Guid? parentGenerationId = null,
    RefinementAction? refinementAction = null)
```

---

## 6. Clean Architecture & Service Boundaries
- **No Redundant CRUD Services:** Use `MediatR` Commands and Queries in `Crevya.Application/Features/` interacting directly with `IApplicationDbContext` and technical/pattern interfaces. Do not wrap CRUD features in extra `IBrandService` / `IChatSessionService` layers.
- **Technical / Pattern Interfaces Only (`Crevya.Application/Common/Interfaces/`):**
  - Keep interfaces focused on infrastructure & design patterns: `IApplicationDbContext`, `IIdentityService`, `IJwtService`, `IHashService`, `ICurrentUserService`, `IFileService`, `IContentTypeStrategy`, `IPromptBuilder`, `IAiContentProvider`, `IAiProviderOrchestrator`, `IAiImageProvider`.
- **Framework-Free Application Layer:** Do not introduce ASP.NET Core types (like `IFormFile`) into `Crevya.Application`; pass `Stream`, `FileName`, and `ContentType` instead.
