# TrustFrame - Pre-Commit Safety Check
# This script checks for files that should NOT be committed to GitHub

Write-Host "TrustFrame - Pre-Commit Safety Check" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$issuesFound = $false
$largeFiles = @()
$sensitiveFiles = @()

# Check for large files (> 10MB)
Write-Host "Checking for large files (> 10MB)..." -ForegroundColor Yellow
Get-ChildItem -Recurse -File -Exclude "*.git*" | Where-Object {
    $_.Length -gt 10MB -and 
    $_.FullName -notlike "*\bin\*" -and 
    $_.FullName -notlike "*\obj\*" -and
    $_.FullName -notlike "*\.vs\*"
} | ForEach-Object {
    $sizeMB = [math]::Round($_.Length / 1MB, 2)
    $largeFiles += $_
    Write-Host "  WARNING: Large file found: $($_.FullName) ($sizeMB MB)" -ForegroundColor Red
    $issuesFound = $true
}

if ($largeFiles.Count -eq 0) {
    Write-Host "  OK: No large files found" -ForegroundColor Green
}

# Check for database files
Write-Host ""
Write-Host "Checking for database files..." -ForegroundColor Yellow
$dbFiles = Get-ChildItem -Recurse -Include "*.db", "*.db-shm", "*.db-wal", "*.sqlite", "*.sqlite3" -Exclude "*.git*" | 
    Where-Object { $_.FullName -notlike "*\bin\*" -and $_.FullName -notlike "*\obj\*" }

if ($dbFiles.Count -gt 0) {
    $issuesFound = $true
    foreach ($file in $dbFiles) {
        $sensitiveFiles += $file
        Write-Host "  WARNING: Database file found: $($file.FullName)" -ForegroundColor Red
    }
} else {
    Write-Host "  OK: No database files found" -ForegroundColor Green
}

# Check for appsettings.Development.json and appsettings.Production.json
Write-Host ""
Write-Host "Checking for sensitive configuration files..." -ForegroundColor Yellow
$configFiles = Get-ChildItem -Recurse -Include "appsettings.Development.json", "appsettings.Production.json", "appsettings.Staging.json", ".env*" -Exclude "*.git*" |
    Where-Object { $_.FullName -notlike "*\bin\*" -and $_.FullName -notlike "*\obj\*" }

if ($configFiles.Count -gt 0) {
    $issuesFound = $true
    foreach ($file in $configFiles) {
        $sensitiveFiles += $file
        Write-Host "  WARNING: Sensitive config file found: $($file.FullName)" -ForegroundColor Red
    }
} else {
    Write-Host "  OK: No sensitive config files found" -ForegroundColor Green
}

# Check for files with potential PII keywords
Write-Host ""
Write-Host "Checking for files with potential PII..." -ForegroundColor Yellow
$piiKeywords = @("password", "secret", "apikey", "connectionstring", "token", "credential")
$codeFiles = Get-ChildItem -Recurse -Include "*.json", "*.config", "*.xml" -Exclude "*.git*", "package*.json", "*.deps.json" |
    Where-Object { 
        $_.FullName -notlike "*\bin\*" -and 
        $_.FullName -notlike "*\obj\*" -and
        $_.FullName -notlike "*\node_modules\*" -and
        $_.Name -notlike "appsettings.json" -and
        $_.Name -notlike "appsettings.template.json"
    }

$piiFiles = @()
foreach ($file in $codeFiles) {
    $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue
    if ($content) {
        foreach ($keyword in $piiKeywords) {
            if ($content -match $keyword -and $content -notmatch "template|example|sample") {
                $piiFiles += $file
                break
            }
        }
    }
}

if ($piiFiles.Count -gt 0) {
    $issuesFound = $true
    foreach ($file in $piiFiles) {
        Write-Host "  WARNING: Potential PII in file: $($file.FullName)" -ForegroundColor Red
    }
} else {
    Write-Host "  OK: No obvious PII found in config files" -ForegroundColor Green
}

# Check for log files
Write-Host ""
Write-Host "Checking for log files..." -ForegroundColor Yellow
$logFiles = Get-ChildItem -Recurse -Include "*.log", "run_output.txt" -Exclude "*.git*" |
    Where-Object { $_.FullName -notlike "*\bin\*" -and $_.FullName -notlike "*\obj\*" }

if ($logFiles.Count -gt 0) {
    $issuesFound = $true
    foreach ($file in $logFiles) {
        Write-Host "  WARNING: Log file found: $($file.FullName)" -ForegroundColor Red
    }
} else {
    Write-Host "  OK: No log files found" -ForegroundColor Green
}

# Summary
Write-Host ""
Write-Host "==================================================" -ForegroundColor Cyan
if ($issuesFound) {
    Write-Host "ISSUES FOUND - DO NOT COMMIT!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please review and remove/exclude the following:" -ForegroundColor Yellow
    Write-Host "  - Large files: $($largeFiles.Count)" -ForegroundColor White
    Write-Host "  - Sensitive files: $($sensitiveFiles.Count)" -ForegroundColor White
    Write-Host "  - Potential PII files: $($piiFiles.Count)" -ForegroundColor White
    Write-Host ""
    Write-Host "Make sure these files are in .gitignore!" -ForegroundColor Yellow
    exit 1
} else {
    Write-Host "ALL CHECKS PASSED - Safe to commit!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Remember:" -ForegroundColor Yellow
    Write-Host "  - Never commit database files" -ForegroundColor White
    Write-Host "  - Never commit appsettings.Development.json" -ForegroundColor White
    Write-Host "  - Never commit files with real credentials" -ForegroundColor White
    Write-Host "  - Use appsettings.template.json for examples" -ForegroundColor White
    exit 0
}
