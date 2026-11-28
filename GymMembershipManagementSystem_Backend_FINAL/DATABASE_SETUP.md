# Database Setup (Oracle)

Target: Oracle Database 21c Express Edition (verified), also 19c / Free 23ai. Schema user **`GYM_ADMIN`**, pluggable database **`XEPDB1`** (`FREEPDB1` on Free 23ai), port 1521.
Step-by-step instructions for beginners are in `INSTALLATION_GUIDE.md` (parts 3-9, 15). This file is the technical reference.

> **Verification status.** Executed on a real Oracle 21c XE (Windows 11, SQL*Plus 21.3) by the project owner, who reported: listener running, `XEPDB1` READ WRITE, `GYM_ADMIN` created (after a manual privilege correction), all seven tables and the indexes created, the three packages compiled, package specifications/bodies `VALID`, `USER_ERRORS` clean, seed data and administrator seed installed, `99_verify_installation.sql` passed. These are **user-reported results** (some with screenshots that are not part of this package) - see `TESTING_REPORT.md` for the evidence level of each line.
> **Not yet executed on Oracle:** the rewritten `00_create_user_and_grants.sql` (changed after that run), `TESTS/database/db_package_tests.sql`, and the direct execution of the stored procedures. Compilation success is **not** functional verification of the packages.

## Oracle XE installation and XEPDB1
1. Install Oracle Database XE 21c, keep port 1521, choose the `SYS`/`SYSTEM` password. The installer creates the container database `XE` and the pluggable database `XEPDB1`.
2. Check the pluggable database (SQL*Plus, `sqlplus / as sysdba`): `SELECT NAME, OPEN_MODE FROM V$PDBS;` -> `XEPDB1  READ WRITE`. If `MOUNTED`: `ALTER PLUGGABLE DATABASE XEPDB1 OPEN;`
3. Work inside it: `ALTER SESSION SET CONTAINER = XEPDB1;` then `SHOW CON_NAME` -> `XEPDB1`.

## Verified SQL*Plus connection descriptor
Easy Connect strings (`localhost:1521/XEPDB1`, `//127.0.0.1:1521/XEPDB1`) failed on the test computer with `ORA-12154`. The full descriptor worked and is the primary method:
```
CONNECT GYM_ADMIN@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))"
SHOW USER
SELECT SYS_CONTEXT('USERENV','CON_NAME') FROM DUAL;
```
The password is typed at the prompt (hidden), never on the command line. The same descriptor, inside `Data Source=...;User Id=GYM_ADMIN;Password=...;`, is the backend connection string (user-secret `ConnectionStrings:OracleDb`).

## Schema creation and grants (script 00)
Run as `SYSTEM` or `SYS AS SYSDBA` inside `XEPDB1`. `GYM_ADMIN` receives **exactly**: `CREATE SESSION`, `CREATE TABLE`, `CREATE SEQUENCE` (needed for the identity columns), `CREATE PROCEDURE` (needed for the PL/SQL packages) and `QUOTA UNLIMITED ON USERS`. No `DBA`, no `ANY` privileges, no `CREATE VIEW` / `CREATE TRIGGER` (nothing in the project creates a view or a trigger).
The script stops with an error if it is run in `CDB$ROOT`, with an account that cannot create users, with a password that breaks the documented rules, or if a privilege/quota/status check fails afterwards. `SUCCESS` is printed only after all checks passed. The password is entered with hidden input (`ACCEPT ... HIDE`) and `SET VERIFY OFF` prevents SQL*Plus from printing the substituted value.

## 1. Script inventory and execution order

