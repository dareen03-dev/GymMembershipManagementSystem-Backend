# Changelog (Phase 1 + 2 + 3, 2026-11-28)

## Phase 3 - final release (2026-11-28)

Purpose: correct the installation problems found during the real Windows/Oracle run and package the final submission. **No C# source file was changed in Phase 3** (no functioning backend code was modified; the verified-working configuration format was only documented).
Legend as below. "Re-test" = what still has to be run on Oracle.

| File | Type | Problem -> change -> effect -> verification -> remaining test |
|---|---|---|
| `DATABASE/00_create_user_and_grants.sql` | M (rewritten) | **Problems (I-28..I-31):** (1) the two grants that carried a trailing `-- comment` after the semicolon (`CREATE SEQUENCE`, `CREATE PROCEDURE`) failed on the real install (ORA-28700; then ORA-01031 when packages were created) - the other grants, without a trailing comment, succeeded; (2) SQL*Plus printed the substituted password (OLD/NEW lines); (3) no error handling - the script ended with "Done." after failed grants; (4) it granted `CREATE VIEW` and `CREATE TRIGGER` that nothing uses. **Change:** all comments on their own lines, one statement per line; `SET VERIFY OFF`, hidden `ACCEPT ... HIDE`, password never printed or stored; `WHENEVER SQLERROR EXIT SQL.SQLCODE` and `WHENEVER OSERROR EXIT FAILURE`; stops in `CDB$ROOT` or without DBA privileges; password rule (10-30 chars, letter first, `A-Za-z0-9_#`) enforced before anything is created; exactly `CREATE SESSION/TABLE/SEQUENCE/PROCEDURE` + quota on `USERS`; final dictionary verification (4 privileges, quota, account OPEN, no DBA role) and `SUCCESS` printed only if all passed. **Verification:** static lint only (section 5.2 of TESTING_REPORT). **Re-test:** NOT RUN on Oracle - run it (NR-01). |
| `DATABASE/ERD.png` | M | The original diagram named two triggers (`TRG_CALC_MEMBERSHIP_END_DATE`, `TRG_PREVENT_CLASS_OVERBOOKING`) that exist in no script. Labels replaced by "PL/SQL packages + row-lock overbooking guard", footnote added about the two `CREATED_AT` columns not drawn. No trigger was added. |
| `DATABASE/ERD_original_as_received.png` | A | Unmodified original diagram, kept for traceability. |
| `DATABASE/dev-only/DEV_ONLY_set_known_admin_passwords.sql` | M | Header now states "UNSUITABLE FOR PRODUCTION" and that it is not part of the normal installation. Statement unchanged (it was executed successfully by the owner: 2 administrators updated). |
| `TESTS/postman/*.postman_collection.json` | M | Requests that send DELETE with a token are labelled `[DESTRUCTIVE]` (name + description); collection variable `baseUrl` (default `http://localhost:5042`) so the base URL works without an environment; collection description explains it. Requests, bodies and assertions unchanged. |
| `TESTS/database/db_package_tests.sql` | M | Header rewritten for SQL*Plus; states that it never commits and that it is NOT RUN. Test code unchanged. |
| `TESTS/offline-smoke-tests/evidence_phase3_rerun.txt` | A | Output of the 44 offline tests on the final tree (44 PASS). |
| `TESTS/MANUAL_VERIFICATION_CHECKLIST.md` | M | Rewritten for the verified SQL*Plus workflow; marks what the owner already reported and what is still open. |
| `INSTALLATION_GUIDE.md` | M (rewritten) | Based on the verified local workflow: SQL*Plus as SYSDBA, `ALTER SESSION SET CONTAINER`, verified full connection descriptor, four credentials explained, hidden password, user-secrets format, PowerShell JWT key generation and rotation, Swagger login/Authorize procedure, development administrator login, troubleshooting for ORA-12154 / ORA-01017 / ORA-01031 / ORA-28700, .NET 8 support note. |
| `DATABASE_SETUP.md` | M | Verification status, XE/XEPDB1 setup, descriptor, grants, ERD comparison result, "API does not call the packages" confirmed, safe SQL examples for the stored procedures. |
| `README.md`, `BACKEND/README.md` | M | Updated to the final structure, verified configuration format and honest status. |
| `API_DOCUMENTATION.md` | M | Added the local verification status per endpoint. Routes and contracts unchanged. |
| `TESTING_REPORT.md` | M (restructured) | Six evidence categories (offline, local Windows, screenshot-supported, user-confirmed, Phase 3 independent, NOT RUN/BLOCKED); no result upgraded without evidence. |
| `AUDIT_REPORT.md` | M | Phase 3 addendum (I-28..I-34) and updated blockers. |
| `SUBMISSION_CHECKLIST.md` | A | Official requirement visible in the e-mail screenshot mapped to the files; supporting documentation listed separately; unseen requirements not claimed. |
| `.gitignore` | U | Unchanged (already excludes `bin/`, `obj/`, `.vs/`, user-secrets/`appsettings.Development.json`, archives). |
| `BACKEND/**` (all C#, project, solution and configuration files) | U | Identical to Phase 2 (verified with `diff -r`); only `BACKEND/README.md` changed (see above). |

---

# Phase 1 + 2 (2026-11-28)

Legend: **M** modified, **A** added, **R** removed (not carried into the package), **U** unchanged original, **S** split from an original file.
Source of truth for every item: the original backend and database archives. The previous submission package contributed nothing.

## Backend (`BACKEND/`)

| File | Type | What changed and why |
|---|---|---|
| `GymMembershipManagementSystem.sln` | U | Original solution kept (project GUID `B7E4F3D1-...`). |
| `GymMembershipManagementSystem.Api/GymMembershipManagementSystem.Api.csproj` | M | Added `<UserSecretsId>` so `dotnet user-secrets` works (I-01). Target framework and all package versions unchanged. |
| `.../appsettings.json` | M | **Security (I-01):** removed the hard-coded Oracle password and the weak JWT key; replaced by `REPLACE_WITH_...` placeholders. Issuer, audience, expiry, CORS and logging settings kept. |
| `.../appsettings.example.json` | M | Reduced to the two sections an owner must edit (ConnectionStrings, Jwt); service name `XEPDB1`; placeholders only (I-27). |
| `.../appsettings.Development.example.json` | A | Template for the git-ignored `appsettings.Development.json` (beginner-friendly alternative to user-secrets). |
| `.../Program.cs` | M | Fail-fast startup validation for placeholder connection string / JWT key shorter than 32 characters (I-01); `ClockSkew = TimeSpan.Zero` so expired tokens are rejected on time (I-11). Rest unchanged. |
| `.../Middleware/GlobalExceptionMiddleware.cs` | M | Oracle error mapping aligned with the real PL/SQL error numbers (-20002 now 400, -20004/-20010..-20013 now 404, -20014 inactive class) and added ORA-01400 / 01438 / 12899 -> 400 (I-05, I-06); response cleared before writing and skipped if already started. |
| `.../DTOs/ApiDtos.cs` | M | `MaxLength` 1000/1000/1500 on plan `Benefits`/`FacilitiesIncluded`/`TermsConditions` (I-07); `HH:mm` regex on class `StartTime`/`EndTime` (I-09). No property added, removed or renamed - API contract unchanged. |
| `.../Services/PlanAndMemberService.cs` | M | Reject missing/implausible date of birth on register and update (I-08). |
| `.../Services/ClassAndDashboardService.cs` | M | Class schedule validation (valid date, end later than start) on create/update (I-08, I-09); invalid `scheduleDate` now returns 400 (I-10); corrected the stale comment that referred to a non-existent trigger (I-12). |
| `.../Controllers/*.cs` (8), `Models/*.cs` (7), `Data/GymDbContext.cs`, `Services/AuthService.cs`, `Services/IGymServices.cs`, `Properties/launchSettings.json` | U | Unchanged (verified compatible with the Oracle schema). |
| `README.md` | M | Rewritten: removed the reference to non-existent `DATABASE/01..05` scripts, documented real configuration and commands (I-12). |
| `*.csproj.user`, `.vs/`, `bin/`, `obj/` | R | Generated/IDE files (82 files) not carried over (I-13). |

## Database (`DATABASE/`)

| File | Type | What changed and why |
|---|---|---|
| `00_create_user_and_grants.sql` | A | (Phase 2 version, replaced in Phase 3 - see above.) Optional, idempotent creation of `GYM_ADMIN` and grants; password prompted, never stored (I-03). |
| `01_create_tables.sql` | S | Tables + indexes from original `GYM_ADMIN_tables_pkg.sql`; statements unchanged; header comment added (I-02). |
| `02_pkg_membership_management.sql` | S | `PKG_MEMBERSHIP_MANAGEMENT` from the same original file; code unchanged; the trailing diagnostic `SELECT` moved to script 99. |
| `03_pkg_class_management.sql` | S | `PKG_CLASS_MANAGEMENT`; code unchanged. |
| `04_pkg_booking_management.sql` | S | `PKG_BOOKING_MANAGEMENT`; code unchanged; trailing `COMMIT;` dropped (nothing to commit in a package script). |
| `05_seed_data.sql` | U | Original `GYM_ADMIN_table_insert.sql`, content unchanged (header comment added, `SET DEFINE OFF` kept). |
| `06_seed_admins.sql` | U | Original `GYM_ADMIN_admin_insert.sql`, content unchanged (header comment added). |
| `99_verify_installation.sql` | A | Read-only verification: object status, `USER_ERRORS`, invalid objects, row counts. |
| `dev-only/DEV_ONLY_drop_all_objects.sql` | A | **Destructive, optional, development-only**; asks for `YES`. Not part of the normal installation. |
| `dev-only/DEV_ONLY_set_known_admin_passwords.sql` | A | Optional test-only script with a documented throw-away password (I-04). |
| `ERD.png` | U | Original ERD (mentions two triggers that no script creates - documented, I-12). |
| `GYM_ADMIN_tables_pkg.sql`, `GYM_ADMIN_table_insert.sql`, `GYM_ADMIN_admin_insert.sql` | R | Replaced by the numbered scripts above (content preserved); the invalid `/////` separator lines were removed (I-02). |

## Tests (`TESTS/`) - all new
| File | Purpose |
|---|---|
| `postman/GymMembershipManagementSystem.postman_collection.json` | 96 requests / all 28 endpoints, tests per request, token captured automatically |
| `postman/gym-api.postman_environment.json` | Environment template (no password; no token variable on purpose) |
| `offline-smoke-tests/run_offline_smoke_tests.py` | 44 database-free HTTP tests (executed) |
| `offline-smoke-tests/evidence_*.txt` | Real output of the executed runs |
| `database/db_package_tests.sql` | 15 rolled-back checks of the three PL/SQL packages (NOT RUN) |
| `MANUAL_VERIFICATION_CHECKLIST.md` | Manual checklist |

## Documentation and repository files - all new
`README.md`, `INSTALLATION_GUIDE.md`, `DATABASE_SETUP.md`, `API_DOCUMENTATION.md`, `AUDIT_REPORT.md`, `TESTING_REPORT.md`, `CHANGELOG.md`, `.gitignore`.

## Not changed on purpose
Business logic, entity model, API routes and DTO property names, PL/SQL package code, seed data, Oracle as the database, .NET 8, JWT/BCrypt design. Open items that need an owner decision are listed in `AUDIT_REPORT.md` (I-15 to I-22, I-25).
