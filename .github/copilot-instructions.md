# GitHub Copilot Instructions

Follow `AGENTS.md` and `docs/AI_CONTEXT.md` as the primary source of truth for **triveda-template-api**.

## Template Setup Rule
- `TriVeda` is the umbrella branding name (like Alphabet for Google), NOT the project name.
- When initializing a new project from this template, ALWAYS ask for both **Branding Name** (suggest `TriVeda`, invite changing it) and **Project Name** before modifying files.

- Two environments only: DEV and PROD. Single Docker image promoted via runtime env vars (`ASPNETCORE_ENVIRONMENT`).
- Use .NET 8 Clean Architecture: Domain <- Application <- Infrastructure, Api -> Application/Infrastructure.
- Use primary constructors, file-scoped namespaces, immutable `sealed record` DTOs, and `CancellationToken`.
- Always use `.AsNoTracking()` for read queries and scope every query by the authenticated user's `OwnerId`.
- Never place EF Core queries directly inside controllers or commit secrets to `appsettings.json`.
