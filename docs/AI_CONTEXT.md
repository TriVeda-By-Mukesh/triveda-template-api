# AI Context & Coding Patterns — Triveda Template API

Detailed reference for AI assistants and developers extending **triveda-template-api**.

## 1. How to Add a New Feature (Vertical Slice Recipe)
Follow this exact order for any new domain resource (example: `Project`):

1. **Domain (`src/TrivedaTemplate.Domain/Entities/Project.cs`)**
   - Create a `public sealed class` with `private set` properties.
   - Add a `private Project() { }` parameterless constructor for EF Core.
   - Enforce invariants in the public constructor and update methods (throw `ArgumentException` for invalid state).

2. **Application Abstraction (`src/TrivedaTemplate.Application/Abstractions/IAppDbContext.cs`)**
   - Add `DbSet<Project> Projects { get; }`.

3. **Application DTOs & Service (`src/TrivedaTemplate.Application/Projects/`)**
   - `ProjectDtos.cs`: `ProjectDto`, `CreateProjectRequest`, `UpdateProjectRequest` as `sealed record`.
   - `ProjectService.cs`: Use primary constructor injection (`IAppDbContext db, IBackgroundJobQueue jobQueue`).
   - Use `.AsNoTracking()` for reads, `.OrderByDescending(...)` before `Skip/Take`, and scope all rows by `ownerId`.

4. **Infrastructure (`src/TrivedaTemplate.Infrastructure/Persistence/AppDbContext.cs`)**
   - Add `public DbSet<Project> Projects => Set<Project>();`.
   - Configure table name (snake_case), string max lengths, required flags, and composite indexes inside `OnModelCreating`.
   - Run: `dotnet ef migrations add AddProjects -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api`.

5. **API Registration & Controller (`src/TrivedaTemplate.Api/`)**
   - Register `builder.Services.AddScoped<ProjectService>();` in `Program.cs`.
   - Create `Controllers/ProjectsController.cs` with `[ApiController]`, `[Authorize]`, and `[Route("api/v1/projects")]`.

6. **Tests (`tests/TrivedaTemplate.Tests/ProjectTests.cs`)**
   - Add xUnit tests covering constructor invariants, state transitions, and validation failures.

## 2. Authentication & Claims Convention
- Tokens are issued by **Keycloak 26** (`keycloak/realm-export.json`) and validated via OIDC JWKS in `Program.cs`.
- `KeycloakRoleClaimsTransformation` extracts `realm_access.roles` into `ClaimTypes.Role`, so `[Authorize(Roles = "Admin")]` works natively.
- Extract the current user ID from `ClaimTypes.NameIdentifier` or `sub`.
- When deploying to production, set `Keycloak__RequireHttpsMetadata=true` and point `Keycloak__Authority` at the HTTPS realm URL.

## 3. Coding Conventions
- **Primary constructors** on services, controllers, and infrastructure classes.
- **File-scoped namespaces** (`namespace TrivedaTemplate.Application.Items;`).
- **Route versioning:** Prefix all business endpoints with `api/v1/`.
- **Database naming:** snake_case table names (`work_items`) matching PostgreSQL conventions.
- **Health endpoints:** Keep `/health/live` (process up) and `/health/ready` (dependencies reachable) unauthenticated.

## 4. Background Jobs
- Use `IBackgroundJobQueue.EnqueueAsync` for slow side effects (emails, webhooks, exports) so HTTP requests stay fast.
- Keep handlers idempotent and handle transient exceptions cleanly inside `BackgroundJobWorker`.

## Single-Image Deployment (DEV → PROD)
- Build once and tag by commit SHA (e.g. `ghcr.io/<owner>/triveda-template-api:<sha>`).
- **DEV:** Run the image with `ASPNETCORE_ENVIRONMENT=Development` and dev connection/auth env vars.
- **PROD:** Promote the **exact same image** with `ASPNETCORE_ENVIRONMENT=Production` and prod env vars (no rebuild).

## Verification Checklist Before Finishing a Task
- `dotnet build TrivedaTemplate.sln -c Release` succeeds with zero errors.
- `dotnet test TrivedaTemplate.sln` passes.
- No hardcoded secrets or missing `CancellationToken` parameters.
- New entities have an EF Core configuration and migration.
