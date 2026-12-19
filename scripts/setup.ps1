<#
.SYNOPSIS
  Quick bootstrap script to create a new backend repo from triveda-template-api.
  Always prompts for both Branding Name (defaulting to "TriVeda") and Project Name.
.EXAMPLE
  .\scripts\setup.ps1 -BrandName "TriVeda" -ProjectName "InvoiceFlow"
#>
param(
  [string]$ProjectName,
  [string]$BrandName
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($BrandName)) {
  $brandInput = Read-Host "Branding / umbrella name [TriVeda] (press Enter to keep or type a new one)"
  $BrandName = if ([string]::IsNullOrWhiteSpace($brandInput)) { "TriVeda" } else { $brandInput.Trim() }
}

if ([string]::IsNullOrWhiteSpace($ProjectName)) {
  $ProjectName = Read-Host "Project name under $BrandName (e.g. InvoiceFlow)"
}
if ([string]::IsNullOrWhiteSpace($ProjectName)) {
  throw "Project name cannot be empty."
}

$bWords = ($BrandName -replace '[^a-zA-Z0-9]+', ' ').Trim().Split(' ', [System.StringSplitOptions]::RemoveEmptyEntries)
$pWords = ($ProjectName -replace '[^a-zA-Z0-9]+', ' ').Trim().Split(' ', [System.StringSplitOptions]::RemoveEmptyEntries)
$brandNs = ($bWords | ForEach-Object { $_.Substring(0,1).ToUpper() + $_.Substring(1) }) -join ''
$brandSlug = ($bWords | ForEach-Object { $_.ToLower() }) -join '-'
$projNs = ($pWords | ForEach-Object { $_.Substring(0,1).ToUpper() + $_.Substring(1) }) -join ''
$projSlug = ($pWords | ForEach-Object { $_.ToLower() }) -join '-'

$newNs = "$brandNs$projNs"
$newSlug = "$brandSlug-$projSlug"
$newDb = ($newSlug -replace '-', '_') + '_db'

Write-Host ""
Write-Host "Bootstrapping backend repository:" -ForegroundColor Cyan
Write-Host "  Brand     : TriVeda -> $BrandName"
Write-Host "  Project   : $ProjectName"
Write-Host "  Namespace : TrivedaTemplate -> $newNs"
Write-Host "  Slug/Repo : triveda-template -> $newSlug"
Write-Host "  Database  : triveda_template_db -> $newDb"
Write-Host ""

# 1. Replace text tokens across repo files
$files = Get-ChildItem -Recurse -File | Where-Object {
  $_.FullName -notmatch '(\\.git\\|\\bin\\|\\obj\\|setup\.sh$|setup\.ps1$)'
}
foreach ($file in $files) {
  $content = Get-Content -Path $file.FullName -Raw
  if ($null -ne $content -and ($content -match "TrivedaTemplate|triveda-template|triveda_template_db")) {
    $updated = $content.Replace("TrivedaTemplate", $newNs).Replace("triveda_template_db", $newDb).Replace("triveda-template", $newSlug)
    Set-Content -Path $file.FullName -Value $updated -NoNewline
  }
}

# 2. Rename .sln, .csproj, and project folders deepest-first
$items = Get-ChildItem -Recurse | Where-Object {
  $_.Name -like "*TrivedaTemplate*" -and $_.FullName -notmatch '\\.git\\'
} | Sort-Object { $_.FullName.Length } -Descending

foreach ($item in $items) {
  $newName = $item.Name.Replace("TrivedaTemplate", $newNs)
  if ($newName -ne $item.Name) {
    Rename-Item -Path $item.FullName -NewName $newName
  }
}

# 3. Create .env from .env.example if missing
if (-not (Test-Path ".env") -and (Test-Path ".env.example")) {
  Copy-Item ".env.example" ".env"
  Write-Host "Created .env from .env.example" -ForegroundColor Green
}

# 4. Restore .NET solution if SDK is installed
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
  Write-Host "Restoring .NET packages..." -ForegroundColor Cyan
  dotnet restore "$newNs.sln"
}

Write-Host ""
Write-Host "Done! Next steps:" -ForegroundColor Green
Write-Host "  1. Run stack: docker compose up --build"
Write-Host "  2. Migration: dotnet ef migrations add InitialCreate -p src/$newNs.Infrastructure -s src/$newNs.Api"
Write-Host "  3. Push to a new GitHub repo named $newSlug-api"
