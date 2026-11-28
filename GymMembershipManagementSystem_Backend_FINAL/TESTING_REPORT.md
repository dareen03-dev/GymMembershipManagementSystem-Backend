# Testing Report

Final status of every test. Statuses: **PASS** = executed successfully - **FAIL** = executed and failed - **NOT RUN** = not executed - **BLOCKED** = prevented by a missing dependency or environment limitation.
Static review (reading code, linting, parsing) is **never** counted as a passed runtime test; it is listed separately in section 5.2.

## 0. Evidence levels (how much each result can be trusted)
| Level | Meaning |
|---|---|
| **E1 - Executed independently** | Run by the preparer of this package in a sandbox (no Oracle). The output is saved in `TESTS/offline-smoke-tests/evidence_*.txt` or reproducible with the commands given. |
| **E2 - User-reported (listed as PASS)** | Reported by the project owner after running it on a real Windows 11 computer with Oracle 21c XE. The owner states that some of these results are supported by screenshots; **the screenshots were not supplied to the preparer and are not part of this package**, and the owner did not say which result belongs to which screenshot. They are therefore recorded as user-reported, not as verified. |
| **E3 - User-confirmed verbally** | Confirmed by the owner in words only, no artefact. |
| **E4 - Static check** | A tool or script analysed files; nothing ran against Oracle or the HTTP API. |

No screenshot, log, date or result in this report was invented. Real-Oracle results exist **only** at levels E2 and E3.

## 1. Category 1 - Phase 1 and Phase 2 offline tests (E1, sandbox, no Oracle)
Environment: .NET SDK 8.0.134 (Ubuntu package). NuGet was unreachable (HTTP 403), so the sources were compiled with the **same package assemblies that are in the original zip's `bin/` folder** using a throw-away project outside the deliverable. These tests prove only what is decided before the database: build, startup, Swagger, JWT protection, request validation and the error format.

| Measure | Value |
|---|---|
| Executed | 51 (44 offline API tests, 2 startup tests, 3 BCrypt tests, 2 compile checks) |
| PASS / FAIL | 51 / 0 on the delivered code |
| BLOCKED | 1 - `dotnet restore` in the sandbox (BLD-02) |
| Regression evidence | the same 44 offline tests against the **original** code: 37 PASS, **7 FAIL** (defects I-07..I-11, fixed in Phase 2) |

Evidence: `evidence_fixed_build_run.txt`, `evidence_original_build_run.txt`, `evidence_startup_and_build.txt`.

### 1.1 Build and startup tests (sandbox)
| Test ID | Module | Description | Expected | Actual | Status | Evidence | Remaining action |
|---|---|---|---|---|---|---|---|
| BLD-01 | Build | Compile the **original** source (baseline) | 0 errors | Build succeeded, 0 warnings, 0 errors | PASS | console output of the compile check | - |
| BLD-02 | Build | `dotnet restore` of the real solution | packages restored | `NU1301 Unable to load the service index ... 403` (NuGet unreachable) | **BLOCKED** | `evidence_startup_and_build.txt` | executed on the owner's computer (LOC-16, LOC-17, user-confirmed); not reproducible in the sandbox |
| BLD-03 | Build | Compile the **fixed** source (delivered) with the same package assemblies | 0 errors | Build succeeded, 0 warnings, 0 errors | PASS | console output | confirm with a normal `dotnet build` locally |
| RUN-01 | Configuration | Start with the shipped placeholder `appsettings.json` | refuses to start with a clear message | `InvalidOperationException: ConnectionStrings:OracleDb still contains a REPLACE_WITH_... placeholder` | PASS | `evidence_startup_and_build.txt` | - |
| RUN-02 | Startup | Start with injected test configuration (JWT key, unreachable Oracle address) | listens on the configured URL, Development environment | `Now listening on: http://localhost:5099`, `Application started` | PASS | `evidence_startup_and_build.txt` | start with the real database (NOT RUN) |
| SEC-01 | Security | BCrypt.Net-Next verifies the dev-only password hash | true | true | PASS | `evidence_startup_and_build.txt` | - |
| SEC-02 | Security | the same hash rejects a wrong password | false | false | PASS | same | - |
| SEC-03 | Security | the two seeded `$2b$12$` hashes are accepted by the library (format) | no exception | no exception (their passwords are unknown, so only the format is tested) | PASS | same | verify real login against the database (NOT RUN) |

