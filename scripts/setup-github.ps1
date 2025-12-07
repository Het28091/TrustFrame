# TrustFrame GitHub Setup Script
# This script helps you set up Git and GitHub for TrustFrame

Write-Host "🛡️ TrustFrame - GitHub Setup Script" -ForegroundColor Cyan
Write-Host "====================================`n" -ForegroundColor Cyan

# Check if Git is installed
Write-Host "Checking Git installation..." -ForegroundColor Yellow
try {
    $gitVersion = git --version
    Write-Host "✅ Git is installed: $gitVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Git is not installed!" -ForegroundColor Red
    Write-Host "Please install Git from: https://git-scm.com/download/win" -ForegroundColor Yellow
    Write-Host "Or run: winget install Git.Git" -ForegroundColor Yellow
    exit 1
}

# Check if we're in a git repository
Write-Host "`nChecking Git repository status..." -ForegroundColor Yellow
if (Test-Path .git) {
    Write-Host "✅ Git repository already initialized" -ForegroundColor Green
} else {
    Write-Host "Initializing Git repository..." -ForegroundColor Yellow
    git init
    Write-Host "✅ Git repository initialized" -ForegroundColor Green
}

# Check Git configuration
Write-Host "`nChecking Git configuration..." -ForegroundColor Yellow
$userName = git config user.name
$userEmail = git config user.email

if ($userName -and $userEmail) {
    Write-Host "✅ Git configured:" -ForegroundColor Green
    Write-Host "   Name: $userName" -ForegroundColor Gray
    Write-Host "   Email: $userEmail" -ForegroundColor Gray
} else {
    Write-Host "⚠️ Git not configured. Please run:" -ForegroundColor Yellow
    Write-Host "   git config --global user.name `"Your Name`"" -ForegroundColor Gray
    Write-Host "   git config --global user.email `"your.email@example.com`"" -ForegroundColor Gray
}

# Check for .gitignore
Write-Host "`nChecking .gitignore..." -ForegroundColor Yellow
if (Test-Path .gitignore) {
    Write-Host "✅ .gitignore file exists" -ForegroundColor Green
} else {
    Write-Host "⚠️ .gitignore file not found" -ForegroundColor Yellow
}

# Check for README.md
Write-Host "`nChecking README.md..." -ForegroundColor Yellow
if (Test-Path README.md) {
    Write-Host "✅ README.md file exists" -ForegroundColor Green
} else {
    Write-Host "⚠️ README.md file not found" -ForegroundColor Yellow
}

# Show current status
Write-Host "`nCurrent Git status:" -ForegroundColor Yellow
git status --short

Write-Host "`n📋 Next Steps:" -ForegroundColor Cyan
Write-Host "1. Review and update .gitignore if needed" -ForegroundColor White
Write-Host "2. Create a repository on GitHub" -ForegroundColor White
Write-Host "3. Run these commands:" -ForegroundColor White
Write-Host "   git add ." -ForegroundColor Gray
Write-Host "   git commit -m `"Initial commit`"" -ForegroundColor Gray
Write-Host "   git remote add origin https://github.com/YOUR_USERNAME/TrustFrame.git" -ForegroundColor Gray
Write-Host "   git branch -M main" -ForegroundColor Gray
Write-Host "   git push -u origin main" -ForegroundColor Gray
Write-Host "`nFor detailed instructions, see: GITHUB_SETUP.md" -ForegroundColor Yellow

Write-Host "`n✨ Setup check complete!" -ForegroundColor Green

