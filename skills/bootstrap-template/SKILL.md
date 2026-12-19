---
name: bootstrap-template
description: Initialize a new backend project from this template by asking for Branding Name (suggesting TriVeda) and Project Name before renaming files.
---

# Bootstrap New Backend Project

1. **Ask first — never skip:** Before editing or renaming any file, ask the user for:
   - **Branding / Umbrella Name** (suggest `TriVeda`, noting they can keep it or change it — like Alphabet is to Google/Gmail).
   - **Project Name** (the specific app/product name, e.g. `InvoiceFlow`).
2. **Confirm derived names:** Show `<Brand><Project>` (C# namespace / `.sln`), `<brand>-<project>-api` (repo name), and `<brand>_<project>_db` (database name).
3. **Run setup script:**
   - macOS/Linux/Git Bash: `./scripts/setup.sh "<ProjectName>" "<BrandName>"`
   - Windows PowerShell: `./scripts/setup.ps1 -BrandName "<BrandName>" -ProjectName "<ProjectName>"`
4. **Verify:** Run `dotnet build -c Release` and `dotnet test`.
