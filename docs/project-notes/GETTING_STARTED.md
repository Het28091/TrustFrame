# 🚀 Getting Started with TrustFrame

## For New Users - Run This Project in Minutes!

### Step 1: Install .NET SDK

Download and install .NET 10.0 SDK from:
**https://dotnet.microsoft.com/download**

Verify installation:
```bash
dotnet --version
```
Should show: `10.0.x` or higher

---

### Step 2: Clone the Repository

```bash
git clone https://github.com/yourusername/TrustFrame.git
cd TrustFrame
```

---

### Step 3: Run the Application

```bash
cd src/TrustFrame.Web
dotnet run
```

**That's it!** The application will:
- ✅ Automatically restore NuGet packages
- ✅ Create the database (SQLite)
- ✅ Initialize security settings
- ✅ Start the web server

---

### Step 4: Open in Browser

Look for this in the terminal output:
```
Now listening on: http://localhost:5085
```

**Open that URL in your browser!**

---

## What You'll See

1. **Home Page** - Project overview and features
2. **Vulnerability Labs** - 10 OWASP Top 10 demonstrations
3. **Security Dashboard** - Real-time monitoring
4. **Admin Panel** - Configure security settings

---

## No Configuration Needed!

- ✅ Database creates automatically
- ✅ No connection strings to configure
- ✅ No environment setup required
- ✅ Works out of the box

---

## Common Issues

### "dotnet: command not found"
- Install .NET SDK: https://dotnet.microsoft.com/download
- Restart your terminal after installation

### "Port already in use"
```bash
dotnet run --urls "http://localhost:5000"
```

### "Build failed"
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### "Database error"
The database auto-creates on first run. If you see errors:
```bash
# Delete and let it recreate
Remove-Item src/TrustFrame.Web/trustframe.db -ErrorAction SilentlyContinue
dotnet run
```

---

## Next Steps

1. ✅ **Explore the UI** - Navigate through all pages
2. ✅ **Check Vulnerability Labs** - See OWASP Top 10 demonstrations
3. ✅ **Visit Admin Panel** - Configure security settings
4. ✅ **View Dashboard** - Monitor security events

---

## Need Help?

- 📖 [HOW_TO_RUN.md](HOW_TO_RUN.md) - Detailed run instructions
- 📖 [SETUP.md](SETUP.md) - Setup guide
- 📖 [ARCHITECTURE.md](ARCHITECTURE.md) - Understand the architecture

---

**Welcome to TrustFrame! Start exploring secure coding practices! 🛡️**

