# Repository Pattern in ASP.NET Core Web API

A learning project that demonstrates how to implement the **Repository Pattern** in an ASP.NET Core Web API using **Entity Framework Core** for database access.

## 📌 About the Project

The Repository Pattern separates the application's data-access logic from the rest of the application.

Instead of writing Entity Framework Core database operations directly inside controllers, the controller communicates with a repository. The repository is responsible for interacting with `DbContext`.

### Request Flow

```text
Client
  ↓
Controller
  ↓
IEmployeeRepository
  ↓
EmployeeRepository
  ↓
AppDbContext
  ↓
Entity Framework Core
  ↓
SQL Server Database