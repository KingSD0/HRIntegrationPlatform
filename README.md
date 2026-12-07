
# HR Integration Platform

A lightweight HR integration platform built with C# and .NET 10, designed to retrieve, transform and expose employee data from multiple external data sources.

The project demonstrates practical software integration principles, including REST API consumption, CSV processing, data mapping, data transformation and dependency injection.

## Features

- External REST API integration using HttpClient
- JSON deserialization into strongly typed DTOs
- CSV file processing using CsvHelper
- Data mapping and transformation
- Unified internal employee data model
- Asynchronous API communication
- Dependency injection
- RESTful API endpoints
- Manual API testing with Postman

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | REST API development |
| HttpClient | External API communication |
| CsvHelper | CSV file processing |
| LINQ | Data mapping and transformation |
| JSON | Data exchange |
| OpenAPI | API specification |
| Postman | API testing |
| Git & GitHub | Version control |

## Architecture

```mermaid
flowchart TD
    A[External REST API] --> C[HR Integration Service]
    B[CSV File] --> D[CSV Integration Service]
    C --> E[Data Mapping and Transformation]
    D --> E
    E --> F[Unified Employee Model]
    F --> G[Employees Controller]
    G --> H[API Consumer]
```

The application separates external data structures from its internal data model using dedicated DTOs and integration services.

This approach allows multiple data sources to be processed consistently while keeping integration logic separate from API controllers.

## Project Structure

```text
HRIntegrationPlatform/
├── Controllers/
│   └── EmployeesController.cs
├── DTOs/
│   ├── HrEmployeeDto.cs
│   └── CsvEmployeeDto.cs
├── Models/
│   └── Employee.cs
├── Services/
│   ├── HrIntegrationService.cs
│   └── CsvIntegrationService.cs
├── Data/
│   └── employees.csv
├── Program.cs
├── appsettings.json
└── README.md
```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/employees | Retrieve employees from an external REST API |
| GET | /api/employees/csv | Retrieve employees from a CSV file |

## Example Response

Both integration services return employee data using the same internal structure.

```json
{
  "externalId": 101,
  "fullName": "John Smith",
  "email": "john@example.com",
  "department": "IT"
}
```

## Data Mapping and Transformation

External data sources may use different structures and field names.

The application transforms these structures into a unified employee model.

| External Field | Internal Field |
|---|---|
| Id | ExternalId |
| FirstName + LastName | FullName |
| Email | Email |
| Company.Department or Department | Department |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- Visual Studio or Visual Studio Code
- Postman (optional)

### Installation

Clone the repository:

```bash
git clone https://github.com/KingSD0/HRIntegrationPlatform.git
```

Navigate to the project directory:

```bash
cd HRIntegrationPlatform
```

Restore dependencies:

```bash
dotnet restore
```

Run the application:

```bash
dotnet run
```

Use the localhost URL displayed in the terminal to access the API endpoints.

## API Testing

Both integration endpoints have been manually tested using Postman.

| Integration | HTTP Status | Result |
|---|---|---|
| REST API | 200 OK | Passed |
| CSV | 200 OK | Passed |

## Development Roadmap

### Completed

- [x] ASP.NET Core Web API setup
- [x] REST API integration
- [x] JSON deserialization
- [x] DTO implementation
- [x] Data mapping and transformation
- [x] Dependency injection
- [x] CSV integration
- [x] Postman API testing
- [x] Git version control

### Planned

- [ ] SFTP integration using SSH.NET
- [ ] Database persistence with Entity Framework Core
- [ ] SQL Server integration
- [ ] Incremental data synchronization
- [ ] Upsert and duplicate prevention
- [ ] Idempotent processing
- [ ] Retry policies and exponential backoff
- [ ] Structured logging with Serilog
- [ ] Monitoring and alerting
- [ ] Background workers
- [ ] Unit and integration testing
- [ ] Docker containerization
- [ ] CI/CD using GitHub Actions

## Project Objective

This project was created to develop practical experience in software integration engineering and demonstrate how different external systems and data formats can be connected through a unified application architecture.

The current version is a proof of concept that uses simulated employee data. Production authentication, database persistence and automated synchronization are planned extensions.

## Author

**Shailo Douglas**

Software Engineer | C# | .NET | Software Integration

GitHub: [KingSD0](https://github.com/KingSD0)
