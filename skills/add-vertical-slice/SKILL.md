---
name: add-vertical-slice
description: Add a new domain entity, DTO records, Application service, EF Core mapping, REST controller, and xUnit tests.
---

# Add Vertical Slice (TrivedaTemplate)

1. **Domain:** Create `src/TrivedaTemplate.Domain/Entities/<Entity>.cs` with `private set` properties, a `private` EF Core constructor, and invariant checks.
2. **Application:** Add `DbSet<Entity>` to `IAppDbContext.cs`, immutable `sealed record` DTOs in `<Plural>/<Entity>Dtos.cs`, and a service using primary constructor injection + `.AsNoTracking()` reads + `CancellationToken`.
3. **Infrastructure:** Register `DbSet<Entity>` and fluent configuration (snake_case table, max lengths, indexes) in `AppDbContext.cs`.
4. **API:** Register the service in `Program.cs` and add a thin `[Authorize]` controller under `api/v1/<plural>` scoped by the authenticated user's `OwnerId`.
5. **Tests:** Add xUnit tests in `tests/TrivedaTemplate.Tests/` covering invariants and updates.
6. **Verify:** Run `dotnet build -c Release` and `dotnet test`.
