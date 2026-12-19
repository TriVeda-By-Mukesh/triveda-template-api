# Triveda Template — API (triveda-template-api)

Backend repository for **Triveda Template**, built with **.NET 8 Web API**, **Clean Architecture**, and **EF Core (PostgreSQL)**.
Frontend lives in the companion repo: `triveda-template-app`.

## Quick Start
```bash
cp .env.example .env
docker compose up --build
```
- API Swagger (dev): `http://localhost:8080/swagger`
- Keycloak Admin: `http://localhost:8081` (`admin` / `admin`)
- Seeded Demo User: `demo@example.com` / `Demo@12345`
- Health: `http://localhost:8080/health/live` & `/health/ready`

## EF Core Migrations
```bash
dotnet ef migrations add InitialCreate --project src/TrivedaTemplate.Infrastructure --startup-project src/TrivedaTemplate.Api
dotnet ef database update --project src/TrivedaTemplate.Infrastructure --startup-project src/TrivedaTemplate.Api
```

## Enabled Modules
- Auth: Keycloak 26 OIDC/OAuth2 + realm role mapping
- Jobs: Channel-based BackgroundService worker
- Logging: Serilog structured request logs

## Single-Image Deployment (DEV → PROD)
Build one immutable Docker image and promote it without rebuilding by changing runtime env vars (`ASPNETCORE_ENVIRONMENT=Development|Production`, `ConnectionStrings__DefaultConnection`, `Cors__AllowedOrigins__0`).

## Connecting the Separate Frontend Repo
Set `Cors__AllowedOrigins__0` to your deployed frontend URL (e.g. `https://triveda-template.pages.dev`).
