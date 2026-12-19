---
name: auth-and-rbac
description: Protect .NET 8 endpoints with authentication, role policies, and strict OwnerId query scoping.
---

# Auth & RBAC Rules

- Apply `[Authorize]` on controllers by default; only health checks stay anonymous.
- Extract current user identity from `ClaimTypes.NameIdentifier` or `sub`.
- Always filter reads and mutations by `OwnerId == CurrentUserId` so users cannot access another user's records (prevent IDOR).
- Keycloak realm roles are mapped via `KeycloakRoleClaimsTransformation`; use `[Authorize(Roles = "Admin")]` directly.
- Never log access tokens, passwords, or connection strings.
