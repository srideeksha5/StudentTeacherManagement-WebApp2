# WebApp2 Database Setup — EF Core Code First

WebApp2 uses Code First. C# entity classes and Fluent API configuration in `Data/AppDbContext.cs` are the source of truth for the database schema.

1. Create `Backend/StudentTeacherManagement.API/appsettings.json` from `appsettings.example.json`.
2. Configure a SQL Server connection string using a **new WebApp2 database name**.
3. Install EF CLI if needed: `dotnet tool install --global dotnet-ef --version 9.0.0`.
4. From the repository root run:

```powershell
dotnet ef database update --project .\Backend\StudentTeacherManagement.API --startup-project .\Backend\StudentTeacherManagement.API
```

The included initial migration creates `Users` and `Records`, the unique email index, the role check constraint, the foreign key, and demonstration seed rows.

For later model changes, use `dotnet ef migrations add MigrationName` and `dotnet ef database update`. Use `dotnet ef migrations remove` only for the latest unapplied migration.

The SQL scripts in `../Database` are reference artifacts retained from WebApp3. They are not the setup mechanism for this Code First assignment.
