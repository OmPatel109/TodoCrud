# Todo CRUD Application

A .NET Core Web API application for managing Todo items using Entity Framework Core.

## Features

- **CRUD Operations**: Add/Edit, Delete, GetById, GetForListing
- **Entity Framework Core**: Database-first approach with migrations
- **Swagger UI**: API documentation and testing interface
- **SQL Server**: Uses LocalDB for development

## Project Structure

```
TodoCrud/
├── Controllers/
│   └── TodoController.cs      # API endpoints
├── Data/
│   └── ApplicationDbContext.cs # EF DbContext
├── Models/
│   └── Todo.cs                # Todo entity model
├── Properties/
│   └── launchSettings.json    # Launch configuration
├── appsettings.json           # Configuration & connection string
└── Program.cs                 # Application entry point
```

## Todo Model Properties

- **ID**: Primary key (auto-generated)
- **Title**: Required, max 200 characters
- **Desc**: Optional, max 1000 characters
- **StartDate**: Required, DateTime
- **EndDate**: Required, DateTime
- **Status**: Required, max 50 characters
- **Priority**: Required, max 50 characters
- **TotalSpentTime**: Decimal value
- **AddDate**: Auto-set to current date/time

## Setup Instructions

### 1. Restore NuGet Packages
```bash
dotnet restore
```

### 2. Create Database Migration
```bash
dotnet ef migrations add InitialCreate
```

### 3. Apply Migration to Database
```bash
dotnet ef database update
```

### 4. Run the Application
```bash
dotnet run
```

The application will start on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger` or `https://localhost:5001/swagger`

## API Endpoints

### Get For Listing
- **GET** `/api/Todo/GetForListing`
- Returns all todos ordered by AddDate (newest first)

### Get By ID
- **GET** `/api/Todo/GetById/{id}`
- Returns a specific todo by ID

### Add/Edit Todo
- **POST** `/api/Todo/AddEdit`
- Body: Todo object (JSON)
- If ID is 0, creates a new todo
- If ID > 0, updates existing todo

### Delete Todo
- **DELETE** `/api/Todo/Delete/{id}`
- Deletes a todo by ID

## Connection String

The connection string is configured in `appsettings.json`:
```json
"ConnectionStrings": {
  "EmployeeAppCon": "Data Source=(localdb)\\ProjectModels;database=TodoCrudDB;Integrated Security=True;TrustServerCertificate=True"
}
```

## Example Todo JSON

```json
{
  "id": 0,
  "title": "Complete Project",
  "desc": "Finish the Todo application",
  "startDate": "2024-01-01T00:00:00",
  "endDate": "2024-01-31T23:59:59",
  "status": "In Progress",
  "priority": "High",
  "totalSpentTime": 0,
  "addDate": "2024-01-01T00:00:00"
}
```
