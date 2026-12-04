# Testing Guide

## Backend unit tests (xUnit + Moq)
Run:

```powershell
dotnet test .\Backend\StudentTeacherManagement.Tests\StudentTeacherManagement.Tests.csproj
```

The existing tests cover successful registration and password hashing, duplicate email, future date of birth, invalid login password, and successful login/token creation. The account service uses EF Core InMemory for persistence behavior and Moq for password/token dependencies.

## Frontend tests (Jest + React Testing Library)
Run:

```powershell
cd .\Frontend\student-teacher-app
npm test -- --runInBand
```

The included tests cover API service behavior and record-list rendering/role-dependent controls.

## Selenium end-to-end tests (C# + xUnit)
Start SQL Server, run the EF Core migration, start the API, and start the React development server. Then run:

```powershell
$env:E2E_BASE_URL = "http://localhost:5173"
dotnet test .\Backend\StudentTeacherManagement.E2E.Tests\StudentTeacherManagement.E2E.Tests.csproj
```

Four browser scenarios are included:
1. Register a student and sign in again.
2. Register a teacher and create, update, and delete a record through the UI.
3. Verify a student has read-only record access and no teacher mutation controls.
4. Log out and verify navigation to the login page.

Chrome runs headlessly. If Chrome is not installed or the bundled ChromeDriver does not match the installed browser, update the `Selenium.WebDriver.ChromeDriver` package version in the E2E project to a compatible release.
