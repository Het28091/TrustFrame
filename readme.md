# TrustFrame: A .NET Security Education Framework

## Project Overview

TrustFrame is a secure web application framework developed in .NET, designed to showcase both the exploitation and mitigation of the common security vulnerabilities identified by the OWASP Top 10. This framework serves as an educational tool and a practical reference for developers, security engineers, students, and organizations aiming to build secure .NET applications.

---

## Problem Statement

Modern web applications face significant security risks due to common vulnerabilities that are frequently exploited by attackers. The OWASP Top 10 highlights these critical vulnerabilities, which include issues like injection attacks, broken authentication, and sensitive data exposure. Despite the availability of security guidelines, many developers struggle to effectively integrate these protections into real-world applications, especially within the .NET ecosystem.

This gap leads to severe consequences such as data breaches, unauthorized access, and compromised application integrity. There is a lack of comprehensive, practical, and reusable reference implementations that demonstrate not only how these vulnerabilities can be exploited but also how to implement effective defenses against them. This project aims to fill that gap by providing a secure, extensible, and well-documented framework that educates users on secure coding practices while showcasing robust mitigation strategies for the OWASP Top 10 vulnerabilities.

---

## Key Features

- Secure authentication and authorization with role-based access controls.
- Protection against injection, cryptographic failures, broken access control, and other OWASP Top 10 risks.
- Toggleable vulnerability scenarios to demonstrate both insecure and secure states.
- Comprehensive logging and monitoring to detect and respond to security threats.
- Clean and extensible codebase leveraging modern .NET practices.
- Thorough documentation aimed at educating developers and teams on best security practices.

---

## Who Should Use This Project?

- **Developers and Security Professionals** seeking practical examples of secure coding in .NET.
- **Students and Educators** targeting hands-on learning about web application security.
- **Organizations and Teams** needing a benchmark or framework for secure application development.

---

## Getting Started

To get started with TrustFrame, please refer to the [**How to Run**](./HOW_TO_RUN.md) guide for detailed setup and installation instructions.

---

## Project Status

TrustFrame is currently in the initial development phase. The foundational architecture is complete, and the first vulnerability module (A03: Injection) has been implemented as an example. The next steps involve completing the remaining OWASP Top 10 modules and building out the user interface.

---

Thank you for exploring this project. Together, we can build safer applications and a more secure digital world.

## Technical Definition

This project is engineered as a robust, educational web application framework in .NET, purpose-built to both demonstrate and mitigate the OWASP Top 10 vulnerabilities. It follows modern software engineering and security best practices, providing clear technical patterns that can be directly adopted or extended for secure application development.

---

### Architecture Overview

- **Layered Architecture:**  
  Clean separation between presentation, business, and data access layers, aiding maintainability and enforcing the “principle of least privilege.”
- **Modular Design:**  
  Features are encapsulated as services or modules (e.g., authentication, access control, logging), making security configurations and extensions straightforward.
- **Toggle-able Security Scenarios:**  
  The framework allows toggling between secure and purposely vulnerable implementations, making it ideal for demonstration and training.

---

### Tech Stack & Justification

| Component        | Technology                         | Justification                                                                                   |
|------------------|------------------------------------|-------------------------------------------------------------------------------------------------|
| **Backend**      | .NET 10+ (ASP.NET Core)             | Modern, high-performance, cross-platform; excellent security features and community support.    |
|                  | C#                                 | Strong typing, mature IDE support, extensive libraries, and security-focused constructs.        |
|                  | Entity Framework Core              | Object-Relational Mapping with built-in protections against SQL injection.                      |
| **Frontend**     | ASP.NET Core Blazor         | Enables rich interactive UIs with C# instead of JavaScript.       |
|                  | (Optional) React/Angular           | Demonstrates secure API practices for decoupled frontends, familiar to many organizations.      |
| **Database**     | Microsoft SQL Server or SQLite | Robust, enterprise-grade RDBMSs with comprehensive security, encryption, and auditing features. |
| **Auth/Security**| ASP.NET Identity                   | Built-in best-practices for authentication, password hashing, and role management.              |
|                  | BCrypt, Data Protection APIs       | Industry-standard password hashing and easy-to-configure encryption for sensitive data.         |
| **Logging**      | Serilog or NLog                    | Structured, secure logging supporting audit trails and compliance.                              |
| **API Tools**    | Swagger/OpenAPI, Postman           | Facilitate API documentation, testing, and security verification.                               |
| **Testing**      | xUnit/NUnit, security scanners     | Comprehensive test coverage and automated vulnerability analysis.                               |
| **Dependency Mgmt.** | NuGet, OWASP Dependency-Check  | Ensures safe, up-to-date package management with regular security auditing.                     |

---

### Security-Driven Design Patterns

- **Input Validation & Output Encoding:**  
  Prevents injection attacks using Data Annotations, Fluent Validation, and parameterized queries.
- **Authentication & Authorization:**  
  Strong, role-based mechanisms provided by ASP.NET Identity.
- **Cryptography:**  
  Utilizes .NET's Data Protection APIs for secure storage and management of secrets.
- **Secure Defaults:**  
  All configurations prioritize security defaults—credential policies, session management, and error handling.
- **Comprehensive Logging:**  
  Monitors authentication attempts, administrative actions, and potential threats.

---

### Extensibility

- **Plug-and-Play Modules:**  
  Add or replace security features for other standards (e.g., SAML, OAuth).
- **Support for Multiple Frontends:**  
  Secure RESTful APIs enable integration with web, mobile, or third-party apps.

---

This technical foundation ensures the project is not only educational but also production-quality, reflecting industry-accepted security standards and patterns for .NET web applications.