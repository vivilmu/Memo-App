# Memo App Backend

(Still On-Progress ) 

This repository contains the backend service for a Memo application, built with .NET 8 and ASP.NET Core. It follows a clean architecture pattern to separate concerns and create a maintainable and scalable system.

The backend is currently under active development. The main focus at this stage is building the core backend architecture, database integration, authentication, and REST API services.

The complete application will consist of:
* Backend API using **ASP.NET Core (.NET 8)**
* Mobile application using **Flutter**
* Web application using **React.js**

## Architecture

The solution is structured using a layered architecture:

*   **`MemoApp.Domain`**: The core of the application, containing the domain entities (`User`, `MemoList`) and business rules. It has no dependencies on other layers.
*   **`MemoApp.Application`**: Contains the application logic, services, DTOs (Data Transfer Objects), and interfaces for repositories. It orchestrates the domain entities to perform business operations.
*   **`MemoApp.Infrastructure`**: Implements the interfaces defined in the Application layer. It handles data persistence using Entity Framework Core with a PostgreSQL provider, implements repositories, and manages dependency injection.
*   **`MemoApp.API`**: The presentation layer, which exposes the application's functionality through a RESTful API. It handles HTTP requests and responses and depends on the Application and Infrastructure layers for its operations.

## Features

*   **User Management**:
    *   Create a new user.
    *   Update an existing user's details.
    *   Delete a user.
*   **Memo Management**:
    *   Create, update, and retrieve memos (endpoints and full implementation are in progress).
*   **Database Persistence**:
    *   Uses Entity Framework Core with PostgreSQL for data storage.
    *   Includes database migrations to manage schema changes.

## Tech Stack

*   **.NET 8**
*   **ASP.NET Core 8** for building the REST API.
*   **Entity Framework Core 8** as the Object-Relational Mapper (ORM).
*   **PostgreSQL** as the database.
*   **Swagger/OpenAPI** for API documentation and testing.

## Getting Started

Follow these instructions to get a copy of the project up and running on your local machine for development and testing purposes.

### Prerequisites

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (specifically version `8.0.419` or later, as defined in `global.json`).
*   A running instance of [PostgreSQL](https://www.postgresql.org/download/).

### Installation

1.  **Clone the repository:**
    ```sh
    git clone https://github.com/vivilmu/memo-app.git
    cd memo-app/backend
    ```

2.  **Configure the database connection:**
    Update the connection string in `MemoApp.API/appsettings.json` to point to your local PostgreSQL instance.

    ```json
    "DbContextSettings": {
      "postgresql": {
        "MemoDatabase": "Host=localhost;Port=5432;Username=YOUR_USERNAME;Password=YOUR_PASSWORD;Database=MemoAppDb;"
      }
    }
    ```

3.  **Restore dependencies:**
    Navigate to the `backend` directory and run:
    ```sh
    dotnet restore
    ```

4.  **Apply database migrations:**
    This command will create the database and apply the necessary tables based on the EF Core migrations.
    ```sh
    dotnet ef database update --project MemoApp.Infrastructure --startup-project MemoApp.API
    ```

5.  **Run the application:**
    ```sh
    dotnet run --project MemoApp.API
    ```
    The API will be available at `http://localhost:5113`. You can access the Swagger UI for interactive API documentation at `http://localhost:5113/swagger`.

## API Endpoints

The following endpoints are available for user management:

*   **`POST /create-user`**: Creates a new user.
    *   **Body:**
        ```json
        {
          "username": "testuser",
          "name": "Test User",
          "password": "password123",
          "userRole": "user"
        }
        ```

*   **`POST /update-user`**: Updates an existing user's information.
    *   **Body:**
        ```json
        {
          "username": "testuser",
          "name": "Test User Updated",
          "password": "newpassword123"
        }
        ```

*   **`POST /delete-user`**: Deletes a user by their username.
    *   **Body:**
        ```json
        {
          "username": "testuser"
        }
