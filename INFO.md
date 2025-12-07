# Project File Information

This document provides a detailed description of each file and directory in the TrustFrame project.

## Root Directory

*   **`.editorconfig`**: This file defines and maintains consistent coding styles between different editors and IDEs.
*   **`.gitattributes`**: This is a Git configuration file that specifies attributes for paths.
*   **`.gitignore`**: This file specifies intentionally untracked files that Git should ignore.
*   **`appsettings.template.json`**: This is a template for the `appsettings.json` file, which contains configuration settings for the application.
*   **`ARCHITECTURE.md`**: This document provides a comprehensive overview of the project's architecture.
*   **`Directory.Build.props`**: This file is used to provide global properties for all projects in the solution.
*   **`global.json`**: This file is used to specify the .NET SDK version for the project.
*   **`GlobalSuppressions.cs`**: This file is used to suppress code analysis warnings.
*   **`HOW_TO_RUN.md`**: This document provides step-by-step instructions on how to set up and run the project locally.
*   **`readme.md`**: This is the main README file for the project, providing a high-level overview.
*   **`TrustFrame.slnx`**: This is a Solution Filter File, which is used to load only a subset of projects in the solution.

## `src` Directory

This directory contains all the source code for the application, divided into the following projects:

*   **`TrustFrame.Api`**: This project contains the RESTful API for the application.
*   **`TrustFrame.Core`**: This project contains the domain models, interfaces, and business logic for the application.
*   **`TrustFrame.Infrastructure`**: This project contains the data access layer, including the Entity Framework Core DbContext, repositories, and database migrations.
*   **`TrustFrame.Security`**: This project contains the security modules and vulnerability implementations.
*   **`TrustFrame.Shared`**: This project contains a shared utilities, DTOs, and constants.
*   **`TrustFrame.Web`**: This project contains the Blazor Web App, which is the main user interface for the application.
