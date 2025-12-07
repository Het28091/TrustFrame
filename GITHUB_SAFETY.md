# GitHub Safety Guide - TrustFrame

## ⚠️ IMPORTANT: What NOT to Commit

This guide ensures you don't accidentally commit sensitive data or large files to GitHub.

---

## 🚫 Files That Should NEVER Be Committed

### 1. Database Files (Contains PII)
- ❌ `*.db` - SQLite database files
- ❌ `*.db-shm` - SQLite shared memory files
- ❌ `*.db-wal` - SQLite write-ahead log files
- ❌ `*.sqlite`, `*.sqlite3`
- ❌ `*.mdf`, `*.ldf` - SQL Server files

**Why:** Database files contain user data, passwords (hashed), and other PII.

### 2. Configuration Files with Secrets
- ❌ `appsettings.Development.json`
- ❌ `appsettings.Production.json`
- ❌ `appsettings.Staging.json`
- ❌ `.env` files
- ❌ `secrets.json`
- ❌ Any file with connection strings, API keys, or passwords

**Why:** These files contain sensitive configuration data.

### 3. Large Files (> 10MB)
- ❌ Compiled binaries (`*.dll`, `*.exe`)
- ❌ Video files (`*.mp4`, `*.avi`)
- ❌ Large images (`*.psd`, `*.raw`)
- ❌ Package files (`*.zip`, `*.tar.gz`)
- ❌ Large documents (`*.pdf`)

**Why:** GitHub has file size limits and large files slow down repositories.

### 4. Log Files (May Contain PII)
- ❌ `*.log` files
- ❌ `run_output.txt`
- ❌ Any file containing user activity logs

**Why:** Logs may contain user data, IP addresses, and sensitive information.

### 5. User Data & Uploads
- ❌ `uploads/` directories
- ❌ `userdata/` directories
- ❌ Any directory containing user-generated content

**Why:** Contains PII and user-uploaded files.

---

## ✅ Files That SHOULD Be Committed

### Safe Configuration Files
- ✅ `appsettings.json` - Template with placeholder values
- ✅ `appsettings.template.json` - Example configuration
- ✅ `README.md` - Documentation
- ✅ Source code files (`.cs`, `.razor`, `.css`, etc.)
- ✅ Project files (`.csproj`, `.sln`)
- ✅ Documentation files (`.md`)

---

## 🔍 Pre-Commit Checklist

Before committing, run the safety check:

```powershell
.\check-before-commit.ps1
```

This script will:
- ✅ Check for large files
- ✅ Check for database files
- ✅ Check for sensitive configuration files
- ✅ Check for potential PII in files
- ✅ Check for log files

---

## 📋 Manual Verification Steps

### 1. Check What Will Be Committed

```bash
git status
git diff --cached
```

### 2. Review Each File

Look for:
- Database files (`.db`, `.sqlite`)
- Configuration files with real values
- Large files
- Log files
- User data directories

### 3. Verify .gitignore

Make sure `.gitignore` includes:
- `*.db`
- `appsettings.Development.json`
- `appsettings.Production.json`
- `*.log`
- Large file patterns

---

## 🛡️ Safe Configuration Pattern

### Use Template Files

Instead of committing real config files, use templates:

**appsettings.template.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=trustframe.db"
  }
}
```

**appsettings.Development.json** (NOT committed):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TrustFrame;User=admin;Password=REAL_PASSWORD_HERE"
  }
}
```

---

## 🚨 If You Accidentally Committed Sensitive Data

### 1. Remove from Git History

```bash
# Remove file from Git but keep locally
git rm --cached path/to/sensitive-file

# If already pushed, you may need to rewrite history
# WARNING: This rewrites history - coordinate with team
git filter-branch --force --index-filter \
  "git rm --cached --ignore-unmatch path/to/sensitive-file" \
  --prune-empty --tag-name-filter cat -- --all
```

### 2. Update .gitignore

Add the file pattern to `.gitignore` to prevent future commits.

### 3. Rotate Credentials

If you committed real credentials:
- Change all passwords
- Regenerate API keys
- Update connection strings
- Notify team members

---

## 📝 Best Practices

1. **Always run the safety check before committing:**
   ```powershell
   .\check-before-commit.ps1
   ```

2. **Use environment variables for secrets:**
   ```csharp
   var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
   ```

3. **Use User Secrets for development:**
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
   ```

4. **Review changes before committing:**
   ```bash
   git diff
   git status
   ```

5. **Use template files:**
   - Keep `appsettings.template.json` in the repo
   - Keep real config files local only

---

## 🔐 Security Reminders

- ⚠️ **Never commit real passwords or API keys**
- ⚠️ **Never commit database files with user data**
- ⚠️ **Never commit log files**
- ⚠️ **Always review what you're committing**
- ⚠️ **Use the safety check script before every commit**

---

## 📚 Additional Resources

- [GitHub: Removing sensitive data](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository)
- [.NET User Secrets](https://docs.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [OWASP: Secrets Management](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)

---

**Remember: Once committed to GitHub, data is in the history forever. Be careful!** 🛡️

