# Local verification and changes

.NET 9 SDK, Visual Studio, SQL Server and Node are required. Use a separate database for each application. Open the API project directory in PowerShell and run:

```powershell
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)))
dotnet restore
dotnet build
```

Set `ConnectionStrings:DefaultConnection` using user secrets if the LocalDB default is unsuitable. Run `dotnet ef database update` (or Update-Database in Visual Studio) to apply existing migrations.

Select IIS Express in Visual Studio (HTTPS port 44350). In Frontend/student-teacher-app copy .env.example to .env, then run `npm ci`, `npm run build`, `npm test`, `npm run dev`. For the Project launch profile change VITE_API_BASE_URL to https://localhost:58815/api. Run `dotnet test Backend/StudentTeacherManagement.Tests` from the repository root.

With both applications running against a dedicated test database, run `dotnet test Backend/StudentTeacherManagement.E2E.Tests`. Chrome must be available. E2E_BASE_URL defaults to http://localhost:5173.

## Static compliance and limitations

| Requirement | Evidence | Status |
|---|---|---|
| EF approach | Data/AppDbContext.cs, Database scripts, Migrations | Preserved; database not executed |
| CRUD, Moq, invalid input, exceptions | Services/RecordRepository.cs, Services/Services.cs, RecordServiceTests.cs | Added; not executed |
| Role enforcement | RecordsController.cs, AuthorizationMetadataTests.cs | Metadata tested in source; HTTP 401/403 integration not implemented |
| React success/failure and role UI | App.test.jsx, RecordList.test.jsx, api.test.js | Added; not executed; not exhaustive |
| JWT and configuration | Program.cs, appsettings.json, .env.example | Updated; local secret required |
| IIS Express | Properties/launchSettings.json | Existing; not executed |
| Git workflow | Existing documentation | Not executed |

Selenium: four existing scenarios retained and teacher login, token presence, unique record names and logout checks added; not executed.

No .NET SDK is available in the editing environment. npm offline installation could not resolve uncached dependencies. No build or test pass is claimed. Existing account tests remain; full requested account and frontend CRUD test expansion and HTTP integration tests remain outstanding. See original Documentation directory for architecture and API details.
