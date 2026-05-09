# Student Management System
A RESTful API built with **ASP.NET Core 8**, **Entity Framework Core**, and **SQL Server** for managing student records. Includes JWT Authentication, Serilog logging, global exception handling, and Swagger documentation.

---

## Tech Stack

- ASP.NET Core 8 Web API
- Entity Framework Core 8 (SQL Server)
- JWT Authentication
- Serilog (Console + File logging)
- Swagger / OpenAPI
- Layered Architecture (Controller → Service → Repository)

---

## Project Structure

```
Students/
├── Controllers/
│   ├── AuthController.cs          # Login & JWT token generation
│   └── StudentsApiController.cs   # CRUD endpoints for students
├── Data/
│   └── AppDbContext.cs            # EF Core DB context
├── Middleware/
│   └── ExceptionMiddleware.cs     # Global exception handler
├── Migrations/                    # EF Core migrations
├── Models/
│   ├── Student.cs                 # Student entity
│   └── Department.cs              # Department entity
├── Repositories/
│   ├── IStudentRepository.cs
│   └── StudentRepository.cs
├── Services/
│   ├── IStudentService.cs
│   └── StudentService.cs
├── appsettings.json
└── Program.cs
```

---

## Prerequisites

Make sure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code
- [EF Core CLI Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

---

## Setup Steps

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/Students.git
cd Students
```

### 2. Configure the Database Connection

Open `appsettings.json` and update the connection string:

**Using Windows Authentication (Recommended):**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Using SQL Server Authentication:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
}
```

### 3. Configure JWT Settings

In `appsettings.json`, update the JWT section:

```json
"Jwt": {
  "Key": "ThisIsMySecretKeyForJwtToken123!",
  "Issuer": "StudentsApp",
  "Audience": "StudentsApp"
}
```

> ⚠️ Change the `Key` to a strong secret before deploying to production.

### 4. Install Dependencies

```bash
dotnet restore
```

### 5. Apply Database Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This will automatically create the `StudentDb` database and all required tables in SQL Server.

### 6. Run the Application

```bash
dotnet run
```

The API will start at:
- `https://localhost:7xxx/swagger` — Swagger UI
- `http://localhost:5xxx/swagger` — Swagger UI (HTTP)

---

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/login` | Login and get JWT token | ❌ No |

**Login Request Body:**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Login Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### Students

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/studentsapi` | Get all students | ✅ Yes |
| GET | `/api/studentsapi/{id}` | Get student by ID | ✅ Yes |
| POST | `/api/studentsapi` | Add new student | ✅ Yes |
| PUT | `/api/studentsapi/{id}` | Update student | ✅ Yes |
| DELETE | `/api/studentsapi/{id}` | Delete student | ✅ Yes |

**Student Request Body (POST/PUT):**
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "age": 21,
  "course": "Computer Science",
  "country": "India",
  "state": "Maharashtra",
  "departmentId": 1
}
```

---

## Using Swagger with JWT

1. Run the project and open Swagger UI at `/swagger`
2. Call `POST /api/auth/login` with username `admin` and password `admin123`
3. Copy the token from the response
4. Click the **Authorize 🔒** button at the top of Swagger
5. Enter: `Bearer <your-token>` and click **Authorize**
6. Now you can call all protected endpoints

---

## Database Schema

### Student Table

| Column | Type | Description |
|--------|------|-------------|
| id | int (PK) | Auto-increment primary key |
| name | nvarchar | Student full name |
| email | nvarchar | Student email address |
| age | int | Student age |
| course | nvarchar | Enrolled course |
| country | nvarchar | Country |
| state | nvarchar | State |
| departmentid | int (FK) | Foreign key to department |
| createddate | datetime | Record creation date |

### Department Table

| Column | Type | Description |
|--------|------|-------------|
| departmentid | int (PK) | Auto-increment primary key |
| departmentname | nvarchar | Department name |

---

## Logging

Logs are written to:
- **Console** — visible in terminal while running
- **File** — saved to `logs/log-YYYYMMDD.txt` (daily rolling)

---

## Default Credentials

> ⚠️ For demo purposes only. Replace with a proper user system before production.

| Username | Password |
|----------|----------|
| admin | admin123 |

---

## Troubleshooting

**"Login failed for user 'sa'"**
→ Switch to Windows Authentication in the connection string (use `Trusted_Connection=True`)

**"The name 'InitialCreate' is used by an existing migration"**
→ Run `dotnet ef migrations add UpdateSchema` instead

**"Could not connect to SQL Server"**
→ Make sure `SQL Server (MSSQLSERVER)` service is running in `services.msc`

---

## License

This project was built as part of a technical assessment for Zest India IT Pvt Ltd.
