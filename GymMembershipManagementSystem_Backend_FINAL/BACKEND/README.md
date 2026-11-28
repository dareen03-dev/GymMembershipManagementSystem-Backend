# Gym Membership Management System - ASP.NET Core Web API (Apex Athletics, Amman, Jordan)

> Full installation steps for Windows are in **../INSTALLATION_GUIDE.md**. This file is only a short technical overview.

## Architecture overview
- **Framework**: .NET 8 ASP.NET Core Web API (`GymMembershipManagementSystem.Api`)
- **ORM / driver**: `Oracle.EntityFrameworkCore` 8.23.60 (Oracle Managed Data Access)
- **Authentication**: JWT Bearer + `BCrypt.Net-Next` password verification
- **Localization**: Jordanian Dinar (`JOD`), `+962` phone validation on Member and Trainer requests, `Asia/Amman` (UTC+3) calendar calculations
- **Structure**
  - `Controllers/` - REST endpoints: `/api/auth`, `/api/plans`, `/api/members`, `/api/memberships`, `/api/trainers`, `/api/classes`, `/api/bookings`, `/api/dashboard` (28 endpoints, see ../API_DOCUMENTATION.md)
  - `Services/` - business logic, duplicate checks, row locking (`SELECT ... FOR UPDATE`) for bookings, membership end-date calculation
  - `Data/GymDbContext.cs` - Fluent API mapping of the 7 Oracle tables
  - `Models/`, `DTOs/` - entities and validated request/response contracts
  - `Middleware/GlobalExceptionMiddleware.cs` - uniform JSON errors; maps Oracle errors (ORA-20001..20014, ORA-00001, ORA-02290/2291/2292, ...) to HTTP status codes

## Configuration (no secrets are stored in the repository)
`appsettings.json` only contains `REPLACE_WITH_...` placeholders. The application refuses to start until real values are supplied through **.NET user-secrets**, **environment variables** or a git-ignored **`appsettings.Development.json`**:

| Setting | Meaning |
|---|---|
| `ConnectionStrings:OracleDb` | Oracle connection string, verified format: `Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=GYM_ADMIN;Password=YOUR_PASSWORD;` - `YOUR_PASSWORD` is the **GYM_ADMIN schema password** |
| `Jwt:SecretKey` | Private random signing key, at least 32 characters |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` | Token settings (defaults are in `appsettings.json`) |
| `Cors:AllowedOrigins` | Browser origins allowed to call the API (a frontend is out of scope; harmless if unused) |

## Run
```
cd BACKEND
dotnet restore
dotnet build
dotnet run --project GymMembershipManagementSystem.Api
```
Swagger UI: `http://localhost:5042/swagger` (Development environment only).

## Framework note
The project targets **.NET 8** and keeps it for compatibility with the existing, tested package set. Microsoft ended support for .NET 8 on 10 November 2026; plan a migration to a supported release (for example .NET 10 LTS) and re-test the Oracle provider before any production deployment.
