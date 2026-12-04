# Student & Teacher Management

Full-stack React + ASP.NET Core Web API application using SQL Server and Entity Framework Core DB First.

## Requirements
- .NET 9 SDK
- SQL Server (LocalDB, Express, or Developer)
- SQL Server Management Studio
- Node.js 20+ and npm
- Visual Studio 2022 (ASP.NET and web development workload)

## 1. Create the database
Open `Database/schema.sql` in SSMS and execute it. This creates `StudentTeacherManagement`, `Users`, and `Records`. The SQL schema is the source of truth.

## 2. Configure the backend
Open `Backend/StudentTeacherManagement.API/appsettings.json`. Change `ConnectionStrings:DefaultConnection` for your SQL Server instance. For real deployments, move the JWT key and connection string to User Secrets or environment variables; do not commit secrets. Set a random JWT key of at least 32 characters using `Jwt__Key`.

From the API directory:
```bash
dotnet restore
dotnet build
dotnet run
```
Swagger is enabled in Development. The launch URL is printed by `dotnet run`. If using a different API URL, update the frontend `.env` file.

### EF Core DB First scaffolding
The checked-in `Models/User.cs`, `Models/ManagedRecord.cs`, and `Data/AppDbContext.cs` map to the supplied SQL schema. To regenerate from SQL Server after schema changes, install the EF CLI tool and run from the API directory:
```bash
dotnet tool install --global dotnet-ef --version 9.*
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.*
dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=StudentTeacherManagement;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models/Scaffolded --context-dir Data/Scaffolded --context AppDbContext --force
```
Review generated changes before replacing the curated context. Database schema changes must be made in SQL first. Never use EF migrations to create this database.

## 3. Run the frontend
```bash
cd Frontend/student-teacher-app
npm install
```
Copy `.env.example` to `.env` and set `VITE_API_BASE_URL` to the API URL plus `/api`, e.g. `https://localhost:7001/api`.
```bash
npm run dev
```
Open the Vite URL, normally `http://localhost:5173`.

## 4. Create accounts
Register a Teacher account first, then register Student accounts. Passwords are hashed by ASP.NET Core PasswordHasher. Email uniqueness is enforced by both service validation and SQL unique constraint.

## 5. Visual Studio / IIS Express
Open `Backend/StudentTeacherManagement.API/StudentTeacherManagement.API.csproj` in Visual Studio 2022. Select the IIS Express launch profile (or create one if absent), ensure the SQL connection string and JWT key are configured, then run. Update the frontend `.env` API base URL to the IIS Express HTTPS URL. Trust the local ASP.NET development certificate if prompted.

## 6. Tests
Backend:
```bash
dotnet test Backend/StudentTeacherManagement.Tests/StudentTeacherManagement.Tests.csproj
```
Frontend:
```bash
cd Frontend/student-teacher-app
npm test
```
Frontend production build:
```bash
npm run build
```

## Security notes
- JWT bearer authentication protects records and profile endpoints.
- Only Teacher role can POST, PUT, DELETE records; Student receives 403 from direct API attempts.
- Passwords are never stored in plain text.
- Keep JWT signing key and DB credentials out of source control.
- For production, use HTTPS, secure deployment secrets, rate limiting, audit logging, and a managed identity/secret store.
