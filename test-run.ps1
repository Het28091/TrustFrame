# Test Run Script for TrustFrame
Write-Host "Building TrustFrame..." -ForegroundColor Cyan
dotnet build src/TrustFrame.Web/TrustFrame.Web.csproj

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nBuild successful! Starting application..." -ForegroundColor Green
    Write-Host "Press Ctrl+C to stop the application`n" -ForegroundColor Yellow
    
    cd src/TrustFrame.Web
    dotnet run
} else {
    Write-Host "`nBuild failed! Please fix the errors above." -ForegroundColor Red
    exit 1
}

