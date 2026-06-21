# Employee CRUD API

A clean and simple CRUD API built with .NET 8, EF Core, and SQLite for managing employee records.

## Features
- **Create**: Add new employees
- **Read**: Get all employees or filter by ID
- **Update**: Edit existing employee details
- **Delete**: Remove employee records
- **Local Database**: Automatic schema initialization with SQLite on startup

## API Endpoints
- `GET /api/employees` - Retrieve all employees
- `GET /api/employees/{id}` - Retrieve a specific employee by ID
- `POST /api/employees` - Create a new employee
- `PUT /api/employees/{id}` - Update an existing employee
- `DELETE /api/employees/{id}` - Delete an employee
