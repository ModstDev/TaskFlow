# TaskFlow

A full-stack task management application built with **ASP.NET Core Web API, Blazor, Entity Framework Core and Microsoft SQL Server**.

TaskFlow allows users to manage their personal tasks through a web interface, with authentication, task organization, filtering, sorting, and pagination.

## Features

### Authentication and Authorization
- User registration and login.
- JWT-based authentication.
- Refresh token rotation.
- Logout and refresh token revocation.
- Password hashing.
- Protected API endpoints.
- User-specific data access.

### Task Management
- Create, retrieve, update, and delete tasks.
- Update task status independently.
- Task priorities: Low, Medium, High, Urgent.
- Task statuses: Todo, In Progress, Completed.
- Optional due dates.
- Automatic creation and update timestamps.
- Search tasks by title or description.
- Filter by status and priority.
- Sort by creation date, due date, priority, or title.
- Pagination.

### Tags
- Create and retrieve tags.
- User-specific tags.
- Unique tag names per user.
- Many-to-many relationship between tasks and tags at the database level.

### Frontend
- Blazor Web App.
- Login and registration pages.
- Dashboard.
- Task management interface.
- Tag management interface.
- Integration with the backend through HTTP requests.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | Backend and REST API |
| Blazor | Frontend |
| Entity Framework Core | ORM and database access |
| Microsoft SQL Server 2022 | Relational database |
| Docker | Database containerization |
| JWT | Authentication |
| xUnit | Automated testing |
| SQLite | Integration test database |
| Swagger / OpenAPI | API documentation |

## Project Structure

```text
TaskFlow/
│
├── TaskFlow.Api/
│   ├── Controllers/
│   ├── DTOs/
│   │   ├── Auth/
│   │   ├── Tasks/
│   │   └── Tags/
│   ├── Entities/
│   ├── Data/
│   ├── Services/
│   ├── Infrastructure/
│   ├── Configuration/
│   ├── Migrations/
│   └── Program.cs
│
├── TaskFlow.Tests/
│   ├── Infrastructure/
│   ├── AuthIntegrationTests.cs
│   └── TaskIntegrationTests.cs
│
└── TaskFlow.Blazor/
    ├── Components/
    │   ├── Layout/
    │   └── Pages/
    ├── Models/
    ├── Services/
    ├── wwwroot/
    └── Program.cs
```

## Architecture

TaskFlow follows a layered approach to separate application responsibilities.

- **Controllers** – Handle HTTP requests and return HTTP responses.
- **Services** – Contain application and business logic.
- **Entities** – Represent database entities.
- **DTOs** – Define the data transferred between the client and API.
- **Data** – Contains the Entity Framework Core database context.
- **Infrastructure** – Contains supporting application infrastructure, including exception handling.
- **Blazor** – Provides the user interface and communicates with the API.

The frontend communicates with the backend through HTTP requests. The API handles authentication, validation, business logic, and database operations.

## Getting Started

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git
- An IDE such as Visual Studio or Visual Studio Code

### 1. Clone the repository

```bash
git clone https://github.com/ModstDev/TaskFlow
cd TaskFlow
```

### 2. Start SQL Server

Start your SQL Server Docker container:

```bash
docker start taskflow-sqlserver
```

If the container does not exist yet, create one using the SQL Server 2022 image and configure its password and port.

### 3. Configure the API

Configure the database connection string and JWT settings in the API configuration.

Example connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=TaskFlow;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```

Set a secure JWT signing secret in your development configuration or environment variables.

**Do not commit real database passwords or JWT secrets to source control.**

### 4. Apply database migrations

From the repository root:

```bash
dotnet ef database update --project TaskFlow.Api
```

### 5. Run the backend

```bash
dotnet run --project TaskFlow.Api --urls "http://localhost:5023"
```

The API will be available at:

```text
http://localhost:5023
```

### 6. Run the frontend

Open another terminal:

```bash
dotnet run --project TaskFlow.Blazor
```

The frontend uses the API base URL configured in its `appsettings.json`.

Open the URL printed in the terminal (the development configuration uses port `5080`).

## Running Tests

TaskFlow includes automated integration tests covering authentication and task management.

Run all tests from the repository root:

```bash
dotnet test TaskFlow.slnx
```

The integration tests use an SQLite in-memory database, allowing the API endpoints to be tested without requiring a running SQL Server instance.

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Authenticate a user |
| POST | `/api/auth/refresh` | Refresh authentication tokens |
| POST | `/api/auth/logout` | Revoke a refresh token |

### Tasks

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Retrieve tasks |
| GET | `/api/tasks/{id}` | Retrieve a specific task |
| POST | `/api/tasks` | Create a task |
| PUT | `/api/tasks/{id}` | Update a task |
| PATCH | `/api/tasks/{id}/status` | Update task status |
| DELETE | `/api/tasks/{id}` | Delete a task |

The task listing endpoint supports pagination, filtering, searching, and sorting.

### Tags

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tags` | Retrieve user tags |
| POST | `/api/tags` | Create a tag |

## Testing Coverage

The project contains 20 integration tests covering:

- User registration and validation.
- Duplicate account registration.
- Successful and unsuccessful authentication.
- Refresh token functionality.
- Authorization requirements.
- Task creation, retrieval, updating, and deletion.
- User data isolation.
- Task filtering and searching.
- Pagination and sorting.

## Purpose

TaskFlow was developed as a practical software engineering project to gain experience building a full-stack application using the .NET ecosystem.

The project focuses on backend development principles, REST API design, authentication, relational database modeling, dependency injection, asynchronous programming, Entity Framework Core, and integration testing.

