# Audit Report - Phase 1 (audit) + Phase 2 (fixes) + Phase 3 (final review addendum)

Project: Gym Membership Management System (Apex Athletics) - ASP.NET Core 8 + Oracle. Scope: backend, database, API, security baseline, documentation. Frontend excluded.
Primary sources: the original `BACKEND` archive and the original database archive. The previous submission package was used only for comparison.

## 1. Submission requirements visible in the screenshot
The screenshot shows the e-mail "**Backend Evaluation - Final Project Submission Requirements**". Only the beginning is visible. The only deliverable that can be read is:

> 1. Required Deliverables - each team leader submits ... **Database Files: Complete SQL scripts, including database creation, packages, and stored procedures.**

The screenshot ends there (the next bullet is cut off), so **no other requirement could be extracted and none was invented**. Please open the full e-mail and confirm the remaining deliverables (e.g. what is expected for the Web API project, documentation or the ERD) against this package. Note that "database creation" is covered by `DATABASE/00_create_user_and_grants.sql` (new) plus `01_create_tables.sql`.

## 2. Archive inventory

### 2.1 Original backend - `BACKEND-20261128T191551Z-1-001.zip`
112 files in total, of which only **30 are source/configuration**; the other 82 are generated: 76 in `bin/` + `obj/` (compiled DLLs of Oracle.EntityFrameworkCore, EF Core, BCrypt, Swashbuckle, JwtBearer ..., `project.assets.json`, ...) and 6 in `.vs/` (Visual Studio caches).

| Item | Count / detail |
|---|---|
| Solution | `GymMembershipManagementSystem.sln` - 1 project |
| Project | `GymMembershipManagementSystem.Api.csproj` - `net8.0`, Nullable + ImplicitUsings, 5 package references |
| C# files | 23 (2,319 lines): 8 controllers, 4 service files (1 interface file + 3 implementation files), 1 DTO file (24 types), 7 models, 1 `DbContext`, 1 middleware, `Program.cs` |
| Config | `appsettings.json`, `appsettings.example.json`, `Properties/launchSettings.json`, `*.csproj.user` |
| Docs | `README.md` (outdated, see I-12) |

Package versions resolved in the original `obj/project.assets.json` (proof that the project had been restored/built before): Oracle.EntityFrameworkCore 8.23.60 (Oracle.ManagedDataAccess.Core 23.6.0), Microsoft.EntityFrameworkCore 8.0.10, JwtBearer 8.0.10, BCrypt.Net-Next 4.0.3, Swashbuckle.AspNetCore 6.8.1.

### 2.2 Original database - `drive-download-20261128T191606Z-1-001.zip`
4 files: `GYM_ADMIN_tables_pkg.sql` (tables, indexes, 3 packages; 19 KB), `GYM_ADMIN_table_insert.sql` (seed data), `GYM_ADMIN_admin_insert.sql` (2 administrators), `ERD.png`. No user-creation script, no triggers/views/standalone sequences.

### 2.3 Previous submission - `GymMembershipManagementSystem_Backend_Submission.zip`
19 files. It is **incomplete** and was not used as a source:
- The three SQL files in `DATABASE/` are **empty placeholders** (one comment line each).
- Missing: all 8 controllers, all services, all DTOs and the `DbContext` - it contains only `Program.cs`, the middleware, 7 models and config, so it **cannot compile**.
- Differences from the original: other solution/project GUID, older package versions (EF Core 8.0.0, JwtBearer 8.0.0, Swashbuckle 6.5.0, no `Microsoft.EntityFrameworkCore.Relational`), no `RootNamespace`; `Program.cs` identical except for comments/indentation; models, middleware, `appsettings.example.json`, `launchSettings.json` byte-identical.
- It also contains the same hard-coded password / JWT secret in `appsettings.json`.
Nothing from it was merged.

### 2.4 Missing / duplicate / conflicting items
| Finding | Detail |
|---|---|
| Missing source files | None. Every class referenced by another class exists in the original backend (checked by compiling, see 4). |
| Missing database object scripts | User/schema creation and grants (added as script 00). |
| Duplicates | None inside a package. The previous submission duplicates the project at a different GUID. |
| Conflicting versions | Previous submission vs original (2.3). `appsettings.json` (service `XEPDB1`) vs `appsettings.example.json` (service `FREEPDB1`) - both are valid, for different Oracle editions. |
| Generated files in the archive | `bin/`, `obj/`, `.vs/`, `*.csproj.user` - excluded from the deliverable. |

