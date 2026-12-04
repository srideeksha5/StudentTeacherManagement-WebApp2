# API Documentation

All routes are relative to `/api`. JSON request bodies use camelCase.

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| POST | `/auth/register` | Public | Register Student or Teacher; returns JWT |
| POST | `/auth/login` | Public | Authenticate; returns JWT |
| GET | `/profile/me` | Authenticated | Current account details |
| GET | `/records` | Student, Teacher | List records |
| GET | `/records/{id}` | Student, Teacher | Read one record |
| POST | `/records` | Teacher | Create record |
| PUT | `/records/{id}` | Teacher | Update record |
| DELETE | `/records/{id}` | Teacher | Delete record |

For protected routes send `Authorization: Bearer <token>`.

Registration body:
```json
{"name":"A Student","dateOfBirth":"2003-04-12","designation":"Student","email":"student@example.com","password":"Use-A-Strong-Password"}
```
Login body: `{"email":"student@example.com","password":"Use-A-Strong-Password"}`

Record create/update body: `{"title":"Assignment 1","description":"Details"}`

Expected statuses include 200, 201, 204, 400 (validation), 401 (missing/invalid token), 403 (role not allowed), 404 (missing record), and 409 (duplicate email).
