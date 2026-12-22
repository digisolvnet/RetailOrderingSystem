param(
    [Parameter(Mandatory = $true)]
    [string]$StoreName,

    [Parameter(Mandatory = $true)]
    [string]$StoreKey,

    [string]$Currency = "INR",
    [int]$ApiPort = 5281,
    [int]$WebPort = 4201
)

$ErrorActionPreference = "Stop"

$RootDir = $PSScriptRoot
$CleanKey = ($StoreKey -replace '[^a-zA-Z0-9_-]', '').ToLower()
$InstanceDir = Join-Path $RootDir "instances\$CleanKey"
$ApiBuildDir = Join-Path $RootDir "Backend\RetailOrder.Api\bin\Debug\net8.0"
$FrontendDir = Join-Path $RootDir "Frontend\retail-order-app"

if (-not (Test-Path (Join-Path $ApiBuildDir "RetailOrder.Api.dll"))) {
    Write-Host "Building backend first..." -ForegroundColor Yellow
    dotnet build (Join-Path $RootDir "Backend\RetailOrder.Api\RetailOrder.Api.csproj")
}

New-Item -ItemType Directory -Force -Path $InstanceDir | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $InstanceDir "wwwroot\uploads") | Out-Null
$InstanceApiDir = Join-Path $InstanceDir "api"
New-Item -ItemType Directory -Force -Path $InstanceApiDir | Out-Null
Copy-Item -Path (Join-Path $ApiBuildDir "*") -Destination $InstanceApiDir -Recurse -Force

$DbName = "RetailOrderDb_$CleanKey"
$AppSettings = @{
    Logging = @{
        LogLevel = @{
            Default = "Information"
            "Microsoft.AspNetCore" = "Warning"
        }
    }
    AllowedHosts = "*"
    AllowedOrigin = "http://localhost:$WebPort"
    StoreConfig = @{
        ShopName = $StoreName
        CurrencyCode = $Currency.ToUpper()
    }
    ConnectionStrings = @{
        DefaultConnection = "Server=(localdb)\v11.0;Database=$DbName;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;"
    }
} | ConvertTo-Json -Depth 5

$Utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText((Join-Path $InstanceDir "appsettings.json"), $AppSettings, $Utf8NoBom)

$ProxyConf = @{
    "/api" = @{
        target = "http://localhost:$ApiPort"
        secure = $false
        changeOrigin = $true
    }
    "/hubs" = @{
        target = "http://localhost:$ApiPort"
        secure = $false
        ws = $true
        changeOrigin = $true
    }
} | ConvertTo-Json -Depth 5

[System.IO.File]::WriteAllText((Join-Path $InstanceDir "proxy.conf.json"), $ProxyConf, $Utf8NoBom)

$StartBackend = @"
`$env:ASPNETCORE_ENVIRONMENT = "Development"
`$env:ASPNETCORE_URLS = "http://localhost:$ApiPort"
`$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\v11.0;Database=$DbName;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;"
`$env:AllowedOrigin = "http://localhost:$WebPort"
`$env:StoreConfig__ShopName = "$StoreName"
`$env:StoreConfig__CurrencyCode = "$($Currency.ToUpper())"
Set-Location "$InstanceDir"
dotnet "$InstanceApiDir\RetailOrder.Api.dll"
"@
$StartBackend | Set-Content -Path (Join-Path $InstanceDir "start-backend.ps1") -Encoding UTF8

$StartFrontend = @"
Set-Location "$FrontendDir"
npx ng serve --port $WebPort --proxy-config "$InstanceDir\proxy.conf.json"
"@
$StartFrontend | Set-Content -Path (Join-Path $InstanceDir "start-frontend.ps1") -Encoding UTF8

Write-Host ""
Write-Host "Store instance '$StoreName' created at: $InstanceDir" -ForegroundColor Green
Write-Host "  - Isolated DB:   $DbName"
Write-Host "  - Backend API:   http://localhost:$ApiPort/swagger"
Write-Host "  - Store Website: http://localhost:$WebPort"
Write-Host ""
Write-Host "To run this store instance:" -ForegroundColor Cyan
Write-Host "  1) powershell -ExecutionPolicy Bypass -File `"$InstanceDir\start-backend.ps1`""
Write-Host "  2) powershell -ExecutionPolicy Bypass -File `"$InstanceDir\start-frontend.ps1`""