### 1.2 Offline API tests (no database) - executed against the Phase 2 code, repeated in Phase 3 (section 5)
The backend was started with an Oracle address that cannot be reached, so these tests prove only what is decided **before** the database: Swagger, JWT protection, request validation and the error format.

| Test ID | Module | Test description | Expected | Actual | Status | Evidence | Remaining action |
|---|---|---|---|---|---|---|---|
| OFF-01 | Swagger | Swagger JSON is served and lists 28 operations (28 operations found) | HTTP 200 | HTTP 200 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.01 | Authentication / authorization | GET /api/dashboard/stats without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.02 | Authentication / authorization | GET /api/members without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.03 | Authentication / authorization | GET /api/memberships without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.04 | Authentication / authorization | GET /api/bookings without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.05 | Authentication / authorization | GET /api/auth/me without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.06 | Authentication / authorization | POST /api/plans without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.07 | Authentication / authorization | DELETE /api/plans/1 without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.08 | Authentication / authorization | POST /api/trainers without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.09 | Authentication / authorization | PUT /api/classes/1 without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.10 | Authentication / authorization | PATCH /api/memberships/1/status without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.11 | Authentication / authorization | POST /api/memberships/1/renew without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.12 | Authentication / authorization | PATCH /api/bookings/1/status without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-02.13 | Authentication / authorization | PUT /api/members/1 without token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-03 | Authentication / authorization | Malformed token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-04 | Authentication / authorization | Token signed with a different key is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-05 | Authentication / authorization | Expired token is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-06 | Authentication / authorization | Token with wrong issuer is rejected | HTTP 401 | HTTP 401 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-07 | Authentication | Login with empty body -> validation error | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-08 | Authentication | Login without password -> validation error | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-09 | Plans | Create plan with price 0 -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-10 | Plans | Create plan with invalid billing cycle -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-11 | Plans | Create plan with Benefits > 1000 chars -> 400 (was ORA-12899 / HTTP 500 before the fix) | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-12 | Plans | Create plan without planName -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-13 | Fitness classes | Create class with invalid class type -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-14 | Fitness classes | Create class with invalid start time format -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-15 | Fitness classes | Create class with EndTime earlier than StartTime -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-16 | Fitness classes | Create class with capacity 0 -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-17 | Fitness classes | Create class without classDate (binds to 0001-01-01) -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-18 | Trainers | Create trainer with non-+962 phone -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-19 | Trainers | Create trainer with invalid email -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-20 | Trainers | Create trainer with negative experience -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-21 | Memberships | Membership status 'Frozen' is not allowed -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-22 | Bookings | Booking status 'Frozen' is not allowed -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-23 | Members | Register member with invalid phone -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-24 | Members | Register member with invalid gender -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-25 | Members | Register member with planId 0 -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-26 | Members | Register member without dateOfBirth (binds to 0001-01-01) -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-27 | Bookings | Create booking with invalid email -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-28 | Memberships | Membership lookup without parameters -> 400 | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | - |
| OFF-DB-01 | Plans | GET /api/plans with DB down -> 500 JSON, no stack trace / driver text | HTTP 500 | HTTP 500 | PASS | `evidence_fixed_build_run.txt` | needs the database to be DOWN; with a database up, run the Postman collection |
| OFF-DB-02 | Fitness classes | GET /api/classes?scheduleDate=2030-01-01 with DB down -> 500 JSON, no stack trace / driver text | HTTP 500 | HTTP 500 | PASS | `evidence_fixed_build_run.txt` | needs the database to be DOWN; with a database up, run the Postman collection |
| OFF-DB-03 | Authentication / authorization | GET /api/dashboard/stats with DB down -> 500 JSON, no stack trace / driver text | HTTP 500 | HTTP 500 | PASS | `evidence_fixed_build_run.txt` | needs the database to be DOWN; with a database up, run the Postman collection |
| OFF-DB-04 | Fitness classes | Invalid scheduleDate -> 400 (rejected before the database is used) | HTTP 400 | HTTP 400 | PASS | `evidence_fixed_build_run.txt` | needs the database to be DOWN; with a database up, run the Postman collection |

