# TrustFrame Project Context

## Project Identity
**Name:** TrustFrame (or .NET Secure Application Framework)  
**Purpose:** Educational and practical framework demonstrating OWASP Top 10 vulnerabilities and their mitigations in .NET  
**Type:** Web application framework / Security education tool

---

## Core Mission
This project serves as a comprehensive reference implementation that:
1. **Demonstrates** how OWASP Top 10 vulnerabilities can be exploited
2. **Mitigates** these vulnerabilities with secure coding practices
3. **Educates** developers, security professionals, and students on secure .NET development

---

## Key Problem Being Solved
- Gap between security guidelines and practical implementation
- Lack of comprehensive, reusable reference implementations for secure .NET applications
- Need for hands-on learning tools for web application security
- Consequences: data breaches, unauthorized access, compromised application integrity

---

## Architecture & Design Principles

### Architecture Style
- **Layered Architecture:** Clean separation between presentation, business, and data access layers
- **Modular Design:** Features encapsulated as services/modules (auth, access control, logging)
- **Toggle-able Security Scenarios:** Can switch between secure and vulnerable implementations for demonstration

### Design Patterns
- Input Validation & Output Encoding (prevents injection attacks)
- Authentication & Authorization (role-based access control)
- Cryptography (secure storage and secret management)
- Secure Defaults (security-first configurations)
- Comprehensive Logging (audit trails and threat monitoring)

---

## Technology Stack

### Backend
- **.NET 6+ (ASP.NET Core)** - Modern, cross-platform, high-performance
- **C#** - Strong typing, mature IDE support
- **Entity Framework Core** - ORM with SQL injection protections

### Frontend Options
- **ASP.NET Core MVC** - Traditional server-side rendering
- **Blazor** - .NET-based SPA framework
- **React/Angular** (Optional) - For decoupled frontends

### Database
- **Microsoft SQL Server** or **PostgreSQL** - Enterprise-grade RDBMS

### Security & Auth
- **ASP.NET Identity** - Authentication, password hashing, role management
- **BCrypt** - Password hashing
- **Data Protection APIs** - Encryption for sensitive data

### Logging & Monitoring
- **Serilog** or **NLog** - Structured logging for audit trails

### Development Tools
- **Swagger/OpenAPI** - API documentation
- **Postman** - API testing
- **xUnit/NUnit** - Testing frameworks
- **NuGet** - Package management
- **OWASP Dependency-Check** - Security auditing

---

## Key Features

1. **Secure Authentication & Authorization**
   - Role-based access controls (RBAC)
   - Strong password policies
   - Session management

2. **OWASP Top 10 Protection**
   - Injection attacks (SQL, NoSQL, Command, etc.)
   - Cryptographic failures
   - Broken access control
   - All other OWASP Top 10 risks

3. **Toggle-able Vulnerability Scenarios**
   - Switch between insecure and secure implementations
   - Ideal for demonstrations and training

4. **Comprehensive Logging & Monitoring**
   - Authentication attempts tracking
   - Administrative actions logging
   - Threat detection and response

5. **Clean & Extensible Codebase**
   - Modern .NET practices
   - Well-documented
   - Easy to extend

---

## Target Audience

1. **Developers & Security Professionals** - Practical secure coding examples
2. **Students & Educators** - Hands-on security learning
3. **Organizations & Teams** - Benchmark for secure development

---

## Extensibility Points

- **Plug-and-Play Modules:** Add/replace security features (SAML, OAuth, etc.)
- **Multiple Frontend Support:** Secure RESTful APIs for web, mobile, third-party apps
- **Modular Architecture:** Easy to add new security features or vulnerability demonstrations

---

## Project Status
**Current State:** Foundation implemented - solution structure, core domain models, database context, security services, and example vulnerability module created

**Completed:**
- ✅ Solution structure with 6 projects (Core, Infrastructure, Security, Shared, Web, Api)
- ✅ Test projects (Unit, Integration, Security)
- ✅ Core domain models and entities (BaseEntity, SecurityEvent, SecuritySetting)
- ✅ Enums (VulnerabilityType, SecurityMode, SecurityEventType)
- ✅ Interfaces (ISecurityModeService, ISecurityEventLogger, IRepository, IUnitOfWork)
- ✅ Database context with EF Core (ApplicationDbContext)
- ✅ Repository pattern implementation
- ✅ Unit of Work pattern
- ✅ Security mode service (toggle between vulnerable/secure modes)
- ✅ Security event logging service
- ✅ Example vulnerability module (A03: Injection) with vulnerable and secure implementations
- ✅ Build successful - all projects compile

**In Progress:**
- 🔄 Authentication/Authorization setup
- 🔄 Dependency injection configuration
- 🔄 Database migrations

**Next Steps:** See IMPLEMENTATION_PLAN.md for detailed roadmap

---

## OWASP Top 10 Coverage
The framework addresses all OWASP Top 10 (2021) vulnerabilities:
1. Broken Access Control
2. Cryptographic Failures
3. Injection
4. Insecure Design
5. Security Misconfiguration
6. Vulnerable and Outdated Components
7. Identification and Authentication Failures
8. Software and Data Integrity Failures
9. Security Logging and Monitoring Failures
10. Server-Side Request Forgery (SSRF)

---

## Security Best Practices Implemented

- Parameterized queries (prevents SQL injection)
- Input validation using Data Annotations and Fluent Validation
- Output encoding
- Secure password storage (hashing, not encryption)
- Role-based access control
- Secure session management
- Comprehensive error handling (without information leakage)
- Security-focused logging
- Dependency security auditing

---

## Notes for Future Development

- Framework should be production-quality, not just educational
- Code should reflect industry-accepted security standards
- Documentation should be thorough and educational
- Should serve as both a learning tool and a reference implementation
- Toggle feature allows switching between vulnerable and secure modes for demonstrations

---

## File Structure (Expected)
Based on the architecture, the project should likely include:
- `/src/` - Source code
- `/tests/` - Unit and integration tests
- `/docs/` - Additional documentation
- `/examples/` - Example implementations
- Configuration files (appsettings.json, etc.)
- Project files (.csproj, .sln)

---

*Last Updated: Based on readme.md analysis*
*Context maintained for AI assistant continuity*

