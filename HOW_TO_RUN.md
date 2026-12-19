# Installation and operations

## Windows x64 package

1. Extract the entire archive into a writable local folder.
2. Keep `Model`, `wwwroot`, `Tutor.json` and the native runtime DLLs beside `TrustFrame.Course.exe`.
3. Start the executable from its directory and visit [the course](http://localhost:5186/).
4. Stop the console with Ctrl+C before replacing the application files.

The standalone Windows build includes the .NET runtime. Phone and tablet layouts can be previewed with browser device emulation. The server binds only to the local machine. A phone on the same Wi-Fi cannot open the PC’s localhost address.

## Source checkout

Use a .NET 10 SDK compatible with `global.json`. The setup script requires PowerShell and curl.exe. Run these commands at the repository root.

```powershell
.\prepare-model.ps1
dotnet restore
dotnet build -c Release --no-restore
dotnet run -c Release --no-build --project src/TrustFrame.Course
```

The model is required for the assistant. If you skip setup, other course activities still work. After downloading missing assets, rebuild and restart the application.

## Validation

Use Chrome and Node.js with npm. Keep the standalone course running in another window.

```powershell
npm ci
npm audit
npm test
dotnet package list --vulnerable --include-transitive
```

For targeted checks run `node tests/smoke.cjs`, `node tests/course.cjs` or `node tests/practice.cjs`. The tests expect port 5186 and open fresh browser profiles. They do not clear the learner’s profile.

## Package the standalone course

Start with an empty output directory to avoid stale static assets.

```powershell
dotnet publish src/TrustFrame.Course -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o release/TrustFrame
```

Distribute the complete output directory with the project license, startup instructions, [Apache 2.0 license](https://www.apache.org/licenses/LICENSE-2.0.txt), model attribution and the ONNX Runtime LICENSE and ThirdPartyNotices.txt from the restored NuGet package.

## Troubleshooting

| Symptom | Action |
| --- | --- |
| Port 5186 is already in use | Check whether your course is already running. Close your previous course console before launching another copy. |
| The assistant is unavailable | Check that both model files exist, then rerun setup, rebuild and restart. |
| Progress is missing | Use the same browser profile, hostname and port. Private browsing and storage restrictions can limit persistence. |
| A previous layout appears | Confirm the running executable is from the new folder and reload the page. |

## Optional developer projects

The standard course requires neither the API nor the Blazor lab host.

**Blazor labs** require a disposable isolated development environment, an HTTPS development certificate and explicitly enabled local labs. Set `ASPNETCORE_ENVIRONMENT=Development` and `EnableLocalLabs=true` in that isolated process and run `dotnet run --no-launch-profile --project src/TrustFrame.Web`. The lab host listens on HTTPS localhost port 7286. Use a fresh database. No seeded logins are provided. Configure Identity account confirmation separately if you need authenticated lab access.

**Sample API** requires HTTPS and an independently generated signing secret in `JwtSettings__SecretKey` supplied by a local secret manager. Use at least 32 random bytes encoded for configuration. Never commit the value. The sample endpoint requires a valid HS256 token matching the configured issuer and audience. The course does not issue tokens.