Interpretation limits: a `PASS` for "valid token reaches the service" is not possible offline; a request that passes validation proceeds to the database and ends in HTTP 500 here, so those success paths are covered only by section 5 (NOT RUN).

## 2. Category 2 - Actual local Windows execution (E2 / E3, real Oracle)
Environment reported by the owner: Windows 11, .NET SDK 8.0.428, Oracle Database 21c XE, SQL*Plus 21.3, PDB `XEPDB1`, port 1521, schema `GYM_ADMIN`, backend `http://localhost:5042`, Swagger `http://localhost:5042/swagger`, ASP.NET Core `Development`.
These results were **not** re-executed by the preparer. The Phase 1+2 package was the version used for these runs (the Phase 3 changes are listed in section 6 as NOT RUN).

| ID | Test | Result | Evidence level |
|---|---|---|---|
| LOC-01 | .NET 8 SDK installation (8.0.428) | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-02 | Oracle Database 21c XE installation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-03 | Oracle Listener startup | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-04 | XEPDB1 in READ WRITE status | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-05 | GYM_ADMIN creation | PASS after manual privilege correction (`CREATE SEQUENCE` and `CREATE PROCEDURE` granted by hand because the old script 00 failed; AUDIT_REPORT I-28) | User-reported (listed as PASS in the owner's results) |
| LOC-06 | Creation of all seven tables | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-07 | Index creation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-08 | Membership management package compilation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-09 | Class management package compilation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-10 | Booking management package compilation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-11 | Package specifications and bodies VALID | PASS | User-confirmed verbally |
| LOC-12 | USER_ERRORS check | PASS | User-confirmed verbally |
| LOC-13 | Seed data installation | PASS | User-confirmed verbally |
| LOC-14 | Administrator seed installation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-15 | Database installation verification (99_verify_installation.sql) | PASS | User-confirmed verbally |
| LOC-16 | NuGet package restoration (dotnet restore) | PASS | User-confirmed verbally |
| LOC-17 | Backend build (dotnet build) | PASS | User-confirmed verbally |
| LOC-18 | Backend startup (dotnet run, port 5042) | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-19 | Swagger startup (http://localhost:5042/swagger) | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-20 | Real Oracle database connectivity | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-21 | GET /api/Plans - returned existing Oracle records (Plan ID 1, Essential Monthly, PLN-MON, Monthly, 30 days, 55 JOD, success true, message "Membership plans retrieved.") | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-22 | Invalid administrator login | PASS - HTTP 401 | User-reported (listed as PASS in the owner's results) |
| LOC-23 | Valid administrator login | PASS | User-confirmed verbally |
| LOC-24 | JWT generation | PASS | User-reported (listed as PASS in the owner's results) |
| LOC-25 | JWT authorization | PASS after correcting how the token was copied | User-reported (listed as PASS in the owner's results) |
| LOC-26 | GET /api/Auth/me (authenticated administrator profile) | PASS | User-confirmed verbally |
| LOC-27 | GET /api/Members | PASS | User-confirmed verbally |
| LOC-28 | GET /api/Memberships | PASS | User-confirmed verbally |
| LOC-29 | GET /api/Trainers | PASS | User-confirmed verbally |
| LOC-30 | GET /api/Classes | PASS | User-confirmed verbally |
| LOC-31 | GET /api/Bookings | PASS | User-confirmed verbally |
| LOC-32 | GET /api/Dashboard/stats | PASS | User-confirmed verbally |
| LOC-33 | POST /api/Trainers - create a test trainer | PASS | User-confirmed verbally |
| LOC-34 | Retrieve the newly created trainer (through GET /api/Trainers) | PASS | User-confirmed verbally |

Totals: 34 results reported, 34 PASS, 0 FAIL (18 user-reported at E2, 16 user-confirmed verbally at E3).
Endpoints touched manually at least once: **10 of 28** (`POST /api/Auth/login`, `GET /api/Auth/me`, `GET /api/Plans`, `GET /api/Members`, `GET /api/Memberships`, `GET /api/Trainers`, `GET /api/Classes`, `GET /api/Bookings`, `GET /api/Dashboard/stats`, `POST /api/Trainers`). **It is not claimed that all 28 endpoints were tested.**
The `GET /api/Plans` record (Plan 1, Essential Monthly, PLN-MON, 30 days, 55 JOD) is the owner's description of the response; it confirms backend-to-Oracle data retrieval at level E2.

## 3. Category 3 - Screenshot-supported results
The owner states that some of the results in section 2 are supported by screenshots. No screenshot was provided to the preparer and none is included in the package, so **no result is recorded here as screenshot-verified**. If screenshots are attached to the submission, map them to the IDs `LOC-01` ... `LOC-34`.

## 4. Category 4 - User-confirmed manual results (E3)
LOC-11, LOC-12, LOC-13, LOC-15, LOC-16, LOC-17, LOC-23, LOC-26, LOC-27, LOC-28, LOC-29, LOC-30, LOC-31, LOC-32, LOC-33, LOC-34.
Verbal confirmation only. Treat as reported, not as verified evidence.

## 5. Category 5 - Independently executed Phase 3 tests
### 5.1 Runtime checks (E1)
| ID | Test | Expected | Actual | Status | Evidence |
|---|---|---|---|---|---|
| P3-01 | Compile the final `BACKEND` source tree extracted from the final ZIP (package-assembly harness, not NuGet) | 0 errors | Build succeeded, 0 warnings, 0 errors | PASS | console output (re-run when packaging) |
| P3-02 | Start the final build with injected test configuration (random JWT key, unreachable Oracle address, Development) | listens on the configured URL | `Now listening on: http://localhost:5099`, `Application started` | PASS | `evidence_phase3_rerun.txt` |
| P3-03 | Re-run the 44 offline API tests against the final build (`--db-offline`) | 44 PASS | **44 PASS, 0 FAIL**, identical results to the Phase 2 run | PASS | `evidence_phase3_rerun.txt` |

The backend source code was **not changed in Phase 3**; these runs confirm that the delivered tree still behaves as in Phase 2. They are not Oracle integration tests.

### 5.2 Static checks (E4 - not runtime tests, not counted as PASS above)
| Check | Result |
|---|---|
| Revised `00_create_user_and_grants.sql`: nothing follows a statement terminator, only one `&` substitution, 3 PL/SQL blocks all terminated by `/`, BEGIN/END balanced, exactly four `GRANT` statements (no DBA / ANY), password rule emulated on 11 sample passwords | consistent. **The script was not executed on Oracle (NOT RUN).** |
| ERD vs `01_create_tables.sql` (script) | 7 tables, all 67 drawn columns with identical data types and lengths. Differences: `CREATED_AT` of `MEMBERSHIP_PLANS` and `FITNESS_CLASSES` exist in the database but are not drawn; the original ERD named two triggers that no script creates. `ERD.png` was revised accordingly (footnote + labels). |
| EF Core model vs Oracle DDL (Phase 2 script) | 7 tables, 69 columns, 0 mismatches |
| Postman collection | valid JSON, 96 requests, all 28 endpoints present, 7 requests that send `DELETE` with a token are labelled `[DESTRUCTIVE]` (the 8th `DELETE` is the unauthenticated 401 check), `baseUrl` configurable (collection variable + environment), no token or password in either file |
| SQL filenames in README / guides vs the files in `DATABASE/` | identical |
| Secret scan of the final tree (password/key assignments, JWT-looking strings, local paths) | no real credential found (the only fixed credential is the documented dev-only test password) |
| PL/SQL packages | read and reviewed; they compiled on the owner's computer (LOC-08..LOC-12); functional behaviour not executed |

## 6. Category 6 - Remaining NOT RUN and BLOCKED tests
### 6.1 Not executed anywhere yet
| ID | Test | Status | Why / what to do |
|---|---|---|---|
| NR-01 | Revised `DATABASE/00_create_user_and_grants.sql` on Oracle 21c XE (expected: `SUCCESS - GYM_ADMIN is ready.`, 4 privileges, no echo of the password) | **NOT RUN** | changed after the owner's run; execute it (INSTALLATION_GUIDE part 6) |
| NR-02 | PL/SQL packages executed directly (`db_package_tests.sql`, expected `PASS: 15 FAIL: 0`, and the examples in DATABASE_SETUP section 9) | **NOT RUN** | compilation was reported, behaviour was never executed |
| NR-03 | Update endpoints (PUT plans, trainers, classes, members) | **NOT RUN** | not tested by the owner |
| NR-04 | Delete endpoints (DELETE plans, trainers, classes) and the FK-protection cases | **NOT RUN** | |
| NR-05 | Complete member registration with membership (`POST /api/Members/register`) | **NOT RUN** | |
| NR-06 | Membership status change and renewal | **NOT RUN** | |
| NR-07 | Booking creation, booking status update and cancellation, capacity and duplicate rules, transaction behaviour under load | **NOT RUN** | |
| NR-08 | Plan / class creation (`POST /api/Plans`, `POST /api/Classes`) | **NOT RUN** | only `POST /api/Trainers` was exercised |
| NR-09 | Role separation (`Admin` vs `SuperAdmin`) | **NOT RUN** | the code contains no role-based authorization (all protected endpoints only require a valid token, issue I-19), so there is nothing to test beyond "authenticated or not" |
| NR-10 | Unauthorized (401) behaviour with the **real** database | **NOT RUN** | the 401 cases without a database passed (E1, section 1.2); the invalid-login 401 is user-reported (LOC-22) |
| NR-11 | Duplicate-record handling, foreign-key validation and invalid-input handling against Oracle | **NOT RUN** | validation that happens before the database passed offline (E1) |
| NR-12 | Dashboard consistency (counter arithmetic against the data) | **NOT RUN** | the endpoint answered (LOC-32), values were not checked |
| NR-13 | Postman collection run (all 96 requests, section 6.3) | **NOT RUN** | Postman was not available to the preparer; the collection was not changed in logic in Phase 3 (only labels and the `baseUrl` fallback) |
| NR-14 | `dotnet restore`/`dotnet build` of the **final** package on the owner's computer | **NOT RUN** | the Phase 1+2 package restored and built there (LOC-16, LOC-17); the final package differs only in documentation, SQL and Postman files, but it has not been built on that machine |

### 6.2 Blocked
| ID | Test | Status | Reason |
|---|---|---|---|
| BLD-02 | `dotnet restore` in the preparation sandbox | **BLOCKED** | NuGet unreachable (HTTP 403); not an issue on a normal Windows computer |
| BLK-01 | Any Oracle execution by the preparer | **BLOCKED** | no Oracle Database in the preparation environment, and no authorization to use an external database |

The detailed lists follow.

### 6.3 PL/SQL package tests (`TESTS/database/db_package_tests.sql`, rolled back at the end)
| Test ID | Module | Description | Expected | Actual | Status | Remaining action |
|---|---|---|---|---|---|---|
| DBP-T01 | Booking | booking into a full class (class 8, capacity 2) | ORA-20001 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T02 | Booking | booking with invalid status | ORA-20002 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T03 | Booking | booking a nonexistent class | ORA-20012 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T04 | Booking | valid booking (class 5, member 1) | success | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T05 | Booking | new booking row exists with status Confirmed | 1 row | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T06 | Booking | same member books the same class again | ORA-00001 (unique index UQ_BOOKINGS_ACTIVE_MEMBER) | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T07 | Booking | cancel the booking | success | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T08 | Booking | booking status is now Cancelled | Cancelled | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T09 | Classes | reduce capacity of class 8 below its 2 active bookings | ORA-20003 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T10 | Classes | capacity 0 | ORA-20002 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T11 | Classes | capacity change on nonexistent class | ORA-20004 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T12 | Memberships | membership for nonexistent plan | ORA-20010 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T13 | Memberships | membership with defaults succeeds | success | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T13b | Memberships | end date = start + 30 days and price = 55 (plan 1) | as stated | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |
| DBP-T14 | Memberships | update nonexistent membership | ORA-20011 | not executed | NOT RUN | run `db_package_tests.sql` (SQL*Plus) |

### 6.4 Postman collection - 96 requests, covering all 28 endpoints (NOT RUN)
Expected status is the one asserted inside each request. Some of the same endpoints were called manually through Swagger by the owner (section 2); that is **not** a run of the collection, so these stay NOT RUN. Requests whose name contains [DESTRUCTIVE] send DELETE. Equivalent checks that need no database were executed in section 4 (noted in the last column where an offline test covers the same behaviour).

| Test ID | Module | Request / description | Expected HTTP | Actual | Status | Offline equivalent executed |
|---|---|---|---|---|---|---|
| PM-1.1 | Authentication | POST Login - valid administrator | 200 | not executed | NOT RUN | - |
| PM-1.2 | Authentication | POST Login - wrong password | 401 | not executed | NOT RUN | - |
| PM-1.3 | Authentication | POST Login - unknown user | 401 | not executed | NOT RUN | - |
| PM-1.4 | Authentication | POST Login - missing password (validation) | 400 | not executed | NOT RUN | OFF-08 |
| PM-1.5 | Authentication | GET Me - with token | 200 | not executed | NOT RUN | - |
| PM-1.6 | Authentication | GET Me - without token | 401 | not executed | NOT RUN | OFF-02.05 |
| PM-1.7 | Authentication | GET Protected endpoint - invalid token | 401 | not executed | NOT RUN | OFF-03 |
| PM-2.1 | Plans | GET List plans (public) | 200 | not executed | NOT RUN | - |
| PM-2.2 | Plans | GET List only available plans | 200 | not executed | NOT RUN | - |
| PM-2.3 | Plans | GET Get plan by id | 200 | not executed | NOT RUN | - |
| PM-2.4 | Plans | GET Get plan - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-2.5 | Plans | POST Create plan - valid | 201 | not executed | NOT RUN | - |
| PM-2.6 | Plans | POST Create plan - duplicate name/code | 409 | not executed | NOT RUN | - |
| PM-2.7 | Plans | POST Create plan - invalid price (0) | 400 | not executed | NOT RUN | OFF-09 |
| PM-2.8 | Plans | POST Create plan - missing name | 400 | not executed | NOT RUN | OFF-12 |
| PM-2.9 | Plans | POST Create plan - without token | 401 | not executed | NOT RUN | OFF-02.06 |
| PM-2.10 | Plans | PUT Update plan | 200 | not executed | NOT RUN | - |
| PM-2.11 | Plans | PUT Update plan - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-2.12 | Plans | DELETE Delete plan (unused plan created above) | 200 | not executed | NOT RUN | - |
| PM-2.13 | Plans | DELETE Delete plan - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-2.14 | Plans | DELETE Delete plan - without token | 401 | not executed | NOT RUN | OFF-02.07 |
| PM-3.1 | Trainers | GET List trainers (public) | 200 | not executed | NOT RUN | - |
| PM-3.2 | Trainers | GET List active trainers only | 200 | not executed | NOT RUN | - |
| PM-3.3 | Trainers | POST Create trainer - valid | 200 | not executed | NOT RUN | - |
| PM-3.4 | Trainers | POST Create trainer - duplicate email | 409 | not executed | NOT RUN | - |
| PM-3.5 | Trainers | POST Create trainer - invalid phone (not +962) | 400 | not executed | NOT RUN | OFF-18 |
| PM-3.6 | Trainers | POST Create trainer - invalid email | 400 | not executed | NOT RUN | OFF-19 |
| PM-3.7 | Trainers | POST Create trainer - without token | 401 | not executed | NOT RUN | OFF-02.08 |
| PM-3.8 | Trainers | PUT Update trainer | 200 | not executed | NOT RUN | - |
| PM-3.9 | Trainers | PUT Update trainer - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-3.10 | Trainers | POST Create a throw-away trainer (for the delete test) | 200 | not executed | NOT RUN | - |
| PM-3.11 | Trainers | DELETE Delete trainer without classes | 200 | not executed | NOT RUN | - |
| PM-4.1 | Fitness classes | GET List classes (public) | 200 | not executed | NOT RUN | - |
| PM-4.2 | Fitness classes | GET List classes - filter by type | 200 | not executed | NOT RUN | - |
| PM-4.3 | Fitness classes | GET List classes - invalid scheduleDate | 400 | not executed | NOT RUN | OFF-DB-04 |
| PM-4.4 | Fitness classes | POST Create class - valid (capacity 5) | 201 | not executed | NOT RUN | - |
| PM-4.5 | Fitness classes | GET Get class by id | 200 | not executed | NOT RUN | - |
| PM-4.6 | Fitness classes | GET Get class - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-4.7 | Fitness classes | POST Create class - invalid class type | 400 | not executed | NOT RUN | OFF-13 |
| PM-4.8 | Fitness classes | POST Create class - invalid time format | 400 | not executed | NOT RUN | OFF-14 |
| PM-4.9 | Fitness classes | POST Create class - end time before start time | 400 | not executed | NOT RUN | OFF-15 |
| PM-4.10 | Fitness classes | POST Create class - capacity 0 | 400 | not executed | NOT RUN | OFF-16 |
| PM-4.11 | Fitness classes | POST Create class - nonexistent trainer | 404 | not executed | NOT RUN | - |
| PM-4.12 | Fitness classes | POST Create class - without token | 401 | not executed | NOT RUN | - |
| PM-4.13 | Fitness classes | PUT Update class | 200 | not executed | NOT RUN | - |
| PM-4.14 | Fitness classes | PUT Update class - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-4.15 | Fitness classes | POST Create a second class (used for the delete test) | 201 | not executed | NOT RUN | - |
| PM-4.16 | Fitness classes | DELETE Delete class without bookings | 200 | not executed | NOT RUN | - |
| PM-4.17 | Fitness classes | DELETE Delete class - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-5.1 | Members | POST Register member + membership - valid | 201 | not executed | NOT RUN | - |
| PM-5.2 | Members | POST Register member - duplicate email | 409 | not executed | NOT RUN | - |
| PM-5.3 | Members | POST Register member - duplicate phone | 409 | not executed | NOT RUN | - |
| PM-5.4 | Members | POST Register member - invalid phone | 400 | not executed | NOT RUN | OFF-23 |
| PM-5.5 | Members | POST Register member - invalid gender | 400 | not executed | NOT RUN | OFF-24 |
| PM-5.6 | Members | POST Register member - under 14 years old | 400 | not executed | NOT RUN | - |
| PM-5.7 | Members | POST Register member - start date in the past | 400 | not executed | NOT RUN | - |
| PM-5.8 | Members | POST Register member - nonexistent plan | 404 | not executed | NOT RUN | - |
| PM-5.9 | Members | POST Register member - missing date of birth | 400 | not executed | NOT RUN | OFF-26 |
| PM-5.10 | Members | GET List members | 200 | not executed | NOT RUN | - |
| PM-5.11 | Members | GET List members - without token | 401 | not executed | NOT RUN | OFF-02.02 |
| PM-5.12 | Members | PUT Update member | 200 | not executed | NOT RUN | - |
| PM-5.13 | Members | PUT Update member - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-6.1 | Memberships | GET Lookup membership by reference + email (public) | 200 | not executed | NOT RUN | - |
| PM-6.2 | Memberships | GET Lookup - wrong email | 404 | not executed | NOT RUN | - |
| PM-6.3 | Memberships | GET Lookup - missing parameters | 400 | not executed | NOT RUN | OFF-28 |
| PM-6.4 | Memberships | GET Confirmation by reference number (public) | 200 | not executed | NOT RUN | - |
| PM-6.5 | Memberships | GET Confirmation - nonexistent reference | 404 | not executed | NOT RUN | - |
| PM-6.6 | Memberships | GET List memberships | 200 | not executed | NOT RUN | - |
| PM-6.7 | Memberships | GET List memberships - without token | 401 | not executed | NOT RUN | OFF-02.03 |
| PM-6.8 | Memberships | PATCH Update membership status to Cancelled | 200 | not executed | NOT RUN | - |
| PM-6.9 | Memberships | PATCH Update membership status - invalid value | 400 | not executed | NOT RUN | OFF-21 |
| PM-6.10 | Memberships | PATCH Update membership status - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-6.11 | Memberships | POST Renew membership (reactivates it and extends the end date) | 200 | not executed | NOT RUN | - |
| PM-6.12 | Memberships | POST Renew membership - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-6.13 | Memberships | POST Renew membership - without token | 401 | not executed | NOT RUN | OFF-02.11 |
| PM-7.1 | Bookings | POST Book a class seat - valid | 200 | not executed | NOT RUN | - |
| PM-7.2 | Bookings | POST Book the same class again (duplicate) | 409 | not executed | NOT RUN | - |
| PM-7.3 | Bookings | POST Book - wrong email for reference | 404 | not executed | NOT RUN | - |
| PM-7.4 | Bookings | POST Book - nonexistent class | 404 | not executed | NOT RUN | - |
| PM-7.5 | Bookings | POST Book - invalid email format | 400 | not executed | NOT RUN | OFF-27 |
| PM-7.6 | Bookings | GET Class shows the booked seat | 200 | not executed | NOT RUN | - |
| PM-7.7 | Bookings | GET List bookings | 200 | not executed | NOT RUN | - |
| PM-7.8 | Bookings | GET List bookings - without token | 401 | not executed | NOT RUN | OFF-02.04 |
| PM-7.9 | Bookings | PATCH Update booking status to Attended | 200 | not executed | NOT RUN | - |
| PM-7.10 | Bookings | PATCH Update booking status to Cancelled | 200 | not executed | NOT RUN | - |
| PM-7.11 | Bookings | PATCH Booking status - invalid value | 400 | not executed | NOT RUN | OFF-22 |
| PM-7.12 | Bookings | PATCH Booking status - nonexistent id | 404 | not executed | NOT RUN | - |
| PM-7.13 | Bookings | POST Re-book after cancellation is allowed | 200 | not executed | NOT RUN | - |
| PM-7.14 | Bookings | PATCH Book with a non-Active membership is refused | 200 | not executed | NOT RUN | - |
| PM-7.15 | Bookings | POST Book - membership not Active | 409 | not executed | NOT RUN | - |
| PM-7.16 | Bookings | POST Restore membership to Active (renew) | 200 | not executed | NOT RUN | - |
| PM-8.1 | Dashboard | GET Dashboard statistics | 200 | not executed | NOT RUN | - |
| PM-8.2 | Dashboard | GET Dashboard statistics - without token | 401 | not executed | NOT RUN | OFF-02.01 |
| PM-9.1 | Constraints | DELETE Delete trainer that still has a class (must be refused) | 409 | not executed | NOT RUN | - |
| PM-9.2 | Constraints | GET Verify test class A still exists (it has booking history, so it is kept) | 200 | not executed | NOT RUN | - |
| PM-9.3 | Constraints | DELETE Delete trainer - nonexistent id | 404 | not executed | NOT RUN | - |

## 7. Summary
| Category | Executed | PASS | FAIL | NOT RUN | BLOCKED |
|---|---|---|---|---|---|
| 1. Phase 1+2 offline (E1) | 51 | 51 | 0 | - | 1 |
| 2-4. Local Windows + Oracle (E2/E3, user-reported) | 34 | 34 | 0 | - | - |
| 5. Phase 3 independent runtime (E1) | 3 | 3 | 0 | - | - |
| 6. Remaining (section 6) | 0 | - | - | 14 test groups (including 96 Postman requests and 15 package checks) | 2 |

Not claimed: that all 28 endpoints work, that update / delete / registration / booking flows work against Oracle, or that the final archive has been run on Oracle.

## 8. Remaining actions (in order)
1. Re-run the revised script 00 (NR-01) and `99_verify_installation.sql`.
2. `db_package_tests.sql` (NR-02).
3. Start the backend, run the Postman collection against a **development** database (NR-03..NR-13) and record every result here; investigate every FAIL.
4. `dotnet restore` and `dotnet build` of the final package (NR-14).
5. `TESTS/MANUAL_VERIFICATION_CHECKLIST.md`.