## 3. Result of the Phase 1 audit by area

### 3.1 Backend (verified)
- Solution and project reference are valid; target framework `net8.0` preserved.
- All 8 service interfaces have exactly one implementation and are registered in `Program.cs`; every controller dependency resolves; all namespaces/usings are consistent.
- **The original source compiles without errors or warnings** (baseline build, 4).
- JWT: issuer, audience, lifetime and signing key are validated; BCrypt used for passwords; no SQL is built by string concatenation (all data access is EF Core LINQ or `ExecuteSqlInterpolated`, which parameterises); DTO validation attributes are present on all request types.
- No duplicate or ambiguous routes (28 endpoints, see `API_DOCUMENTATION.md`).

### 3.2 Database (static review)
- Tables, keys, unique/check constraints and indexes are consistent with the ERD and with the entity model. Package specifications match their bodies (names, parameters, defaults).
- No object-creation-order problem inside the SQL once the separator lines are removed: tables -> packages (which reference the tables) -> seed data (which calls the membership package) -> admins.
- Not executable by the preparer (no Oracle): compilation status of the packages is **unverified** (NOT RUN).

### 3.3 Backend-to-database compatibility
Checked by a script comparing `GymDbContext` with the DDL: **7 tables, 69 columns, 0 mismatches** in table name, column name, `VARCHAR2` length, `NUMBER(10,2)` / `DATE` type and nullability. Booleans (`NUMBER(1)`), identity keys, FK behaviour and transactions are compatible (details in `DATABASE_SETUP.md`, section 4). One structural finding: the API does **not** call the PL/SQL packages (I-15).

### 3.4 Functional modules present in the source
| Module | Implemented operations | Not in the source (not added) |
|---|---|---|
| Authentication | login (username or e-mail), profile (`me`), JWT, BCrypt | register admin, change password, logout, refresh |
| Members | register (with first membership), list, update | get by id, delete |
| Membership plans | list, get, create, update, delete | - |
| Memberships | portal lookup, confirmation, list, change status, renew | create separately (done at registration), delete |
| Trainers | list, create, update, delete | get by id |
| Fitness classes | list/filter, get, create, update, delete | - |
| Class bookings | create, list, change status (incl. cancel) | get by id, delete |
| Dashboard | six counters, members-by-plan chart, top-5 classes | separate trainer / booking statistics |

## 4. Issue register
Severity: **Critical** = blocks installation or exposes secrets; **High**; **Medium**; **Low**; **Info**.
Status: **Fixed** = changed and verified as far as possible; **Mitigated** = handled by documentation or an optional script, owner action needed; **Open** = not changed (reason given).

