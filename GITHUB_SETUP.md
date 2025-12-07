# GitHub Setup Guide for TrustFrame

This guide will help you set up GitHub for your TrustFrame project.

## Prerequisites

1. **Install Git** (if not already installed):
   - Download from: https://git-scm.com/download/win
   - Or use: `winget install Git.Git` (Windows Package Manager)

2. **Create a GitHub Account** (if you don't have one):
   - Go to: https://github.com
   - Sign up for a free account

---

## Step 1: Install Git

### Option A: Download Git for Windows
1. Visit: https://git-scm.com/download/win
2. Download and run the installer
3. Use default settings (recommended)
4. Restart your terminal/PowerShell after installation

### Option B: Using Windows Package Manager
```powershell
winget install Git.Git
```

### Verify Installation
```bash
git --version
```

---

## Step 2: Configure Git (First Time Only)

```bash
# Set your name
git config --global user.name "Your Name"

# Set your email (use your GitHub email)
git config --global user.email "your.email@example.com"

# Verify configuration
git config --list
```

---

## Step 3: Initialize Git Repository

```bash
# Navigate to your project directory
cd E:\TrustFrame-main

# Initialize git repository
git init

# Add all files
git add .

# Create initial commit
git commit -m "Initial commit: TrustFrame - OWASP Top 10 Security Framework"
```

---

## Step 4: Create GitHub Repository

1. **Go to GitHub:**
   - Visit: https://github.com
   - Sign in to your account

2. **Create New Repository:**
   - Click the "+" icon in the top right
   - Select "New repository"

3. **Repository Settings:**
   - **Repository name:** `TrustFrame` (or your preferred name)
   - **Description:** "Secure Application Framework - Demonstrating and Mitigating OWASP Top 10 (2025) Risks"
   - **Visibility:** Choose Public or Private
   - **DO NOT** initialize with README, .gitignore, or license (we already have these)
   - Click "Create repository"

---

## Step 5: Connect Local Repository to GitHub

After creating the repository on GitHub, you'll see instructions. Use these commands:

```bash
# Add GitHub as remote (replace YOUR_USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/TrustFrame.git

# Rename default branch to main (if needed)
git branch -M main

# Push your code to GitHub
git push -u origin main
```

**Note:** You'll be prompted for your GitHub credentials:
- **Username:** Your GitHub username
- **Password:** Use a Personal Access Token (not your GitHub password)

---

## Step 6: Create Personal Access Token (Required)

GitHub requires a Personal Access Token instead of passwords:

1. **Go to GitHub Settings:**
   - Click your profile picture → Settings
   - Or visit: https://github.com/settings/tokens

2. **Create Token:**
   - Click "Developer settings" (left sidebar)
   - Click "Personal access tokens"
   - Click "Tokens (classic)"
   - Click "Generate new token" → "Generate new token (classic)"

3. **Token Settings:**
   - **Note:** "TrustFrame Development"
   - **Expiration:** Choose your preference (90 days, 1 year, or no expiration)
   - **Scopes:** Check `repo` (full control of private repositories)
   - Click "Generate token"

4. **Copy the Token:**
   - ⚠️ **IMPORTANT:** Copy the token immediately (you won't see it again!)
   - Use this token as your password when pushing to GitHub

---

## Step 7: Push Your Code

```bash
# Push to GitHub (use your Personal Access Token as password)
git push -u origin main
```

---

## Step 8: Verify on GitHub

1. Visit your repository on GitHub: `https://github.com/YOUR_USERNAME/TrustFrame`
2. You should see all your files
3. The README.md should display nicely

---

## Common Commands

### Daily Workflow

```bash
# Check status
git status

# Add changes
git add .

# Commit changes
git commit -m "Description of changes"

# Push to GitHub
git push

# Pull latest changes
git pull
```

### Branching (Optional)

```bash
# Create a new branch
git checkout -b feature/new-feature

# Switch branches
git checkout main

# Merge branch
git merge feature/new-feature

# Delete branch
git branch -d feature/new-feature
```

---

## Troubleshooting

### Git Not Found
- Make sure Git is installed and in your PATH
- Restart your terminal after installation
- Verify with: `git --version`

### Authentication Failed
- Make sure you're using a Personal Access Token, not your password
- Check that the token has `repo` scope
- Try using SSH instead of HTTPS

### Push Rejected
- If repository already has content, use:
  ```bash
  git pull origin main --allow-unrelated-histories
  git push -u origin main
  ```

### Large Files
- The `.gitignore` file should exclude large files
- If you have large files, consider using Git LFS:
  ```bash
  git lfs install
  git lfs track "*.db"
  ```

---

## Next Steps

1. ✅ Your code is now on GitHub!
2. 📝 Update the README.md with your repository URL
3. 🔄 Set up GitHub Actions for CI/CD (optional)
4. 📋 Add issues and project boards (optional)
5. 🤝 Invite collaborators (optional)

---

## Security Reminders

- ⚠️ **Never commit sensitive data** (passwords, API keys, connection strings)
- ⚠️ **Review .gitignore** to ensure sensitive files are excluded
- ⚠️ **Use environment variables** for configuration
- ⚠️ **Check before committing** with `git status`

---

## Need Help?

- [Git Documentation](https://git-scm.com/doc)
- [GitHub Help](https://help.github.com/)
- [GitHub Desktop](https://desktop.github.com/) - GUI alternative

---

**Your TrustFrame project is now ready for GitHub! 🚀**

