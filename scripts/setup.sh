#!/usr/bin/env bash
set -euo pipefail

# Quick bootstrap script to create a new backend repo from triveda-template-api.
# Always prompts for BOTH:
#   1. Branding / Umbrella Name (suggests "TriVeda", press Enter to keep or change)
#   2. Project Name (e.g. InvoiceFlow, TaskPulse)
#
# Usage:
#   ./scripts/setup.sh
#   ./scripts/setup.sh "InvoiceFlow" "TriVeda"

INPUT_PROJECT="${1:-}"
INPUT_BRAND="${2:-}"

if [ -z "$INPUT_BRAND" ]; then
  read -r -p "Branding / umbrella name [TriVeda] (press Enter to keep or type a new one): " INPUT_BRAND
  INPUT_BRAND="${INPUT_BRAND:-TriVeda}"
fi

if [ -z "$INPUT_PROJECT" ]; then
  read -r -p "Project name under $INPUT_BRAND (e.g. InvoiceFlow): " INPUT_PROJECT
fi

if [ -z "$INPUT_PROJECT" ]; then
  echo "Error: Project name cannot be empty."
  exit 1
fi

BRAND_NS="$(echo "$INPUT_BRAND" | sed -E 's/[^a-zA-Z0-9]+/ /g' | awk '{for(i=1;i<=NF;i++){$i=toupper(substr($i,1,1)) substr($i,2)}}1' | tr -d ' ')"
BRAND_SLUG="$(echo "$INPUT_BRAND" | sed -E 's/([a-z0-9])([A-Z])/\1-\2/g; s/[^a-zA-Z0-9]+/-/g' | tr '[:upper:]' '[:lower:]' | sed -E 's/^-+|-+$//g')"

PROJ_NS="$(echo "$INPUT_PROJECT" | sed -E 's/[^a-zA-Z0-9]+/ /g' | awk '{for(i=1;i<=NF;i++){$i=toupper(substr($i,1,1)) substr($i,2)}}1' | tr -d ' ')"
PROJ_SLUG="$(echo "$INPUT_PROJECT" | sed -E 's/([a-z0-9])([A-Z])/\1-\2/g; s/[^a-zA-Z0-9]+/-/g' | tr '[:upper:]' '[:lower:]' | sed -E 's/^-+|-+$//g')"

NEW_NS="${BRAND_NS}${PROJ_NS}"
NEW_SLUG="${BRAND_SLUG}-${PROJ_SLUG}"
NEW_DB="$(echo "$NEW_SLUG" | tr '-' '_')_db"

echo ""
echo "Bootstrapping backend repository:"
echo "  Brand     : TriVeda -> $INPUT_BRAND"
echo "  Project   : $INPUT_PROJECT"
echo "  Namespace : TrivedaTemplate -> $NEW_NS"
echo "  Slug/Repo : triveda-template -> $NEW_SLUG"
echo "  Database  : triveda_template_db -> $NEW_DB"
echo ""

# 1. Replace text tokens across source, config, and docs
find . -type f \
  ! -path './.git/*' \
  ! -path '*/bin/*' \
  ! -path '*/obj/*' \
  ! -path './scripts/setup.sh' \
  ! -path './scripts/setup.ps1' \
  -print0 | while IFS= read -r -d '' file; do
  if grep -qE "TrivedaTemplate|triveda-template|triveda_template_db" "$file" 2>/dev/null; then
    sed -i.bak \
      -e "s/TrivedaTemplate/$NEW_NS/g" \
      -e "s/triveda_template_db/$NEW_DB/g" \
      -e "s/triveda-template/$NEW_SLUG/g" \
      "$file"
    rm -f "$file.bak"
  fi
done

# 2. Rename .sln, .csproj files, and project directories (deepest first)
find . -depth -name "*TrivedaTemplate*" ! -path './.git/*' | while IFS= read -r path; do
  dir="$(dirname "$path")"
  base="$(basename "$path")"
  newbase="${base//TrivedaTemplate/$NEW_NS}"
  if [ "$base" != "$newbase" ]; then
    mv "$path" "$dir/$newbase"
  fi
done

# 3. Create .env from .env.example if missing
if [ ! -f .env ] && [ -f .env.example ]; then
  cp .env.example .env
  echo "Created .env from .env.example"
fi

# 4. Restore .NET dependencies when SDK is installed locally
if command -v dotnet >/dev/null 2>&1; then
  echo "Restoring .NET packages..."
  dotnet restore "$NEW_NS.sln"
fi

echo ""
echo "Done! Next steps:"
echo "  1. Review .env (POSTGRES_PASSWORD, KEYCLOAK_ADMIN_PASSWORD)"
echo "  2. Start services: docker compose up --build"
echo "  3. Create initial migration:"
echo "     dotnet ef migrations add InitialCreate -p src/$NEW_NS.Infrastructure -s src/$NEW_NS.Api"
echo "  4. Push to a new GitHub repo named $NEW_SLUG-api"