| ID | Sev. | Issue | Affected files | Fix / decision | Status |
|---|---|---|---|---|---|
| I-01 | Critical | `appsettings.json` contained a real-looking Oracle password (a short numeric string) and a weak, sequential-letters JWT key. Same file in the previous submission. | `appsettings.json` | Replaced by `REPLACE_WITH_...` placeholders; added `UserSecretsId`, `appsettings.Development.example.json`, `.gitignore` rules; `Program.cs` now refuses to start with placeholders or a JWT key shorter than 32 characters. **If the old password/key were ever used anywhere real, change them.** | Fixed |
| I-02 | Critical | `GYM_ADMIN_tables_pkg.sql` contains lines of `/////` between packages (not SQL -> Run Script errors) and mixes tables with 3 packages with no documented order. | `DATABASE/*` | Split into `01`-`04` with the original statements unchanged; separators removed; order documented. | Fixed |
| I-03 | High | No script creates the `GYM_ADMIN` user or its grants, although every script assumes it. | `DATABASE/` | Added optional, idempotent, non-destructive `00_create_user_and_grants.sql` (password prompted, not stored). | Fixed |
| I-04 | High | Plain-text passwords of the seeded administrators are not recorded anywhere (only BCrypt hashes), so a new person cannot log in. | `06_seed_admins.sql` | Added `dev-only/DEV_ONLY_set_known_admin_passwords.sql` (documented throw-away test password, hash verified with BCrypt.Net 4.0.3). Seeds themselves unchanged. Owner must know/replace the real passwords. | Mitigated |
| I-05 | Medium | Middleware mapped Oracle `-20002` to "class inactive" (the packages use -20002 for invalid status / capacity <= 0 and -20014 for inactive); -20004, -20010..-20013 unmapped -> HTTP 500. | `GlobalExceptionMiddleware.cs` | Mapping rewritten to the package error numbers (table in `API_DOCUMENTATION.md`, section 10). | Fixed |
| I-06 | Medium | Common Oracle errors ORA-12899 (text too long), ORA-01400, ORA-01438 returned HTTP 500. | `GlobalExceptionMiddleware.cs` | Mapped to HTTP 400. | Fixed |
| I-07 | Medium | `Benefits`, `FacilitiesIncluded`, `TermsConditions` had no length limit in the DTO although the columns are `VARCHAR2(1000/1000/1500)` -> ORA-12899 / HTTP 500 (offline test OFF-11 failed on the original). | `ApiDtos.cs` | `MaxLength` added. | Fixed |
| I-08 | Medium | A JSON body without a non-nullable `DateTime` (date of birth, class date) binds to 0001-01-01 and was accepted and stored (OFF-17, OFF-26 failed on the original). | `PlanAndMemberService.cs`, `ClassAndDashboardService.cs` | Guards -> HTTP 400; update-member also requires a past date of birth. | Fixed |
| I-09 | Medium | Class start/end time were unvalidated free text (`VARCHAR2(10)`, no DB check); end time could precede start time (OFF-14, OFF-15 failed on the original). | `ApiDtos.cs`, `ClassAndDashboardService.cs` | `HH:mm` regex + "end later than start" rule. | Fixed |
| I-10 | Low | `scheduleDate=garbage` was silently ignored and returned all classes (OFF-DB-04 failed on the original). | `ClassAndDashboardService.cs` | Returns HTTP 400. | Fixed |
| I-11 | Low | Default JWT clock skew (5 min): an expired token was still accepted for 5 more minutes (OFF-05 failed on the original). | `Program.cs` | `ClockSkew = TimeSpan.Zero`. | Fixed |
| I-12 | Medium | `README.md` pointed to non-existent `DATABASE/01..05` scripts; `ERD.png` and a comment in the booking service refer to triggers `TRG_CALC_MEMBERSHIP_END_DATE` / `TRG_PREVENT_CLASS_OVERBOOKING` that exist in no script. | `README.md`, `ERD.png`, `ClassAndDashboardService.cs` | README rewritten to match real files; discrepancy documented (`DATABASE_SETUP.md` 5.2). Phase 3: `ERD.png` revised (trigger labels removed, original kept as `ERD_original_as_received.png`). | Fixed (docs) |
| I-13 | Medium | Original archive contained 82 generated files (`bin`, `obj`, `.vs`, `.user`). | whole archive | Excluded; `.gitignore` added. | Fixed |
| I-14 | Low | Previous submission is incomplete (empty SQL, no controllers/services/DTOs/DbContext). | previous zip | Not used; differences documented in 2.3. | Mitigated |
| I-15 | Medium | The API never calls the PL/SQL packages; booking/capacity/membership rules are implemented again in C# (under `SELECT ... FOR UPDATE`). The ERD speaks of triggers, the DB scripts of packages, the code of neither. | `Services/*`, `DATABASE/02-04` | **Decision for the project owner.** Kept as is: rewiring needs an Oracle database to verify and would change tested paths on the submission day. Error mapping now matches the packages; packages have their own SQL tests. | Open |
| I-16 | High | `GET /api/memberships/confirmation/{referenceNumber}` is public and returns name, e-mail, phone and date of birth for **any** reference. References are guessable (`APX-<year>-<6 digits>`; seed data uses 1001-1008). | `MembershipsController.cs` | Not changed to keep the API contract. Recommended: require the member's e-mail (as `lookup` already does) or return only non-personal fields. | Open |
| I-17 | Medium | `GET /api/trainers` is public and returns trainers' e-mail and phone. | `TrainersController.cs`, `ApiDtos.cs` | Contract kept. Recommended: public DTO without contact data, or `[Authorize]`. | Open |
| I-18 | Medium | No brute-force protection (rate limit / lockout) on `POST /api/auth/login`. | `AuthController.cs` | Out of proportion for the academic scope; recommended `AddRateLimiter` for a real deployment. | Open |
| I-19 | Low | `Admin` and `SuperAdmin` roles are issued in the token but no endpoint checks them. | controllers | Document only. | Open |
| I-20 | Low | Membership `Status` is never changed automatically when `END_DATE` passes (dashboard counts rely on status), and booking checks only the status, not the dates. | `MembershipService`, `ClassBookingService` | Not part of the original behaviour; not added. | Open |
| I-21 | Low | Reference numbers use `Random.Shared.Next(100000, 999999)`; a collision would surface as a generic "duplicate" 409. | `PlanAndMemberService.cs`, `ClassAndDashboardService.cs` | Probability negligible for this project; recommended retry loop. | Open |
| I-22 | Low | `UpdateBookingStatusAsync` re-activation checks capacity without locking the class row (create does lock). | `ClassAndDashboardService.cs` | Race only under concurrent admin edits; recommended same lock as create. | Open |
| I-23 | Info | `UseHttpsRedirection` + `https` profile: an HTTP call is redirected and Postman drops the token. | `Program.cs` | Documented: use the `http` profile with Postman. | Mitigated |
| I-24 | Info | The original project has no automated test project. | - | Added Postman collection (96 requests), offline smoke tests (44 tests, executed), SQL package tests (15, not executed). No xUnit project was added (NuGet restore of test packages could not be verified). | Mitigated |
| I-25 | Low | The middleware returns `Exception.Message` for any `InvalidOperationException` (HTTP 409) / `ArgumentException` (400). Domain messages are intended, but a framework exception would leak its text. | `GlobalExceptionMiddleware.cs` | Recommended: dedicated domain exception types. | Open |
| I-26 | Info | Dashboard has no separate trainer/booking statistics. | `DashboardService` | Source is authoritative; documented. | Info |
| I-27 | Info | Inconsistent default service name (`XEPDB1` vs `FREEPDB1`). | config | Documented per Oracle edition. | Fixed |