| Order | Script | Run as | Origin | Notes |
|---|---|---|---|---|
| 0 | `00_create_user_and_grants.sql` | `SYSTEM` or `SYS AS SYSDBA`, inside `XEPDB1` (SQL*Plus) | **new, rewritten in Phase 3** | Creates `GYM_ADMIN` only if missing (never drops anything); hidden password prompt (not stored, not echoed). Grants `CREATE SESSION/TABLE/SEQUENCE/PROCEDURE` + quota, verifies them, stops on any error. |
| 1 | `01_create_tables.sql` | `GYM_ADMIN` | original `GYM_ADMIN_tables_pkg.sql` (tables + indexes part), content unchanged | 7 tables, 9 indexes |
| 2 | `02_pkg_membership_management.sql` | `GYM_ADMIN` | original (package part), unchanged | `PKG_MEMBERSHIP_MANAGEMENT` |
| 3 | `03_pkg_class_management.sql` | `GYM_ADMIN` | original (package part), unchanged | `PKG_CLASS_MANAGEMENT` |
| 4 | `04_pkg_booking_management.sql` | `GYM_ADMIN` | original (package part), unchanged | `PKG_BOOKING_MANAGEMENT` |
| 5 | `05_seed_data.sql` | `GYM_ADMIN` | original `GYM_ADMIN_table_insert.sql`, unchanged | needs 01-04; run once |
| 6 | `06_seed_admins.sql` | `GYM_ADMIN` | original `GYM_ADMIN_admin_insert.sql`, unchanged | BCrypt hashes only |
| 99 | `99_verify_installation.sql` | `GYM_ADMIN` | **new** | read-only checks |
| - | `dev-only/DEV_ONLY_drop_all_objects.sql` | `GYM_ADMIN` | **new, destructive** | test schemas only; requires typing `YES` |
| - | `dev-only/DEV_ONLY_set_known_admin_passwords.sql` | `GYM_ADMIN` | **new** | test schemas only; sets a documented throw-away password |
| - | `../TESTS/database/db_package_tests.sql` | `GYM_ADMIN` | **new** | 15 checks of the packages; rolls back; **not yet executed** |

Why the original combined file was split: `GYM_ADMIN_tables_pkg.sql` contained lines made of `/////...` between the packages. That is not SQL, so *Run Script* stops with an error at those lines, and the file also mixed tables and three packages without a documented order. The package source code itself was **not changed**.

The normal installation (0-6, 99) contains **no `DROP` statement**.

## 2. Tables (7) - match the ERD

| Table | PK (identity) | Unique | Foreign keys | Check constraints |
|---|---|---|---|---|
| `ADMINS` | `ADMIN_ID` | `USERNAME`, `EMAIL` | - | `ROLE IN ('Admin','SuperAdmin')`, `IS_ACTIVE IN (0,1)` |
| `MEMBERSHIP_PLANS` | `PLAN_ID` | `PLAN_NAME`, `PLAN_CODE` | - | cycle in Monthly/Quarterly/Annual, `DURATION_DAYS>0`, `PRICE>0`, `CURRENCY='JOD'`, `IS_AVAILABLE IN (0,1)` |
| `MEMBERS` | `MEMBER_ID` | `EMAIL`, `PHONE_NUMBER` | - | gender in Male/Female/Other/Prefer not to say |
| `MEMBERSHIPS` | `MEMBERSHIP_ID` | `REFERENCE_NUMBER` | `MEMBER_ID`->MEMBERS, `PLAN_ID`->MEMBERSHIP_PLANS | `END_DATE>START_DATE`, `PRICE_PAID>=0`, `CURRENCY='JOD'`, status in Active/Pending/Expired/Cancelled |
| `TRAINERS` | `TRAINER_ID` | `EMAIL` | - | `EXPERIENCE_YEARS>=0`, `IS_ACTIVE IN (0,1)` |
| `FITNESS_CLASSES` | `CLASS_ID` | - | `TRAINER_ID`->TRAINERS | type in Yoga/Cardio/Strength Training/Spinning, `CAPACITY>0`, `IS_ACTIVE IN (0,1)` |
| `CLASS_BOOKINGS` | `BOOKING_ID` | `BOOKING_REFERENCE`; function-based unique index `UQ_BOOKINGS_ACTIVE_MEMBER` (one non-cancelled booking per member per class) | `CLASS_ID`->FITNESS_CLASSES, `MEMBER_ID`->MEMBERS | status in Confirmed/Attended/Cancelled |

Identity columns use `GENERATED BY DEFAULT ON NULL AS IDENTITY` (Oracle 12c+; each one creates a system sequence, hence the `CREATE SEQUENCE` privilege). No triggers, views or standalone sequences exist (see 5).

## 3. PL/SQL packages (3 packages, 6 public procedures)

