# How to Run TrustFrame Locally

This guide provides step-by-step instructions on how to set up and run the TrustFrame project on your local machine.

## Prerequisites

Before you begin, ensure you have the following installed:

*   [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (or the version specified in the `global.json` file)
*   [Git](https://git-scm.com/downloads/)
*   An IDE or code editor of your choice (e.g., [Visual Studio 2022](https://visualstudio.microsoft.com/vs/), [JetBrains Rider](https://www.jetbrains.com/rider/), or [Visual Studio Code](https://code.visualstudio.com/)).

## Setup and Installation

1.  **Clone the Repository:**

    Open your terminal or command prompt and clone the repository to your local machine:

    ```bash
    git clone <repository-url>
    cd <repository-directory>
    ```

2.  **Restore .NET Packages:**

    Restore all the necessary .NET packages for the solution:

    ```bash
    dotnet restore
    ```

3.  **Build the Solution:**

    Build the entire solution to ensure all projects compile correctly:

    ```bash
    dotnet build
    ```

4.  **Database Setup:**

    The project is configured to use SQLite for local development. The database will be created and seeded automatically the first time you run the application. However, if you need to recreate the database or apply new migrations, follow these steps:

    *   **Create a New Migration:**

        If you've made changes to the data models in the `TrustFrame.Core` project, you'll need to create a new migration. Run the following command from the root directory of the project:

        ```bash
        dotnet ef migrations add <YourMigrationName> --project src/TrustFrame.Infrastructure --startup-project src/TrustFrame.Web
        ```

    *   **Apply Migrations:**

        To apply any pending migrations and create or update the database, run the following command from the root directory:

        ```bash
        dotnet ef database update --project src/TrustFrame.Infrastructure --startup-project src/TrustFrame.Web
        ```

## Running the Application

1.  **Run the Web Application:**

    Navigate to the `src/TrustFrame.Web` directory and run the application:

    ```bash
    cd src/TrustFrame.Web
    dotnet run
    ```

2.  **Access the Application:**

    Once the application is running, open your web browser and navigate to the URL displayed in the console (usually `https://localhost:5001` or `http://localhost:5000`).

## Troubleshooting

*   **"Unable to retrieve project metadata" error:** If you encounter this error when running `dotnet ef` commands, make sure you are in the correct directory and that you are specifying the `--project` and `--startup-project` options correctly.
*   **"table ... already exists" error:** This error occurs when the database already exists but you are trying to apply a migration that creates the same tables. To fix this, you can either delete the existing database file (`trustframe.db` in the `src/TrustFrame.Web` directory) or use the `dotnet ef database drop` command.
*   **Build errors:** If you encounter build errors, make sure you have restored the .NET packages and that you have the correct .NET SDK version installed.