**Totals: 27 issues - 13 fixed, 4 mitigated, 1 informational, 9 open. Critical unresolved: 0. High unresolved: 1 (I-16) plus the owner action in I-04.**

## 5. Reconstructed implementations
**None.** No essential file was missing from the original sources, so nothing had to be reconstructed. New files are limited to database setup/verification scripts, tests and documentation (see `CHANGELOG.md`).

## 6. Remaining blockers before declaring the project submission-ready
1. Run the Oracle installation (`INSTALLATION_GUIDE.md` parts 4-7) and confirm `USER_ERRORS` is empty - **NOT RUN here**.
2. Run `dotnet restore` + `dotnet build` once on your machine (NuGet was not reachable here) - **BLOCKED here**.
3. Run the Postman collection against the real database - **NOT RUN here**; fix any failure it reveals.
4. Decide I-15 (use the packages from the API or not) and I-16 / I-17 (public personal data).
5. Compare this package with the complete submission e-mail (section 1).
6. Rotate the old Oracle password / JWT key if they were ever used outside a private machine.

## 7. How the audit was done
Every file of the three archives was read. The original source was compiled in the sandbox against the exact package assemblies found in the original `bin/` folder (no NuGet access), then the fixed source was compiled the same way, started, and exercised with 44 offline HTTP tests (also executed against the original build for comparison: 37 passed, 7 failed - these 7 failures are the proof for I-07..I-11). The DDL was parsed with an Oracle-dialect SQL parser and compared column by column with the EF model by script. Oracle itself was not available.

## 8. Phase 3 addendum - issues found during the real installation and final review

Source: the owner's real run on Windows 11 / Oracle 21c XE (user-reported) plus the Phase 3 review. The sandbox has no Oracle, so the fixes below are **not yet re-run on Oracle**.

