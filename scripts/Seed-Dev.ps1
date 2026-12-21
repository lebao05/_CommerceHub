$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    & dotnet run --project scripts/DevSeeder/DevSeeder.csproj -- --development
    if ($LASTEXITCODE -ne 0) { throw 'Development seeding failed. Check PostgreSQL and service migrations.' }
} finally {
    Pop-Location
}
