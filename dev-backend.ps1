# Runs the three backend services with hot reload (dotnet watch).
#
# dotnet does NOT read .env.local itself (only docker-compose does), so this
# script loads those secrets into the environment first, then starts each
# service under `dotnet watch` so code changes auto-rebuild/reload.
#
# Prereqs: Postgres running (e.g. `docker compose up -d postgres`).
# Ports come from each service's Properties/launchSettings.json:
#   auth 5175, cards 5241, photos 5257  (these match web/vite.config.ts dev proxy).
#
# Usage:  ./dev-backend.ps1     then in another terminal:  cd web; npm run dev

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot

# Load .env.local (KEY=VALUE per line) into this process's environment.
$envFile = Join-Path $root ".env.local"
if (Test-Path $envFile) {
  Get-Content $envFile | ForEach-Object {
    $line = $_.Trim()
    if ($line -and -not $line.StartsWith("#") -and $line.Contains("=")) {
      $idx = $line.IndexOf("=")
      $name = $line.Substring(0, $idx).Trim()
      $value = $line.Substring($idx + 1)
      Set-Item -Path "Env:$name" -Value $value
    }
  }
  Write-Host "Loaded secrets from .env.local" -ForegroundColor Green
} else {
  Write-Warning ".env.local not found - Jwt/Admin secrets will be missing"
}

# Start each service in its own window under dotnet watch.
# Child windows inherit the environment (incl. the secrets) set above.
$services = @(
  @{ name = "auth";   project = "services/Donors.Auth" },
  @{ name = "cards";  project = "services/Donors.Cards" },
  @{ name = "photos"; project = "services/Donors.Photos" },
  @{ name = "dictionaries"; project = "services/Donors.Dictionaries" }
)
foreach ($s in $services) {
  $proj = Join-Path $root $s.project
  Start-Process -FilePath "powershell" -ArgumentList @(
    "-NoExit", "-Command",
    "Set-Location '$root'; dotnet watch --project '$proj' run"
  )
  Write-Host "Started $($s.name) (dotnet watch)" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "All three services are launching with hot reload." -ForegroundColor Green
Write-Host "Frontend (separate terminal):  cd web; npm run dev" -ForegroundColor Yellow
