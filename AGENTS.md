# AGENTS.md — Triveda Template Backend (triveda-template-api)

Read this file first before generating, editing, or refactoring any code in this repository.

## Mandatory First Action When Setting Up From Template
`TriVeda` is the **umbrella branding/organization name** (like Alphabet is to Google/Gmail) — it is **NOT** the individual project name.
Whenever a user asks you to load, initialize, or create a new project from this template, **ALWAYS ask for both before renaming or scaffolding any files**:
1. **Branding / Umbrella Name** — suggest `TriVeda` as the default, and explicitly ask if they want to keep or change it.
2. **Project Name** — the specific product name under that brand (e.g., `InvoiceFlow`, `TaskPulse`).

Once confirmed, follow `skills/bootstrap-template/SKILL.md` and run `scripts/setup.sh` (or `scripts/setup.ps1`).

## Stack
- **.NET 8** Web API with **Clean Architecture** (4 projects)
- **Entity Framework Core 8** (PostgreSQL / Npgsql)
- **Auth:** Keycloak 26 OIDC/OAuth2 JWT Bearer (realm roles mapped via `KeycloakRoleClaimsTransformation`)
- **Optional modules enabled:** Channel-based BackgroundService worker, Serilog structured logging
- **Tests:** xUnit in `tests/TrivedaTemplate.Tests/`

## Folder Structure
```
.
├── TrivedaTemplate.sln
├── Directory.Build.props       # Shared net8.0, Nullable, ImplicitUsings
├── docker-compose.yml          # DB + Keycloak + API
├── Dockerfile                  # Multi-stage ASP.NET Core 8 runtime image
├── scripts/
│   ├── setup.sh                # Rename template & bootstrap .env (Bash)
│   └── setup.ps1               # Rename template & bootstrap .env (PowerShell)
├── docs/
│   └── AI_CONTEXT.md           # Deep guide: vertical slices, EF rules, auth
├── src/
│   ├── TrivedaTemplate.Domain/           # Entities, enums, domain invariants (NO NuGet deps)
│   ├── TrivedaTemplate.Application/      # Services, DTO records, interfaces (IAppDbContext)
│   ├── TrivedaTemplate.Infrastructure/   # EF Core DbContext, migrations, Jobs
│   └── TrivedaTemplate.Api/              # Controllers, Program.cs, Auth, health checks
└── tests/
    └── TrivedaTemplate.Tests/            # xUnit unit tests (Domain & Application)
```

## Hard Architectural Rules (DO NOT VIOLATE)
1. **Two environments only (`DEV` and `PROD`):** Use `appsettings.Development.json` and `appsettings.Production.json`. Do NOT add Staging/QA configs unless explicitly requested.
2. **Single-image deployment:** Build ONE immutable Docker image and promote it from `DEV` → `PROD` using runtime env vars only (`ASPNETCORE_ENVIRONMENT=Development|Production`, `ConnectionStrings__DefaultConnection`, etc.). Never bake env-specific URLs or secrets into the image.
3. **Dependency direction:** `Api -> Application -> Domain`, `Infrastructure -> Application`. Never reference `Infrastructure` or `Api` from `Domain` or `Application`.
4. **Thin controllers:** Controllers only read claims, bind DTOs, call a service in `Application`, and return `ActionResult<T>`. No EF Core queries inside controllers.
5. **Immutable DTOs:** Use `public sealed record` for all request/response contracts. Never expose EF Core entity classes directly from API endpoints.
6. **Read performance:** Always use `.AsNoTracking()` for GET/list queries, project with `.Select(...)`, and enforce max `pageSize` (<= 50).
7. **Cancellation tokens:** Pass `CancellationToken ct` through every async controller action, service method, and EF query.
8. **Secrets:** Never commit secrets into `appsettings.json`. Use double-underscore env vars (e.g. `ConnectionStrings__DefaultConnection`).
9. **Auth ownership:** Always scope queries/mutations by the authenticated user's `OwnerId` claim. Do NOT add local password/user tables—Keycloak owns user identity.

## Common Commands
- Build: `dotnet build TrivedaTemplate.sln -c Release`
- Test: `dotnet test TrivedaTemplate.sln`
- Add EF migration: `dotnet ef migrations add <Name> -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api`
- Apply migration: `dotnet ef database update -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api`
- Run stack: `docker compose up --build`

## Companion Repo
Frontend lives separately in `triveda-template-app`. Update `Cors__AllowedOrigins__0` whenever the frontend origin changes.
