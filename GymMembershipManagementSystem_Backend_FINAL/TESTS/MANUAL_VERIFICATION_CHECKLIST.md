# Manual Verification Checklist (final)

Tick each box on **your** machine, on a **development** database. Legend: **[reported]** = the project owner reported this as done on Windows 11 / Oracle 21c XE during Phase 3 (no artefact is included in the package); **[offline]** = executed by the preparer without a database; unmarked = **NOT RUN** - do it and record the result in `TESTING_REPORT.md`.

## A. Software
- [x] [reported] `dotnet --version` prints `8.0.x` (8.0.428)
- [x] [reported] Oracle service and listener running; `XEPDB1` is `READ WRITE`

## B. Database (SQL*Plus, folder `DATABASE`)
- [ ] **Revised** `@00_create_user_and_grants.sql` as `SYS AS SYSDBA` / `SYSTEM` inside `XEPDB1` prints `SUCCESS - GYM_ADMIN is ready.`; the password is not echoed; the privilege list shows exactly CREATE PROCEDURE, CREATE SEQUENCE, CREATE SESSION, CREATE TABLE
- [ ] Running script 00 inside `CDB$ROOT` stops with ORA-20901 (negative test)
- [x] [reported] `CONNECT GYM_ADMIN@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))"` works; `SHOW USER` -> `GYM_ADMIN`
- [x] [reported] `01` 7 tables and indexes; `02`, `03`, `04` packages compiled; `05` and `06` seed data
- [x] [reported] `99_verify_installation.sql`: all objects `VALID`; `USER_ERRORS` no rows
- [ ] Row counts 2 / 4 / 8 / 8 / 6 / 9 / 10 (read them in the `99` output)
- [ ] `@..\TESTS\database\db_package_tests.sql` -> `PASS: 15   FAIL: 0`
- [ ] The SQL examples in `DATABASE_SETUP.md` section 9 give the stated results
- [x] [reported] `DATABASE\dev-only\DEV_ONLY_set_known_admin_passwords.sql` updated 2 administrators (test database only)

## C. Backend
- [x] `appsettings.json` contains only placeholders [offline]
- [x] [reported] connection string set through user-secrets (verified descriptor format); JWT key stored in user-secrets
- [x] [reported] `dotnet restore`, `dotnet build`, `dotnet run` (port 5042) - Phase 1+2 package
- [ ] `dotnet restore` + `dotnet build` of the **final** package
- [x] [offline] starting with a placeholder stops with a clear message
- [x] [reported] `http://localhost:5042/swagger` opens (28 operations found offline)

## D. Security
- [x] [offline] protected endpoints without a token -> 401
- [x] [reported] wrong password -> 401; valid login -> token; `GET /api/Auth/me` 200 with the token
- [x] [offline] malformed / expired / wrong-key / wrong-issuer token -> 401
- [x] [offline] database failure -> generic 500 JSON, no stack trace
- [ ] Rotate the JWT key (`INSTALLATION_GUIDE.md` part 11), restart, confirm that an old token now returns 401
- [ ] No password, token or `secrets.json` in the folder you submit

## E. Modules (Postman folders 1-9 or Swagger)
- [ ] 1 Authentication - [ ] 2 Plans - [ ] 3 Trainers - [ ] 4 Classes - [ ] 5 Members - [ ] 6 Memberships - [ ] 7 Bookings - [ ] 8 Dashboard - [ ] 9 Constraints
- [x] [reported] only: the GET list endpoints, `GET /api/Plans`, `POST /api/Trainers`
- [ ] Postman collection runner: all tests green; record failures in `TESTING_REPORT.md`

## F. Business rules (confirm in the database after the Postman run)
- [ ] A registered member has one membership with `END_DATE = START_DATE + plan duration`, `PRICE_PAID = plan price`, currency `JOD`
- [ ] Start date = today -> `Active`; later start date -> `Pending`
- [ ] A class never has more `Confirmed`/`Attended` bookings than its capacity
- [ ] The same member cannot hold two non-cancelled bookings of one class; after cancelling, booking again works
- [ ] A plan with memberships, a trainer with classes and a class with bookings cannot be deleted (HTTP 409)
- [ ] Dashboard `activeMemberships` = sum of `activeMembershipsByPlan`
- [ ] Role separation: there is none in the code (every valid token reaches every protected endpoint) - decide whether the evaluator expects it

## G. Before you submit
- [ ] Open the **full** submission e-mail (the screenshot showed only the first requirement) and compare it with `SUBMISSION_CHECKLIST.md`
- [ ] Decide the open items in `AUDIT_REPORT.md` (I-15, I-16, I-17, I-34)
- [ ] The ZIP contains no `bin`, `obj`, `.vs`, `appsettings.Development.json`, secrets or frontend
