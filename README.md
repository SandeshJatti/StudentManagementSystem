Student Management System 

Overview

This is a RESTful Web API built using ASP.NET Core for managing student records.
It supports CRUD operations with JWT authentication, layered architecture, and SQL Server integration.

---

Features

* Get all students
* Get student by ID
* Add new student
* Update student
* Delete student
* JWT Authentication
* Global Exception Handling
* Swagger API Documentation

---

Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* Swagger (OpenAPI)

---

Project Structure

* Controllers
* Services
* Repositories
* Models
* DTOs
* Middleware

---

Setup Instructions

1. Clone the repository

```bash
git clone https://github.com/SandeshJatti/StudentManagementSystem.git
cd StudentManagementSystem
```

2. Update Database Connection

Edit `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

3. Run Migrations

```bash
dotnet ef database update
```

4. Run the project

```bash
dotnet run
```

---

Authentication

Login Endpoint:

```
POST /api/auth/login
```

Sample Request:

```json
{
  "username": "admin",
  "password": "1234"
}
```

Use Token:

Click Authorize in Swagger and enter:

```
Bearer YOUR_TOKEN
```

---

API Endpoints

| Method | Endpoint           |
| ------ | ------------------ |
| GET    | /api/students      |
| GET    | /api/students/{id} |
| POST   | /api/students      |
| PUT    | /api/students/{id} |
| DELETE | /api/students/{id} |

---

Output

Clean structured code
Secure APIs with JWT
Proper error handling

---

Author

Sandesh Jatti
