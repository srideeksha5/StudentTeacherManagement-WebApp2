# Visual Studio Setup

1. Install Visual Studio 2022 with ASP.NET and web development workload and .NET 9 SDK.
2. Open `StudentTeacherManagement.API.csproj`.
3. Configure SQL Server connection string and JWT signing key using User Secrets or environment variables.
4. Execute `Database/schema.sql` in SSMS.
5. Set API project as startup project.
6. Select IIS Express and run. Confirm Swagger loads.
7. Run React separately with `npm install` and `npm run dev`.
8. Set `VITE_API_BASE_URL` to the IIS Express API URL ending in `/api`.
