# Builds a zip ready for Azure App Service (Kudu / az webapp deploy).
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $root "publish"
$zipPath = Join-Path $root "site.zip"

Push-Location $root
try {
    dotnet test PlanningPoker.sln -c Release
    if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
  dotnet publish src/PlanningPoker.Api/PlanningPoker.Api.csproj -c Release -o $publishDir
    if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
    Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath
    Write-Host "Created $zipPath"
}
finally {
    Pop-Location
}