| ID | Severity | Finding | Affected file | Resolution | Status |
|---|---|---|---|---|---|
| I-28 | High | `GRANT CREATE SEQUENCE` and `GRANT CREATE PROCEDURE` failed on the real installation (ORA-28700 "Only roles can be attached to or detached from program units"; package creation later failed with ORA-01031). Those were exactly the two grant lines that had a trailing `-- comment` after the semicolon; the grants without one worked. The owner granted both by hand. The precise server-side parsing path could not be reproduced without Oracle, so the trailing comment is the evidence-based cause, not a proven mechanism. | `DATABASE/00_create_user_and_grants.sql` | Rewritten: comments on separate lines, one statement per line, nothing after a terminator. | Fixed - **not re-run on Oracle** |
| I-29 | High | SQL*Plus echoed the substituted GYM_ADMIN password (OLD/NEW lines) during script 00. | same | `SET VERIFY OFF`, hidden `ACCEPT ... HIDE`, password only used inside one block and never printed; documented password rules (characters that are unsafe in SQL*Plus / connection strings / PowerShell are refused). Residual risk: if a malformed password breaks the PL/SQL block, SQL*Plus may print the failing line - the documented rules prevent this. | Fixed - **not re-run on Oracle** |
| I-30 | Medium | No error handling: the old script printed "Done." even after a failed mandatory grant. | same | `WHENEVER SQLERROR EXIT SQL.SQLCODE`, container and privilege pre-checks, dictionary verification, `SUCCESS` only at the very end. | Fixed - **not re-run on Oracle** |
| I-31 | Low | Over-granting: `CREATE VIEW` and `CREATE TRIGGER` were granted although no script creates a view or a trigger. | same | Removed; exactly four system privileges + quota. Owners who ran the old script may `REVOKE` the two extra ones (INSTALLATION_GUIDE part 6). | Fixed |
| I-32 | Medium | `ERD.png` showed two triggers that do not exist and omitted two `CREATED_AT` columns that do. | `DATABASE/ERD.png` | Revised image + footnote; original kept; documented in `DATABASE_SETUP.md` section 5. | Fixed (docs) |
| I-33 | Medium | Documentation used connection forms that failed on the real machine (Easy Connect -> ORA-12154) and SQL Developer instead of the SQL*Plus workflow that was actually executed. | `INSTALLATION_GUIDE.md`, `DATABASE_SETUP.md`, `README.md` | Rewritten around the verified full connection descriptor and the executed sequence; troubleshooting for ORA-12154, ORA-01017, ORA-01031, ORA-28700. | Fixed (docs) |
| I-34 | Medium | .NET 8 reached end of support on 10 November 2026 (Microsoft). | `*.csproj` (`net8.0`) | Deliberately **not** changed in the final submission (compatibility with the tested package set); documented in README / INSTALLATION_GUIDE with the recommendation to plan a supported framework (e.g. .NET 10 LTS) and re-test before production. | Open (production recommendation) |

**Updated totals: 34 issues - 19 fixed (the 4 script-00 fixes I-28..I-31 are not yet re-run on Oracle), 4 mitigated, 1 informational, 10 open. Critical unresolved: 0. High unresolved: I-16 (public personal data) plus the owner action in I-04.**

### Findings confirmed in Phase 3
- **Stored procedures vs backend:** the ASP.NET services never call `PKG_MEMBERSHIP_MANAGEMENT`, `PKG_CLASS_MANAGEMENT` or `PKG_BOOKING_MANAGEMENT`; they are separate database functionality (I-15, owner decision, unchanged). The three packages compiled and are VALID on the owner's computer (user-reported); their behaviour has not been executed (tests are provided, NOT RUN).
- **Package review (read, not executed):** 6 public procedures, no `OUT` parameters, no `COMMIT`/`ROLLBACK` inside the packages (the caller owns the transaction), table and column references match `01_create_tables.sql`, errors -20001..-20014 as documented in `DATABASE_SETUP.md` section 3.
- **Role separation:** no controller restricts by role (I-19), so there is no `Admin` vs `SuperAdmin` behaviour to verify.

### Status of the Phase 1+2 blockers (section 6) after the owner's run
1. Oracle installation: reported done (user-reported), `USER_ERRORS` clean (user-confirmed). Script 00 was corrected afterwards - re-run it.
2. `dotnet restore` / `dotnet build`: reported done on the owner's computer for the Phase 1+2 package (user-confirmed); the final package still has to be built once.
3. Postman collection against Oracle: **still NOT RUN**.
4. I-15 / I-16 / I-17: still owner decisions.
5. Full submission e-mail: still only the first bullet seen.
6. Rotate any password / JWT key that was ever exposed: still an owner action (the old hard-coded values were removed from the project).
