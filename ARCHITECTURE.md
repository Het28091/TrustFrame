# TrustFrame - Comprehensive Architecture Design

## Vision
A production-ready, reusable security framework that serves as both an educational tool and a practical foundation for building secure .NET applications. Not just a demo - a real, extensible framework that developers can learn from AND use.

---

## Core Value Propositions

### 1. **Reusable Security Components**
- Drop-in security modules that can be used in any .NET project
- Pre-configured secure defaults
- Extensible authentication/authorization system

### 2. **Interactive Learning Platform**
- Real-time vulnerability demonstrations
- Side-by-side comparison of vulnerable vs secure code
- Interactive exploit playground (sandboxed)

### 3. **Security Testing Framework**
- Built-in security test scenarios
- Automated vulnerability scanning integration
- Penetration testing utilities

### 4. **Production-Ready Foundation**
- Clean architecture
- Comprehensive logging and monitoring
- Admin dashboard for security management
- API-first design

---

## Solution Structure

```
TrustFrame/
├── src/
│   ├── TrustFrame.Web/              # Blazor Server UI (Main Application)
│   ├── TrustFrame.Api/              # RESTful API (for external integrations)
│   ├── TrustFrame.Core/             # Domain models, interfaces, business logic
│   ├── TrustFrame.Infrastructure/   # Data access, external services, EF Core
│   ├── TrustFrame.Security/         # Security modules, vulnerability implementations
│   └── TrustFrame.Shared/           # Shared utilities, DTOs, constants
│
├── tests/
│   ├── TrustFrame.UnitTests/        # Unit tests
│   ├── TrustFrame.IntegrationTests/ # Integration tests
│   └── TrustFrame.SecurityTests/    # Security-specific tests
│
├── docs/
│   ├── setup/                       # Setup guides
│   ├── vulnerabilities/             # Detailed vulnerability documentation
│   └── api/                         # API documentation
│
├── scripts/                         # Database migrations, setup scripts
└── docker/                          # Docker configurations
```

---

## Project Breakdown

### 1. TrustFrame.Core
**Purpose:** Domain layer - business logic, entities, interfaces

**Key Components:**
- Domain entities (User, Role, SecurityEvent, VulnerabilityDemo, etc.)
- Repository interfaces
- Service interfaces
- Domain events
- Value objects
- Enums (VulnerabilityType, SecurityMode, etc.)

### 2. TrustFrame.Infrastructure
**Purpose:** Data access and external integrations

**Key Components:**
- EF Core DbContext and configurations
- Repository implementations
- Identity configuration
- Database migrations
- Email service (for 2FA, notifications)
- File storage service
- External API clients

### 3. TrustFrame.Security
**Purpose:** Security modules and vulnerability implementations

**Structure:**
```
TrustFrame.Security/
├── Vulnerabilities/
│   ├── A01_BrokenAccessControl/
│   │   ├── Vulnerable/
│   │   ├── Secure/
│   │   └── DemoController.cs
│   ├── A02_CryptographicFailures/
│   ├── A03_Injection/
│   ├── A04_InsecureDesign/
│   ├── A05_SecurityMisconfiguration/
│   ├── A06_VulnerableComponents/
│   ├── A07_AuthenticationFailures/
│   ├── A08_SoftwareDataIntegrity/
│   ├── A09_SecurityLoggingFailures/
│   └── A10_SSRF/
├── Services/
│   ├── SecurityModeService.cs      # Toggle between vulnerable/secure
│   ├── VulnerabilityScanner.cs     # Scan for vulnerabilities
│   └── SecurityEventLogger.cs      # Security event logging
└── Middleware/
    ├── SecurityHeadersMiddleware.cs
    ├── VulnerabilityInjectionMiddleware.cs
    └── SecurityMonitoringMiddleware.cs
```

### 4. TrustFrame.Web (Blazor Server)
**Purpose:** Main user interface and interactive demonstrations

