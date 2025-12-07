# 📤 Upload TrustFrame to GitHub - Step by Step

## Prerequisites

1. **Git installed** - Download from: https://git-scm.com/download/win
2. **GitHub account** - Sign up at: https://github.com
3. **Project ready** - Run `.\check-before-commit.ps1` to verify

---

## Step 1: Install Git (If Not Installed)

### Option A: Download Installer
1. Go to: https://git-scm.com/download/win
2. Download and run the installer
3. Use default settings
4. **Restart your terminal/PowerShell** after installation

### Option B: Using Windows Package Manager
```powershell
winget install Git.Git
```

### Verify Installation
```bash
git --version
```
You should see something like: `git version 2.x.x`

---

## Step 2: Configure Git (First Time Only)

Open PowerShell or Command Prompt and run:

```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

**Use the same email as your GitHub account!**

Verify configuration:
```bash
git config --list
```

---

## Step 3: Run Safety Check

**IMPORTANT:** Always run this before committing!

```powershell
cd E:\TrustFrame-main
.\check-before-commit.ps1
```

This ensures no sensitive files or large files will be committed.

---

## Step 4: Initialize Git Repository

```bash
# Navigate to your project
cd E:\TrustFrame-main

# Initialize git repository
git init

# Check what will be added (should NOT show .db, appsettings.Development.json, etc.)
git status
```

You should see your source files, but **NOT**:
- ❌ `trustframe.db`
- ❌ `appsettings.Development.json`
- ❌ `run_output.txt`
- ❌ `bin/` or `obj/` folders

---

## Step 5: Add Files to Git

```bash
# Add all files (gitignore will automatically exclude protected files)
git add .

# Verify what's staged
git status
```

**Double-check:** Make sure you don't see database files or sensitive configs in the list!

---

## Step 6: Create Initial Commit

```bash
git commit -m "Initial commit: TrustFrame - OWASP Top 10 Security Framework"
```

---

## Step 7: Create GitHub Repository

1. **Go to GitHub:**
   - Visit: https://github.com
   - Sign in to your account

2. **Create New Repository:**
   - Click the **"+"** icon in the top right corner
   - Select **"New repository"**

3. **Repository Settings:**
   - **Repository name:** `TrustFrame` (or your preferred name)
   - **Description:** `Secure Application Framework - Demonstrating and Mitigating OWASP Top 10 (2025) Risks`
   - **Visibility:** 
     - Choose **Public** (if you want to share)
     - Choose **Private** (if you want to keep it private)
   - **⚠️ IMPORTANT:** 
     - ❌ **DO NOT** check "Add a README file"
     - ❌ **DO NOT** check "Add .gitignore"
     - ❌ **DO NOT** check "Choose a license"
   - Click **"Create repository"**

---

## Step 8: Connect Local Repository to GitHub

After creating the repository, GitHub will show you instructions. Use these commands:

```bash
# Add GitHub as remote (replace YOUR_USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/TrustFrame.git

# Example:
# git remote add origin https://github.com/johndoe/TrustFrame.git

# Rename default branch to main (if needed)
git branch -M main

# Verify remote is added
git remote -v
```

---

## Step 9: Create Personal Access Token

GitHub requires a Personal Access Token (not your password):

1. **Go to GitHub Settings:**
   - Click your profile picture (top right)
   - Click **"Settings"**
   - Or go directly to: https://github.com/settings/tokens

2. **Create Token:**
   - Click **"Developer settings"** (left sidebar)
   - Click **"Personal access tokens"**
   - Click **"Tokens (classic)"**
   - Click **"Generate new token"** → **"Generate new token (classic)"**

3. **Configure Token:**
   - **Note:** `TrustFrame Development`
   - **Expiration:** Choose your preference (90 days, 1 year, or no expiration)
   - **Scopes:** Check **`repo`** (full control of private repositories)
   - Click **"Generate token"**

4. **⚠️ COPY THE TOKEN IMMEDIATELY:**
   - You'll see a token like: `ghp_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx`
   - **Copy it now** - you won't see it again!
   - Save it somewhere safe (password manager)

---

## Step 10: Push to GitHub

```bash
# Push your code to GitHub
git push -u origin main
```

**When prompted:**
- **Username:** Your GitHub username
- **Password:** Paste your **Personal Access Token** (not your GitHub password!)

**Example:**
```
Username for 'https://github.com': johndoe
Password for 'https://github.com/johndoe/TrustFrame.git': ghp_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
```

---

## Step 11: Verify on GitHub

1. Go to your repository: `https://github.com/YOUR_USERNAME/TrustFrame`
2. You should see:
   - ✅ All your source files
   - ✅ README.md displaying nicely
   - ✅ Project structure
   - ❌ **NO** database files
   - ❌ **NO** `appsettings.Development.json`
   - ❌ **NO** log files

---

## ✅ Success!

Your TrustFrame project is now on GitHub! 🎉

---

## 🔄 Future Updates

To update your repository after making changes:

```bash
# Check what changed
git status

# Add changes
git add .

# Commit changes
git commit -m "Description of your changes"

# Push to GitHub
git push
```

---

## 🛡️ Security Reminders

Before every commit:
1. ✅ Run `.\check-before-commit.ps1`
2. ✅ Review `git status` - make sure no sensitive files
3. ✅ Never commit:
   - Database files
   - Configuration with real credentials
   - Large files
   - Log files

---

## ❓ Troubleshooting

### "Git is not recognized"
- Install Git: https://git-scm.com/download/win
- Restart your terminal after installation

### "Authentication failed"
- Make sure you're using a **Personal Access Token**, not your password
- Check that the token has `repo` scope
- Try creating a new token

### "Repository not found"
- Check the repository name and username are correct
- Make sure the repository exists on GitHub
- Verify you have access to the repository

### "Large file detected"
- Check `.gitignore` includes the file pattern
- Remove the file from Git: `git rm --cached filename`
- Commit the removal

### "Port already in use" (when running)
- Use a different port: `dotnet run --urls "http://localhost:5000"`

---

## 📚 Additional Resources

- [Git Documentation](https://git-scm.com/doc)
- [GitHub Help](https://help.github.com/)
- [GitHub Desktop](https://desktop.github.com/) - GUI alternative

---

**Your TrustFrame project is ready for GitHub! 🚀**

