🎓STUDENT MANAGEMENT SYSTEM (.NET Core, SQL Server and API development)

 📌 Project Overview

This project is a Student Management System built using ASP.NET Core Web API. It provides CRUD operations for managing student records and uses JWT Authentication for securing endpoints.


🚀 Features

* Get all students
* Add new student
* Update student
* Delete student
* JWT Authentication
* Global Exception Handling (Middleware)
* Logging using ILogger
* Swagger API Documentation

 🏗️ Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication

 🧱 Architecture

* Controller Layer → Handles API requests
* Service Layer → Business logic
* Repository Layer → Database operations

🗄️ Database

Table: Students
Columns:

* Id
* Name
* Email
* Age
* Course
* CreatedDate

⚙️ Setup Instructions

1. Clone the repository
2. Open project in Visual Studio
3. Update connection string in `appsettings.json`
4. Run migrations:

   ```
   Add-Migration InitialCreate
   Update-Database
   ```
5. Run the project

🔐 Authentication

Login API:
POST /api/Auth/login

Use:

* username: admin
* password: password

After login, a JWT token is generated.
This token can be used in Authorization header as:

Authorization: Bearer <token>

🧪 Testing

Use Swagger UI:
[https://localhost:xxxx/swagger](https://localhost:xxxx/swagger)

Test all CRUD APIs.


 📌 Note

JWT Authentication is implemented. For easy testing in Swagger, the `[Authorize]` attribute can be toggled.