**Key Features:**
- Modern, responsive UI (using MudBlazor or similar)
- Interactive vulnerability playground
- Security dashboard
- Admin panel
- Real-time security event monitoring
- Code comparison viewer (vulnerable vs secure)
- Exploit simulator

**Pages:**
- Home/Dashboard
- Vulnerability Labs (10 labs, one per OWASP Top 10)
- Security Dashboard (monitoring, logs, alerts)
- Admin Panel (user management, security settings)
- Documentation
- API Explorer

### 5. TrustFrame.Api
**Purpose:** RESTful API for external integrations

**Features:**
- RESTful endpoints
- JWT authentication
- Swagger/OpenAPI documentation
- Rate limiting
- API versioning
- CORS configuration

---

## OWASP Top 10 Implementation Plan

### A01: Broken Access Control
**Vulnerable:** Direct object references, missing authorization checks, privilege escalation
**Secure:** Role-based authorization, resource-level permissions, proper access control checks
**Demo:** User profile access, admin functions, file downloads

### A02: Cryptographic Failures
**Vulnerable:** Plain text passwords, weak encryption, exposed secrets
**Secure:** BCrypt hashing, AES encryption, secure key management
**Demo:** Password storage, credit card data, API keys

### A03: Injection
**Vulnerable:** SQL injection, NoSQL injection, Command injection, LDAP injection
**Secure:** Parameterized queries, input validation, output encoding
**Demo:** Search functionality, user input forms, command execution

### A04: Insecure Design
**Vulnerable:** Missing security controls, flawed business logic
**Secure:** Threat modeling, secure design patterns, security by design
**Demo:** Business logic flaws, missing rate limits, insecure workflows

### A05: Security Misconfiguration
**Vulnerable:** Default credentials, exposed debug info, unnecessary features
**Secure:** Secure defaults, minimal attack surface, proper configuration
**Demo:** Debug endpoints, default accounts, exposed error messages

### A06: Vulnerable and Outdated Components
**Vulnerable:** Old dependencies with known CVEs
**Secure:** Dependency scanning, regular updates, vulnerability monitoring
**Demo:** Dependency checker, CVE scanner, update notifications

### A07: Identification and Authentication Failures
**Vulnerable:** Weak passwords, session fixation, credential stuffing
**Secure:** Strong password policies, MFA, secure session management
**Demo:** Login system, password reset, session management

### A08: Software and Data Integrity Failures
**Vulnerable:** Unsigned updates, insecure CI/CD, compromised dependencies
**Secure:** Code signing, secure pipelines, dependency verification
**Demo:** Update mechanism, CI/CD security, package integrity

### A09: Security Logging and Monitoring Failures
**Vulnerable:** Missing logs, insufficient monitoring, no alerting
**Secure:** Comprehensive logging, real-time monitoring, alerting
**Demo:** Security event logging, intrusion detection, alert system

### A10: Server-Side Request Forgery (SSRF)
**Vulnerable:** Unvalidated URLs, internal network access
**Secure:** URL validation, allowlists, network segmentation
**Demo:** URL fetcher, webhook handler, internal service calls

---

## Security Toggle System

### Implementation Strategy
```csharp
public enum SecurityMode
{
    Vulnerable,    // Intentionally insecure for demonstration
    Secure,        // Production-ready secure implementation
    Hybrid         // Mix of both (for comparison)
}

public interface ISecurityModeService
{
    SecurityMode GetMode(VulnerabilityType vulnerability);
    void SetMode(VulnerabilityType vulnerability, SecurityMode mode);
    bool IsSecureMode(VulnerabilityType vulnerability);
}
```

**Storage:** Configuration file or database
**UI Control:** Admin panel toggle switches
**Runtime:** Middleware and service injection

---

## Database Schema

### Core Tables
- **Users** (ASP.NET Identity)
- **Roles** (ASP.NET Identity)
- **SecurityEvents** (audit log)
- **VulnerabilityDemos** (demo data)
- **SecuritySettings** (configuration)
- **ApiKeys** (API authentication)
- **SecurityAlerts** (monitoring)

