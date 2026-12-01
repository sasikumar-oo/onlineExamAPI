# Online Examination System – Backend API

ASP.NET Core Web API backend for the Online Examination Management System. This project provides API endpoints for examination administration, exam operations, answer submissions, results and file uploads.

## Technology Stack

- C#
- ASP.NET Core Web API
- .NET 8
- ADO.NET
- Microsoft.Data.SqlClient
- SQL Server
- Swagger / OpenAPI

## Project Structure

```text
OnlineExamApi/
├── OnlineExamApi/
│   ├── Controllers/
│   ├── Uploads/
│   ├── Program.cs
│   └── appsettings.json
│
├── OnlineExamDAL/
│   ├── BO/
│   └── DAL/
│
└── OnlineExamApi.sln
```

## Main Components

- **Controllers:** Handle incoming API requests.
- **Data Access Layer:** Manages database operations.
- **Business Objects:** Contains shared data models.
- **SQL Server:** Stores application data.

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or compatible IDE
- Microsoft SQL Server

### Setup

1. Clone the repository:

```bash
git clone https://github.com/sasikumar-oo/OnlineExamApi.git
```

2. Navigate to the project directory:

```bash
cd OnlineExamApi
```

3. Configure your SQL Server connection string using your local configuration.

4. Restore dependencies:

```bash
dotnet restore
```

5. Run the API:

```bash
dotnet run --project OnlineExamApi/OnlineExamApi.csproj
```

6. Open the Swagger URL displayed in the application output, if Swagger is enabled for the current environment.

## Database

The application uses SQL Server and database operations through the Data Access Layer.

The required database schema and stored procedures must be configured separately.

## Related Project

**Frontend:** [Online Examination System – Angular](https://github.com/sasikumar-oo/onlineExam)

## Developer

**Sasikumar D**

[GitHub Profile](https://github.com/sasikumar-oo)
