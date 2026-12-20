param([switch]$Initialize)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Set-Location $root
$processes = @()
$logDirectory = Join-Path ([IO.Path]::GetTempPath()) ("commercehub-dev-" + $PID)
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null

function Wait-LocalPort([int]$Port, [int]$Seconds = 60) {
    $deadline = (Get-Date).AddSeconds($Seconds)
    do {
        $client = [Net.Sockets.TcpClient]::new()
        try {
            if ($client.ConnectAsync('localhost', $Port).Wait(100) -and $client.Connected) { return }
        } catch {} finally { $client.Dispose() }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    throw "Timed out waiting for localhost:$Port"
}

function Start-DevProcess([string]$Name, [string]$Executable, [string]$Arguments, [string]$Directory, [string]$Url) {
    $previousUrl = $env:ASPNETCORE_URLS
    try {
        if ($Url) { $env:ASPNETCORE_URLS = $Url }
        $process = Start-Process -FilePath $Executable -ArgumentList $Arguments -WorkingDirectory $Directory `
            -WindowStyle Hidden -RedirectStandardOutput (Join-Path $logDirectory "$Name.out.log") `
            -RedirectStandardError (Join-Path $logDirectory "$Name.err.log") -PassThru
        $script:processes += $process
        Write-Host "Started $Name (PID $($process.Id))"
    } finally { $env:ASPNETCORE_URLS = $previousUrl }
}

$oldEnvironment = $env:ASPNETCORE_ENVIRONMENT
$oldEventBus = $env:ConnectionStrings__EventBus
$oldIdentity = $env:ConnectionStrings__IdentityDb
$oldPromotionInit = $env:InitializeDatabase
$oldOrder = $env:ConnectionStrings__OrderDb
$oldCustomer = $env:ConnectionStrings__CustomerDb
try {
    & docker start postgres-db redis rabbitmq
    if ($LASTEXITCODE -ne 0) { throw 'Could not start the local Docker containers.' }
    foreach ($port in @(5432, 6379, 5672)) { Wait-LocalPort $port }
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $merchandiseSettings = Get-Content 'src/DotNet/Merchandise.Service/Merchandise.API/appsettings.json' -Raw | ConvertFrom-Json
    if (-not $env:ConnectionStrings__EventBus) { $env:ConnectionStrings__EventBus = $merchandiseSettings.ConnectionStrings.EventBus }
    if (-not $env:ConnectionStrings__IdentityDb) {
        $env:ConnectionStrings__IdentityDb = $merchandiseSettings.ConnectionStrings.ProductCatalogDb -replace '(?i)Database=[^;]+', 'Database=identitydb'
    }
    if (-not $env:ConnectionStrings__OrderDb) {
        $orderSettings = Get-Content 'src/DotNet/Order.Service/Order.API/appsettings.json' -Raw | ConvertFrom-Json
        $env:ConnectionStrings__OrderDb = $orderSettings.ConnectionStrings.OrderDb
    }
    if (-not $env:ConnectionStrings__CustomerDb) {
        $customerSettings = Get-Content 'src/DotNet/Customer.Service/Customer.API/appsettings.json' -Raw | ConvertFrom-Json
        $env:ConnectionStrings__CustomerDb = $customerSettings.ConnectionStrings.CustomerDb
    }
    if ($Initialize) {
        $env:InitializeDatabase = 'true'
        $customerDatabaseExists = & docker exec postgres-db psql -U admin -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='customerdb'"
        if ($LASTEXITCODE -ne 0) { throw 'Could not check for the Customer database.' }
        if (-not ($customerDatabaseExists -join '').Trim()) {
            & docker exec postgres-db psql -U admin -d postgres -v ON_ERROR_STOP=1 -c 'CREATE DATABASE customerdb'
            if ($LASTEXITCODE -ne 0) { throw 'Could not create the Customer database.' }
        }
        & dotnet ef database update --project src/DotNet/Merchandise.Service/Merchandise.Infrastructure --startup-project src/DotNet/Merchandise.Service/Merchandise.API --context MerchandiseDbContext | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Merchandise migration failed.' }
        & dotnet ef database update --project src/DotNet/Order.Service/Order.Infrastructure --startup-project src/DotNet/Order.Service/Order.Infrastructure --context OrderDbContext | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Order migration failed.' }
    }
    $services = @(
        @{ Name='identity'; Project='src/DotNet/Identity.Service/Identity.Server/Identity.Server.csproj'; Port=5063 },
        @{ Name='merchandise'; Project='src/DotNet/Merchandise.Service/Merchandise.API/Merchandise.API.csproj'; Port=5209 },
        @{ Name='promotion'; Project='src/DotNet/Promotion.Service/Promotion.API/Promotion.API.csproj'; Port=5210 },
        @{ Name='content'; Project='src/DotNet/Content.Service/Content.API/Content.API.csproj'; Port=5213 },
        @{ Name='customer'; Project='src/DotNet/Customer.Service/Customer.API/Customer.API.csproj'; Port=5215 },
        @{ Name='cart'; Project='src/DotNet/Cart.Service/Cart.API/Cart.API.csproj'; Port=5212 },
        @{ Name='order'; Project='src/DotNet/Order.Service/Order.API/Order.API.csproj'; Port=5141 },
        @{ Name='gateway'; Project='src/DotNet/ApiGateway/ApiGateway/ApiGateway.csproj'; Port=5108 }
    )
    foreach ($service in $services) {
        & dotnet build $service.Project -v quiet
        if ($LASTEXITCODE -ne 0) { throw "Build failed: $($service.Name)" }
    }
    foreach ($service in $services) {
        Start-DevProcess $service.Name 'dotnet' ("run --no-build --no-launch-profile --project " + $service.Project) $root ("http://localhost:" + $service.Port)
    }
    foreach ($app in @(@{Name='storefront'; Directory='src/React/UserWeb'}, @{Name='admin'; Directory='src/React/ShopAdminWeb'})) {
        $directory = Join-Path $root $app.Directory
        if (-not (Test-Path (Join-Path $directory 'node_modules'))) {
            Push-Location $directory
            try { & npm.cmd ci; if ($LASTEXITCODE -ne 0) { throw "npm ci failed: $($app.Name)" } }
            finally { Pop-Location }
        }
        Start-DevProcess $app.Name 'cmd.exe' '/d /c npm.cmd run dev -- --host localhost --strictPort' $directory ''
    }
    Write-Host "Storefront http://localhost:5173 | Admin http://localhost:5174"
    Write-Host "Logs: $logDirectory"
    Write-Host 'Press Ctrl+C to stop the launched app processes.'
    while ($true) {
        foreach ($process in $processes) {
            if ($process.HasExited) { throw "A launched process (PID $($process.Id)) exited. Check $logDirectory." }
        }
        Start-Sleep -Seconds 2
    }
} finally {
    foreach ($process in $processes) {
        if (-not $process.HasExited) { & taskkill.exe /PID $process.Id /T /F 2>$null | Out-Null }
    }
    $env:ASPNETCORE_ENVIRONMENT = $oldEnvironment
    $env:ConnectionStrings__EventBus = $oldEventBus
    $env:ConnectionStrings__IdentityDb = $oldIdentity
    $env:ConnectionStrings__OrderDb = $oldOrder
    $env:ConnectionStrings__CustomerDb = $oldCustomer
    $env:InitializeDatabase = $oldPromotionInit
}
