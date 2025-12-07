# Quick GitHub Setup - TrustFrame

## 🚀 Fast Setup (5 Minutes)

### Step 1: Install Git (if needed)
```powershell
winget install Git.Git
# Or download from: https://git-scm.com/download/win
```

### Step 2: Run Safety Check
```powershell
cd E:\TrustFrame-main
.\check-before-commit.ps1
```

**✅ This will verify no sensitive files or large files are included**

### Step 3: Configure Git (First Time Only)
```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

### Step 4: Initialize & Commit
```bash
git init
git add .
git commit -m "Initial commit: TrustFrame - OWASP Top 10 Security Framework"
```

### Step 5: Create GitHub Repository
1. Go to https://github.com → New Repository
2. Name: `TrustFrame`
3. **DO NOT** initialize with README
4. Click "Create"

### Step 6: Push to GitHub
```bash
git remote add origin https://github.com/YOUR_USERNAME/TrustFrame.git
git branch -M main
git push -u origin main
```

**Note:** Use a Personal Access Token (not password) when prompted.

---

## ✅ What's Protected

The `.gitignore` file automatically excludes:

- ✅ **Database files** (`*.db`, `*.sqlite`) - Contains PII
- ✅ **Sensitive configs** (`appsettings.Development.json`) - Contains secrets
- ✅ **Large files** (binaries, videos, etc.) - > 10MB
- ✅ **Log files** - May contain PII
- ✅ **User data** - Uploads and user-generated content

---

## 🔍 Always Run Before Committing

```powershell
.\check-before-commit.ps1
```

This ensures you never commit:
- ❌ Database files
- ❌ Configuration with real credentials
- ❌ Large files
- ❌ Files with PII

---

## 📚 Full Documentation

- **GITHUB_SETUP.md** - Complete setup guide
- **GITHUB_SAFETY.md** - Security best practices
- **check-before-commit.ps1** - Safety verification script

---

**Your project is now safe to push to GitHub! 🛡️**

