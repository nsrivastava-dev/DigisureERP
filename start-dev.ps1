Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  DigisureERP - Starting Development" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "  API:  https://localhost:7014" -ForegroundColor Green
Write-Host "  UI:   https://localhost:7061" -ForegroundColor Green
Write-Host ""
Write-Host "  Press Ctrl+C in each window to stop." -ForegroundColor Yellow
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

$root = $PSScriptRoot

Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\DigisureERP.API'; dotnet run --launch-profile 'DigisureERP.API'" -WorkingDirectory "$root\DigisureERP.API"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\DigisureERP.UI'; dotnet run --launch-profile 'DigisureERP.UI'" -WorkingDirectory "$root\DigisureERP.UI"

Write-Host "Both projects launched in separate windows." -ForegroundColor Green
