# Gym Membership Management System - Backend (Apex Athletics, Amman, Jordan)

Final backend submission package (Phase 1 audit, Phase 2 fixes, Phase 3 final review and packaging).
Scope: **ASP.NET Core 8 Web API + Oracle Database + PL/SQL + REST API + JWT authentication + tests + installation documentation.** The frontend is out of scope and is not included.

## Project overview
A gym management backend for a fitness club in Amman. Administrators log in with a JWT, manage membership plans, trainers, fitness classes, members, memberships and class bookings; members can register, look up their membership and book classes through public endpoints. Money is in Jordanian Dinar (JOD), phone numbers use the `+962` format and business dates follow the `Asia/Amman` time zone.

## Main functionality (28 REST endpoints in 8 modules)
| Module | What it does |
|---|---|
| Authentication | administrator login (JWT, BCrypt password check), current profile |
| Membership plans | list / get (public), create / update / delete (admin) |
| Members | public registration together with a first membership, admin list and update |
| Memberships | public lookup and confirmation by reference number, admin list, status change, renewal |
| Trainers | list (public), create / update / delete (admin) |
| Fitness classes | list / get (public), create / update / delete (admin), seat counter |
| Class bookings | public booking by membership reference + e-mail, admin list and status change, one active booking per member and class, capacity enforced under a row lock |
| Dashboard | admin statistics |

## Technologies
.NET 8 (ASP.NET Core Web API), Entity Framework Core 8.0.10 with Oracle.EntityFrameworkCore 8.23.60, JWT Bearer 8.0.10, BCrypt.Net-Next 4.0.3, Swashbuckle (Swagger) 6.8.1, Oracle Database 21c XE (also 19c / Free 23ai), PL/SQL packages, SQL*Plus, Postman.
.NET 8 is kept unchanged for compatibility with the existing project. Microsoft ended support for .NET 8 on 10 November 2026; consider a supported framework (for example .NET 10 LTS) before any production deployment.

## Directory structure
```
GymMembershipManagementSystem_Backend_FINAL/
|-- BACKEND/                       Visual Studio solution + ASP.NET Core API project
|   |-- GymMembershipManagementSystem.sln
|   `-- GymMembershipManagementSystem.Api/   Controllers, Services, DTOs, Models, Data, Middleware, Program.cs, appsettings*.json
|-- DATABASE/                      Oracle scripts in execution order
|   |-- 00_create_user_and_grants.sql   (as DBA, inside XEPDB1)
|   |-- 01_create_tables.sql  02/03/04_pkg_*.sql  05_seed_data.sql  06_seed_admins.sql  (as GYM_ADMIN)
|   |-- 99_verify_installation.sql
|   |-- ERD.png (revised)  ERD_original_as_received.png
|   `-- dev-only/                  destructive / credential-changing scripts - NOT part of a normal installation
|-- TESTS/
|   |-- postman/                   collection (96 requests) + environment template
|   |-- offline-smoke-tests/       Python tests that need no database + saved run evidence
|   |-- database/db_package_tests.sql   15 PL/SQL package checks (rolled back)
|   `-- MANUAL_VERIFICATION_CHECKLIST.md
|-- README.md  INSTALLATION_GUIDE.md  DATABASE_SETUP.md  API_DOCUMENTATION.md
|-- TESTING_REPORT.md  AUDIT_REPORT.md  CHANGELOG.md  SUBMISSION_CHECKLIST.md  .gitignore
```

## Prerequisites (Windows 10/11, 64-bit)
.NET 8 SDK (verified 8.0.428), Oracle Database XE 21c with SQL*Plus (verified), Postman (optional), internet access for `dotnet restore`. Details: `INSTALLATION_GUIDE.md` part 1.

## Quick start (full steps with expected outputs: `INSTALLATION_GUIDE.md`)
1. **Database** - open a Command Prompt in the `DATABASE` folder and run `sqlplus / as sysdba`, then:
   ```
   ALTER SESSION SET CONTAINER = XEPDB1;
   @00_create_user_and_grants.sql
   ```
   Then connect as `GYM_ADMIN` with the verified descriptor and run `01` ... `06` and `99` in order:
   ```
   CONNECT GYM_ADMIN@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))"
   ```
2. **Backend configuration** (secrets are never stored in the project; run in `BACKEND\GymMembershipManagementSystem.Api`):
   ```
   dotnet user-secrets set "ConnectionStrings:OracleDb" "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=GYM_ADMIN;Password=YOUR_PASSWORD;"
   ```
   Replace `YOUR_PASSWORD` with the **GYM_ADMIN schema password**. Generate and store the JWT key as shown in `INSTALLATION_GUIDE.md` part 11. The Oracle administrator password, the GYM_ADMIN password, the application administrator login and the JWT signing secret are four different secrets.
3. **Run**:
   ```
   cd BACKEND
   dotnet restore
   dotnet build
   dotnet run --project GymMembershipManagementSystem.Api
   ```
4. **Swagger**: `http://localhost:5042/swagger` (backend URL `http://localhost:5042`). Log in with `POST /api/Auth/login`, copy only the token value, click **Authorize**, test `GET /api/Auth/me` (`INSTALLATION_GUIDE.md` part 13).

## Testing instructions
- Swagger: manual calls, step by step in `INSTALLATION_GUIDE.md` part 13.
- Postman: import both files from `TESTS/postman/`, set `adminPassword` in the environment (current value), run the collection on a **development** database. Requests marked **[DESTRUCTIVE]** send DELETE.
- Without a database: `python TESTS/offline-smoke-tests/run_offline_smoke_tests.py`.
- Database: `99_verify_installation.sql` and `TESTS/database/db_package_tests.sql`.
- Checklist for everything that is still open: `TESTS/MANUAL_VERIFICATION_CHECKLIST.md`.

## Honest status (read `TESTING_REPORT.md` for evidence levels)
- **Reported as executed on a real Windows 11 + Oracle 21c XE computer by the project owner:** installation, `XEPDB1`, tables, packages compiled and VALID, seed data, `dotnet restore/build/run`, Swagger, real Oracle connectivity, login (401 for a wrong password, token for the right one), JWT authorization, and the GET endpoints (plans, members, memberships, trainers, classes, bookings, dashboard, profile) plus creating and reading back a trainer.
- **Executed independently while preparing the package (no database):** compilation of the source, startup, 44 offline API tests, 3 BCrypt checks.
- **Not executed anywhere yet (NOT RUN):** the rewritten `00` script, trainer update/delete, other create/update/delete calls, member registration with membership, membership renewal, booking creation/cancellation, role separation (the API has none), direct execution of the stored procedures, the Postman collection, `db_package_tests.sql`.
- The API does **not** call the PL/SQL packages; they are separate database functionality (see `DATABASE_SETUP.md` section 5).
- Known open items and recommendations: `AUDIT_REPORT.md`.
