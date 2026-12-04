# Student–Teacher Management System — WebApp2 (EF Core Code First)

This is a **separate WebApp2 copy** of the Student–Teacher Management application. It preserves the WebApp3 React UI and API behavior while using **Entity Framework Core Code First** for database creation and updates. It also includes a dedicated Selenium WebDriver end-to-end test project.

## Technology
- ASP.NET Core Web API (.NET 9), Entity Framework Core 9, SQL Server
- React + Vite + Axios
- JWT authentication and role-based authorization
- xUnit + Moq backend unit tests
- Jest + React Testing Library frontend tests
- Selenium WebDriver + xUnit browser tests

## Folder structure

```text
Backend/
  StudentTeacherManagement.API/       Web API, Code First entities, DbContext, migrations
  StudentTeacherManagement.Tests/     Backend unit tests (xUnit + Moq)
  StudentTeacherManagement.E2E.Tests/ Selenium browser tests (xUnit)
Frontend/student-teacher-app/         React application and Jest tests
Database/                             Reference SQL scripts (not the Code First workflow)
Documentation/                        Setup and API guides
```

## 1. Configure the database and JWT
1. Open `Backend/StudentTeacherManagement.API/appsettings.example.json`.
2. Copy it to `appsettings.json` in the same folder.
3. Set `ConnectionStrings:DefaultConnection` to your SQL Server connection string.
4. Replace `Jwt:Key` with a newly generated, private signing key (at least 32 random bytes). Do not commit `appsettings.json`.

Example local SQL Server connection string:

```json
"DefaultConnection": "Server=YOUR_SERVER;Database=StudentTeacherManagementWebApp2;Trusted_Connection=True;TrustServerCertificate=True;"
```

Use a **new database name** for WebApp2 so this Code First project cannot modify the WebApp3 database.

## 2. Create the database with EF Core Code First
Open a terminal in the repository root and run:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet restore .\StudentTeacherManagement.WebApp2.sln
dotnet ef database update --project .\Backend\StudentTeacherManagement.API --startup-project .\Backend\StudentTeacherManagement.API
```

The initial Code First migration is included in `Backend/StudentTeacherManagement.API/Migrations`. The C# entity classes and `AppDbContext.OnModelCreating` define the schema, keys, unique email index, role check constraint, relationship, delete behavior, and seed rows.

To practice the required migration commands:

```powershell
# After changing a C# entity or Fluent API mapping:
dotnet ef migrations add AddYourChange --project .\Backend\StudentTeacherManagement.API --startup-project .\Backend\StudentTeacherManagement.API

dotnet ef database update --project .\Backend\StudentTeacherManagement.API --startup-project .\Backend\StudentTeacherManagement.API

# Remove the most recent migration only if it has not been applied:
dotnet ef migrations remove --project .\Backend\StudentTeacherManagement.API --startup-project .\Backend\StudentTeacherManagement.API
```

`Database/schema.sql` and `Database/seed.sql` are retained as reference SQL scripts from the previous version. **Do not run them as the WebApp2 setup path**; use EF migrations.

## 3. Run the backend
Open the solution in Visual Studio 2022, set `StudentTeacherManagement.API` as startup project, select IIS Express, and run. Swagger is available at the IIS Express HTTPS URL plus `/swagger`.

The API uses the configured SQL Server database and JWT key. Keep the backend running while using the frontend or browser tests.

## 4. Run the React frontend
```powershell
cd .\Frontend\student-teacher-app
npm install
npm run dev
```

The API base URL is configured in `src/api.js` (default `https://localhost:44350/api`). If your IIS Express URL differs, update that value before starting Vite. If using the IIS Express HTTPS certificate, trust the local development certificate in Windows/browser. The frontend normally runs at `http://localhost:5173`.

## 5. Run automated tests

### Backend unit tests
```powershell
dotnet test .\Backend\StudentTeacherManagement.Tests\StudentTeacherManagement.Tests.csproj
```

### Frontend tests
```powershell
cd .\Frontend\student-teacher-app
npm test -- --runInBand
```

### Selenium end-to-end tests
Prerequisites: backend and frontend are running, the WebApp2 database has been migrated, Google Chrome is installed, and the frontend can reach the API.

In a second terminal:

```powershell
$env:E2E_BASE_URL = "http://localhost:5173"
dotnet test .\Backend\StudentTeacherManagement.E2E.Tests\StudentTeacherManagement.E2E.Tests.csproj
```

The Selenium suite covers four required flows: registration/login, teacher create-update-delete through the UI, student read-only access, and logout. Chrome runs headlessly. The test project uses Selenium.WebDriver and ChromeDriver NuGet packages.

## 6. Roles and security
- Both Students and Teachers can register and sign in.
- Students can view records only.
- Teachers can create, update, and delete records.
- The API enforces role authorization; hiding teacher controls in React is not the only security layer.
- Passwords are stored as ASP.NET Core PasswordHasher hashes.

The seeded demonstration users use a deliberately unusable placeholder password hash and are not login accounts. Register real test users through the application for interactive testing.

## Important separation note
WebApp2 and WebApp3 are separate project copies. Keep their connection strings pointed at different database names and use separate Git repositories/branches as required by your assignment. No WebApp3 files or database are modified by this WebApp2 package.
