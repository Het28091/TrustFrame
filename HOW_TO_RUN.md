# How to Run TrustFrame Locally

TrustFrame is an educational .NET security framework designed to teach the OWASP Top 10 (2025) vulnerabilities through detailed explanations, code examples, and best practices.

## Prerequisites

Before you begin, ensure you have the following installed:

*   [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
*   [Entity Framework Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (Run `dotnet tool install --global dotnet-ef`)
*   An IDE like Visual Studio 2022, JetBrains Rider, or VS Code.

## Setup and Installation

1.  **Clone the Repository:**
    ```bash
    git clone <repository-url>
    cd TrustFrame
    ```

2.  **Restore and Build:**
    ```bash
    dotnet restore
    ```

3.  **Database Initialization:**
    The project uses a file-based SQLite database. To ensure everything is synchronized:
    ```bash
    cd src/TrustFrame.Web
    dotnet ef database update
    ```
    
    This will create the database file (`trustframe.db`) in the project directory if it doesn't exist.

4.  **Run the Application:**
    ```bash
    dotnet run
    ```

5.  **Access the Application:**
    - The application will start on `https://localhost:5001` (or the port shown in the console)
    - Open your browser and navigate to the URL
    - You may need to accept the self-signed certificate warning for HTTPS

## First-Time Setup

1. **Register a New Account:**
   - Click on "Register" in the navigation menu
   - Create a new user account with a strong password
   - Log in with your new credentials

2. **Admin Access (Optional):**
   - To access the Admin Panel, you need to have the "Admin" role
   - You can manually add the admin role to your user in the database, or
   - Use the seed data if available (check the project documentation)

## Exploring the Application

### Home Page
- Overview of the framework and features
- Quick access to vulnerability labs and security dashboard

### Vulnerability Labs
- Navigate to `/vulnerabilities` to see all 10 OWASP Top 10 (2025) labs
- Each lab provides:
  - Detailed vulnerability explanations
  - How it works (technical details)
  - Common attack scenarios
  - Real-world impact
  - Prevention strategies and mitigations
  - Code examples (vulnerable vs secure)
  - Best practices and recommendations

### Security Dashboard
- Navigate to `/dashboard` to learn about:
  - Security monitoring concepts
  - What should be logged
  - Best practices for security logging
  - Incident response strategies

### Admin Panel
- Navigate to `/admin` (requires Admin role)
- Toggle security modes between vulnerable and secure implementations
- Monitor system status and security events

## Project Structure

```
TrustFrame/
├── src/
│   ├── TrustFrame.Web/          # Blazor Server application
│   ├── TrustFrame.Core/          # Core domain models and interfaces
│   ├── TrustFrame.Security/      # Security services and vulnerability demos
│   └── TrustFrame.Infrastructure/ # Data access layer (EF Core)
├── README.md                      # Project overview
├── HOW_TO_RUN.md                 # This file
└── .gitignore                    # Git ignore rules
```

## Troubleshooting

### Database Issues
- If you encounter database errors, delete the `trustframe.db` file and run `dotnet ef database update` again
- Ensure SQLite is properly installed and accessible

### Port Already in Use
- If port 5001 is already in use, the application will automatically use another port
- Check the console output for the actual URL

### Certificate Issues
- For local development, you may need to trust the development certificate:
  ```bash
  dotnet dev-certs https --trust
  ```

### Build Errors
- Ensure you have .NET 10.0 SDK installed
- Run `dotnet clean` and `dotnet restore` to refresh dependencies
- Check that all NuGet packages are restored

## Development Notes

- **Security Modes**: The application supports toggling between vulnerable and secure modes via the Admin Panel
- **Database**: Uses SQLite for development. For production, consider using SQL Server or PostgreSQL
- **Logging**: Security events are logged to the database and can be viewed in the Security Dashboard
- **Authentication**: Uses ASP.NET Core Identity for user management

## Next Steps

1. Explore the vulnerability labs to understand each OWASP Top 10 risk
2. Review the code examples to see vulnerable vs secure implementations
3. Learn about security best practices and mitigation strategies
4. Use the framework as a reference for building secure .NET applications

## Support

For issues, questions, or contributions, please open an issue on GitHub.

---

**⚠️ Important**: This framework is for educational purposes only. Never deploy vulnerable code to production systems.