### Security-Specific Tables
- **AccessControlLogs** (A01)
- **EncryptedData** (A02)
- **InjectionAttempts** (A03)
- **AuthenticationAttempts** (A07)
- **SSRFRequests** (A10)

---

## Technology Stack (Finalized)

### Backend
- **.NET 8** (latest LTS)
- **ASP.NET Core** (Web API + Blazor Server)
- **Entity Framework Core 8**
- **ASP.NET Identity**
- **Serilog** (structured logging)
- **FluentValidation** (input validation)
- **MediatR** (CQRS pattern)

### Frontend
- **Blazor Server** (main UI)
- **MudBlazor** (UI component library)
- **SignalR** (real-time updates)

### Database
- **SQL Server** (primary)
- **SQLite** (for development/demos)

### Security
- **BCrypt.Net** (password hashing)
- **Microsoft.AspNetCore.DataProtection** (encryption)
- **JWT Bearer** (API authentication)
- **Rate limiting middleware**

### Testing
- **xUnit** (unit tests)
- **Moq** (mocking)
- **FluentAssertions** (assertions)
- **Testcontainers** (integration tests)

### DevOps
- **Docker** (containerization)
- **GitHub Actions** (CI/CD)

---

## Key Features Implementation

### 1. Interactive Vulnerability Playground
- Live code editor (Monaco Editor)
- Exploit simulator
- Real-time feedback
- Code comparison (vulnerable vs secure)

### 2. Security Dashboard
- Real-time security events
- Threat detection alerts
- User activity monitoring
- Vulnerability status overview
- Security metrics and charts

### 3. Admin Panel
- User management
- Role management
- Security mode toggles
- Configuration management
- Security event viewer
- System health monitoring

### 4. API Documentation
- Swagger UI
- Interactive API explorer
- Security testing endpoints
- Postman collection export

### 5. Educational Content
- Vulnerability explanations
- Exploit walkthroughs
- Secure coding guidelines
- Best practices
- Code examples

---

## Security Considerations

### For the Framework Itself
- All vulnerable code is clearly marked and isolated
- Vulnerable mode only works in development/demo environments
- Production deployments default to secure mode
- Security warnings in UI when vulnerable mode is active
- Audit logging of all security mode changes

### For Production Use
- All security modules are production-ready
- Comprehensive input validation
- Rate limiting
- CORS configuration
- Security headers
- HTTPS enforcement
- Secure cookie settings

---

## Extensibility Points

1. **Custom Vulnerability Modules:** Easy to add new vulnerability demonstrations
2. **Authentication Providers:** Support for OAuth, SAML, etc.
3. **Database Providers:** Support for PostgreSQL, MySQL, etc.
4. **Frontend Frameworks:** API supports any frontend
5. **Logging Providers:** Pluggable logging (Serilog, NLog, etc.)
6. **Notification Systems:** Email, SMS, Slack integrations

---

## Implementation Phases

### Phase 1: Foundation (Current)
- Project structure
- Core domain models
- Database setup
- Basic authentication

### Phase 2: Security Modules
- Implement all 10 OWASP Top 10 modules
- Toggle system
- Basic UI

### Phase 3: Advanced Features
- Security dashboard
- Admin panel
- API endpoints
- Documentation

### Phase 4: Polish & Production
- Testing
- Performance optimization
- Comprehensive documentation
- Deployment guides

---

## Success Metrics

1. **Usability:** Can be set up and running in < 10 minutes
2. **Educational Value:** Clear demonstrations of all OWASP Top 10
3. **Reusability:** Components can be extracted and used independently
4. **Production Ready:** Can be deployed to production with secure defaults
5. **Maintainability:** Clean code, well-documented, testable

---

*This architecture provides a solid foundation for building a truly useful, production-ready security framework.*