| Package.procedure | Parameters (`IN` unless noted) | Raises |
|---|---|---|
| `PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP` | `P_REFERENCE_NUMBER`, `P_MEMBER_ID`, `P_PLAN_ID`, `P_START_DATE`, `P_STATUS='Active'`, `P_END_DATE=NULL`, `P_PRICE_PAID=NULL`, `P_CURRENCY=NULL` | -20010 plan not found |
| `PKG_MEMBERSHIP_MANAGEMENT.UPDATE_MEMBERSHIP` | `P_MEMBERSHIP_ID`, `P_PLAN_ID`, `P_START_DATE`, `P_END_DATE=NULL`, `P_PRICE_PAID=NULL`, `P_CURRENCY=NULL` | -20011 membership/plan not found |
| `PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY` | `P_CLASS_ID`, `P_NEW_CAPACITY` | -20002 capacity <= 0, -20003 below active bookings, -20004 class not found |
| `PKG_BOOKING_MANAGEMENT.CREATE_BOOKING` | `P_BOOKING_REFERENCE`, `P_CLASS_ID`, `P_MEMBER_ID`, `P_STATUS='Confirmed'` | -20001 class full, -20002 invalid status, -20012 class not found, -20014 class inactive |
| `PKG_BOOKING_MANAGEMENT.UPDATE_BOOKING` | `P_BOOKING_ID`, `P_CLASS_ID`, `P_STATUS` | -20001, -20002, -20012, -20013 booking not found, -20014 |
| `PKG_BOOKING_MANAGEMENT.CANCEL_BOOKING` | `P_BOOKING_ID` | -20013, -20012, -20014 |

Private helpers inside `PKG_BOOKING_MANAGEMENT`: `VALIDATE_STATUS`, `LOCK_CLASS` (row lock with `SELECT ... FOR UPDATE`, ordered by class id in `UPDATE_BOOKING` to avoid deadlocks). No procedure uses `OUT` parameters or `REF CURSOR`; none commits - the caller owns the transaction.

Error number `-20002` is used for two different input errors (invalid booking status, capacity <= 0). The backend maps it to HTTP 400 for both.

## 4. How the backend uses the database

| Aspect | Backend (Entity Framework Core, `GymDbContext`) | Oracle | Result |
|---|---|---|---|
| Table / column names | explicit `ToTable(...)` / `HasColumnName(...)` for all 7 tables, 69 columns | as in section 2 | **0 differences** (checked by script: names, `VARCHAR2` lengths, `NUMBER(10,2)` / `DATE` types, NOT NULL vs required) |
| Booleans | C# `bool` converted to `int` | `NUMBER(1)` with `IN (0,1)` check | compatible |
| Dates | `DATE` columns mapped with `HasColumnType("DATE")`; audit columns `TIMESTAMP` <-> `DateTime` | `DATE` / `TIMESTAMP` | compatible; business dates use Asia/Amman |
| Class time of day | C# `string` `HH:mm` | `VARCHAR2(10)` (no check in DB) | validated by the API (regex + end > start) |
| Key generation | `ValueGeneratedOnAdd` | identity columns | compatible |
| Foreign keys | `DeleteBehavior.Restrict` | no `ON DELETE` clause (restrict) | compatible; ORA-02292 -> HTTP 409 |
| Unique indexes | declared for username, email, phone, plan name/code, references | present | compatible. `UQ_BOOKINGS_ACTIVE_MEMBER` (function-based) is enforced by Oracle only; the EF model has a plain index on (class, member) |
| Transactions | `BeginTransactionAsync` for registration and booking; `SELECT ... FOR UPDATE` on the class row before counting seats | - | compatible |
| **PL/SQL packages** | **not called** | 3 packages installed | **see 5** |

## 5. Known inconsistencies (documented, not silently changed)
1. **The API does not call the PL/SQL packages (confirmed by reading every service).** The REST endpoints use Entity Framework Core directly; the same rules (capacity under a `SELECT ... FOR UPDATE` row lock, duplicates, membership end date and price) are implemented again in C#. The three packages are **separate database functionality**: installed, compiled, and testable with `TESTS/database/db_package_tests.sql` and the examples in section 9, but not executed by the application. This is the original design and was kept (a rewiring would change tested business paths and needs an Oracle database for verification). Only if the official submission requirements demand that the API executes stored procedures is a structural change needed (`AUDIT_REPORT.md`, I-15). The visible part of the official requirements ("complete SQL scripts, including database creation, packages, and stored procedures") asks for the scripts, which are delivered.
2. **ERD vs installed schema.** Compared with `01_create_tables.sql`: all 7 tables, all drawn columns, data types and lengths and all 6 relationships match. Two differences were found and handled: (a) the original `ERD.png` named two triggers (`TRG_CALC_MEMBERSHIP_END_DATE`, `TRG_PREVENT_CLASS_OVERBOOKING`) that exist in no script (and are not needed - the packages and the unique index implement the behaviour); (b) `CREATED_AT TIMESTAMP` of `MEMBERSHIP_PLANS` and `FITNESS_CLASSES` is in the database but not drawn. Resolution: `ERD.png` was revised **only** to remove the trigger labels (now "PL/SQL packages + row-lock overbooking guard") and carries a footnote about the two undrawn columns; the unmodified original is kept as `ERD_original_as_received.png`. No trigger was added to match the old diagram.
3. `05_seed_data.sql` assumes identity values start at 1 (it refers to plan 1-3, member 1-8, class 1-9). Use it only on a freshly created schema.
4. `LOCK_CLASS` raises -20014 for an inactive class, so `UPDATE_BOOKING` / `CANCEL_BOOKING` also refuse to touch a booking whose class is inactive (original behaviour, kept). The C# API has no such restriction when changing a booking status.
5. Seed membership/class dates are relative to `SYSDATE`, so demo data always looks current.

