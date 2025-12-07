# 📤 Upload TrustFrame to GitHub - Simple Steps

## Quick Upload Guide (Copy & Paste)

### Step 1: Install Git
```powershell
# Download from: https://git-scm.com/download/win
# Or use:
winget install Git.Git
```

**Restart your terminal after installation!**

---

### Step 2: Configure Git (First Time Only)
```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

---

### Step 3: Run Safety Check
```powershell
cd E:\TrustFrame-main
.\check-before-commit.ps1
```

**Should show: "ALL CHECKS PASSED - Safe to commit!"**

---

### Step 4: Initialize Git
```bash
cd E:\TrustFrame-main
git init
git add .
git commit -m "Initial commit: TrustFrame - OWASP Top 10 Security Framework"
```

---

### Step 5: Create GitHub Repository

1. Go to: **https://github.com**
2. Click **"+"** → **"New repository"**
3. **Name:** `TrustFrame`
4. **Description:** `Secure Application Framework - Demonstrating and Mitigating OWASP Top 10 (2025) Risks`
5. Choose **Public** or **Private**
6. **⚠️ DO NOT check any boxes** (README, .gitignore, license)
7. Click **"Create repository"**

---

### Step 6: Get Personal Access Token

1. GitHub → Your Profile → **Settings**
2. **Developer settings** → **Personal access tokens** → **Tokens (classic)**
3. **Generate new token (classic)**
4. **Note:** `TrustFrame`
5. **Expiration:** Your choice
6. **Scopes:** Check **`repo`**
7. Click **"Generate token"**
8. **⚠️ COPY THE TOKEN** (you won't see it again!)

---

### Step 7: Connect and Push
```bash
# Replace YOUR_USERNAME with your GitHub username
git remote add origin https://github.com/YOUR_USERNAME/TrustFrame.git

# Example: git remote add origin https://github.com/johndoe/TrustFrame.git

git branch -M main
git push -u origin main
```

**When prompted:**
- **Username:** Your GitHub username
- **Password:** Paste your **Personal Access Token** (not your password!)

---

### Step 8: Verify

Go to: `https://github.com/YOUR_USERNAME/TrustFrame`

You should see all your files! ✅

---

## ✅ Done!

Your project is now on GitHub! 🎉

---

## 🔄 Update Later

```bash
git add .
git commit -m "Your commit message"
git push
```

---

**Need help?** See [UPLOAD_TO_GITHUB.md](UPLOAD_TO_GITHUB.md) for detailed instructions.

