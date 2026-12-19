---
name: ef-core-migration
description: Create, verify, rollback, and script Entity Framework Core 8 migrations safely.
---

# EF Core Migration Workflow

- **Create:** `dotnet ef migrations add <PascalCaseName> -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api`
- **Apply locally:** `dotnet ef database update -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api`
- **Inspect generated SQL:** `dotnet ef migrations script --idempotent -p src/TrivedaTemplate.Infrastructure -s src/TrivedaTemplate.Api -o migrate.sql`
- **Rules:** Never edit a migration that has already been pushed to `main`. Always review indexes and nullable defaults before committing.