## 6. Expected results after installation (`99_verify_installation.sql`)
- 7 tables, 3 packages, 3 package bodies - all `VALID`.
- `USER_ERRORS`: no rows. Invalid objects: no rows.
- Row counts: ADMINS 2, MEMBERSHIP_PLANS 4, MEMBERS 8, MEMBERSHIPS 8, TRAINERS 6, FITNESS_CLASSES 9, CLASS_BOOKINGS 10.
- `db_package_tests.sql`: `PASS: 15   FAIL: 0`.

## 7. Seed data summary
4 plans (one unavailable: *Private Executive Annual*), 6 trainers, 8 members, 8 memberships (5 Active, 2 Expired, 1 Pending - created through `PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP`), 9 classes (class 8 has capacity 2 and is already full), 10 bookings, 2 administrators (`admin` SuperAdmin, `manager` Admin).

## 8. Safety
- No script contains a real password. `00` asks for one at run time; the backend password lives only in user-secrets / environment variables.
- Nothing in 0-6 or 99 drops or truncates data. Destructive scripts are isolated in `dev-only/`.

## 9. Safe SQL examples for the stored procedures (not yet functionally executed)
Run as `GYM_ADMIN` on a **test** schema with the original seed data, in SQL*Plus. Every example ends with `ROLLBACK`; the package procedures never commit, so nothing is kept. `SET SERVEROUTPUT ON` once per session.

```
SET SERVEROUTPUT ON

-- A. Class capacity (class 8 has capacity 2 and 2 active bookings)
-- expected: ORA-20003 (below the active bookings)
EXEC PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(8, 1);
-- expected: ORA-20004 (class not found)
EXEC PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(99999, 5);
-- expected: success message "Class capacity updated successfully."
EXEC PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(8, 3);
ROLLBACK;

-- B. Booking (class 5 has no bookings, member 1 has not booked it)
EXEC PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-SQLTEST-1', 5, 1, 'Confirmed');
SELECT BOOKING_ID, STATUS FROM CLASS_BOOKINGS WHERE BOOKING_REFERENCE = 'BKG-SQLTEST-1';
-- expected: ORA-00001 (unique index UQ_BOOKINGS_ACTIVE_MEMBER: same member, same class)
EXEC PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-SQLTEST-2', 5, 1, 'Confirmed');
-- expected: ORA-20001 (class 8 is full)
EXEC PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-SQLTEST-3', 8, 4, 'Confirmed');
-- cancel the new booking, then check the status
DECLARE V_ID NUMBER;
BEGIN
  SELECT BOOKING_ID INTO V_ID FROM CLASS_BOOKINGS WHERE BOOKING_REFERENCE = 'BKG-SQLTEST-1';
  PKG_BOOKING_MANAGEMENT.CANCEL_BOOKING(V_ID);
END;
/
SELECT STATUS FROM CLASS_BOOKINGS WHERE BOOKING_REFERENCE = 'BKG-SQLTEST-1';   -- expected: Cancelled
ROLLBACK;

-- C. Membership (plan 1 = Essential Monthly, 30 days, 55 JOD)
EXEC PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP('APX-SQLTEST-1', 8, 1, TRUNC(SYSDATE));
SELECT START_DATE, END_DATE, PRICE_PAID FROM MEMBERSHIPS WHERE REFERENCE_NUMBER = 'APX-SQLTEST-1';   -- expected: END_DATE = START_DATE + 30, 55
-- expected: ORA-20010 (plan not found)
EXEC PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP('APX-SQLTEST-2', 8, 99999, TRUNC(SYSDATE));
ROLLBACK;
```
A fully automated version with PASS/FAIL output is `TESTS/database/db_package_tests.sql` (15 checks, ends with `ROLLBACK`).

## 10. Troubleshooting
See `INSTALLATION_GUIDE.md` part 15 for ORA-12154, ORA-01017, ORA-01031 and ORA-28700 (diagnosis and fix, no Oracle reinstall needed) and for the other messages.
