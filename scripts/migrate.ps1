param(
    [Parameter(Mandatory = $true)][string]$ConnectionString,
    [ValidateSet('All', 'Catalog', 'Reservations', 'Ordering')][string]$Module = 'All',
    [switch]$Seed
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

# Factories and the seeder read this variable (same name ASP.NET Core maps to DefaultConnection).
$env:ConnectionStrings__DefaultConnection = $ConnectionString

$api = Join-Path $root 'src\Api\TicketFlow.Api.csproj'

$modules = @(
    @{ Name = 'Catalog';      Context = 'CatalogDbContext';      Project = 'src\Catalog\TicketFlow.Catalog.Infrastructure' },
    @{ Name = 'Reservations'; Context = 'ReservationsDbContext'; Project = 'src\Reservations\TicketFlow.Reservations.Infrastructure' },
    @{ Name = 'Ordering';     Context = 'OrderingDbContext';     Project = 'src\Ordering\TicketFlow.Ordering.Infrastructure' }
)

foreach ($m in $modules) {
    if ($Module -ne 'All' -and $Module -ne $m.Name) { continue }

    Write-Host "Migrating $($m.Name)..." -ForegroundColor Cyan

    dotnet ef database update `
        --project (Join-Path $root $m.Project) `
        --startup-project $api `
        --context $m.Context

    # A failed native command doesn't stop a PowerShell script by itself, so check it.
    if ($LASTEXITCODE -ne 0) { throw "Migration failed for $($m.Name). Stopping." }
}

if ($Seed) {
    Write-Host "Seeding Catalog..." -ForegroundColor Cyan

    dotnet run --project (Join-Path $root 'tools\TicketFlow.Seeder')
    if ($LASTEXITCODE -ne 0) { throw "Seeding failed." }
}

Write-Host "Done." -ForegroundColor Green
