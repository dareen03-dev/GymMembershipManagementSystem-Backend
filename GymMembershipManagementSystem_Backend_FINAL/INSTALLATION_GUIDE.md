# Installation Guide (Windows, beginner friendly)

This guide takes you from a clean Windows computer to a running backend with Swagger and Postman tests.
It follows the workflow that was **actually executed on a Windows 11 computer** (Oracle Database 21c Express Edition, SQL*Plus 21.3, .NET SDK 8.0.428, pluggable database `XEPDB1`, schema `GYM_ADMIN`, backend on `http://localhost:5042`). Where a step was changed after that run, it is marked **[revised, not yet re-run]**.

Do exactly what each step says and compare the result with "You should see ...".

> **Verification status of this guide.** Verified on the real machine (reported by the project owner): Oracle installation, listener, `XEPDB1` READ WRITE, creation of the seven tables, compilation of the three packages, seed data, `dotnet restore`, `dotnet build`, `dotnet run`, Swagger, connection to Oracle, login, JWT authorization and the GET endpoints. See `TESTING_REPORT.md` for the exact evidence level of each result. The rewritten `00_create_user_and_grants.sql` and the Postman collection changes are **not yet re-run on Oracle**.

---

## 1. Required software

| # | Software | Version used / required | Needed for |
|---|---|---|---|
| 1 | Windows | 10 or 11, 64-bit (verified: Windows 11) | everything |
| 2 | **.NET 8 SDK** | 8.0.x (verified: 8.0.428) | build and run the backend |
| 3 | **Oracle Database Express Edition 21c** | verified: 21c XE. Free 23ai or 19c+ should also work (service `FREEPDB1` for Free) | the database |
| 4 | **SQL*Plus** | installed together with Oracle XE (verified: 21.3) | run the SQL scripts |
| 5 | **Postman** | current version | API testing (optional if you only use Swagger) |
| 6 | Visual Studio 2022 or Visual Studio Code | optional | editing |
| 7 | Internet connection | - | `dotnet restore` downloads NuGet packages once |

### About .NET 8
The project targets **.NET 8** (`net8.0`). It is retained unchanged in this submission for compatibility with the existing project and its tested package versions. Microsoft ended support for .NET 8 on **10 November 2026** (no more security updates). Before any production use, plan a migration to a supported release (.NET 10 LTS is supported until November 2028) and re-test, including the Oracle EF Core provider version. Do not upgrade the framework or packages for the submission.

## 2. Four different credentials - do not mix them up

| # | Credential | Who sets it | Used for | Where it is stored |
|---|---|---|---|---|
| 1 | **Oracle installation administrator password** (users `SYS` / `SYSTEM`) | you, in the Oracle installer | running script `00` and DBA tasks | nowhere in this project |
| 2 | **`GYM_ADMIN` database schema password** | you, when script `00` asks for it | the backend's database connection and SQL*Plus logins as `GYM_ADMIN` | .NET user-secrets (`ConnectionStrings:OracleDb`) on your computer |
| 3 | **Application administrator login** (`admin`, `manager`) | the seed script stores only BCrypt hashes; for testing use the dev-only script | `POST /api/Auth/login` | hash in the `ADMINS` table |
| 4 | **JWT signing secret** | you generate it (part 11) | signs and checks the login tokens | .NET user-secrets (`Jwt:SecretKey`) |

They are four separate secrets. Never reuse one for another, never put any of them into a file of the project, and never paste them into chat or e-mails.

**`GYM_ADMIN` password rules (enforced by script 00):** 10 to 30 characters, starts with a letter, then only letters, digits, `_` or `#`. Such a password works without quoting in SQL*Plus, in the .NET connection string and in PowerShell.

## 3. Install the software
1. **.NET 8 SDK** - <https://dotnet.microsoft.com/download/dotnet/8.0>, "SDK 8.0.x", Windows x64. Open a **new** Command Prompt: `dotnet --version` -> *you should see `8.0.` followed by a number.*
2. **Oracle Database XE 21c** - run the installer. Choose the password for `SYS`/`SYSTEM` and write it down. Keep port **1521**. The pluggable database is called **`XEPDB1`**.
3. **Postman** - <https://www.postman.com/downloads/> (optional).

Check that Oracle is running: open *Services* (Win+R, `services.msc`) and confirm `OracleServiceXE` and `OracleOraDB21Home1TNSListener` (the name may differ slightly) are **Running**. Or in Command Prompt: `lsnrctl status` -> *you should see `Service "XEPDB1" has 1 instance(s)`*.

## 4. Open a Command Prompt in the DATABASE folder
Unzip the project, then (adapt the path; keep the quotes if it contains spaces):
```
cd /d "C:\path\to\GymMembershipManagementSystem_Backend_FINAL\DATABASE"
```
All `@script.sql` commands below are relative to this folder.

## 5. Start SQL*Plus as SYSDBA, switch to XEPDB1
```
sqlplus / as sysdba
```
*You should see `Connected to: Oracle Database 21c Express Edition ...`.*
If you get `ORA-01031: insufficient privileges`, your Windows user is not in the `ORA_DBA` group. Use `sqlplus sys as sysdba` instead and type the `SYS` password (the typing is hidden).

Check that the pluggable database is open (you are in the root container at this point):
```
SELECT NAME, OPEN_MODE FROM V$PDBS;
```
*You should see `XEPDB1   READ WRITE`.* If it says `MOUNTED`: `ALTER PLUGGABLE DATABASE XEPDB1 OPEN;`

Switch to the pluggable database and verify:
```
ALTER SESSION SET CONTAINER = XEPDB1;
SHOW CON_NAME
```
*You should see `CON_NAME` `XEPDB1`* (not `CDB$ROOT`). Script 00 refuses to run in `CDB$ROOT`.

## 6. Create the schema user - script 00 **[revised, not yet re-run]**
Still in the same SQL*Plus session:
```
@00_create_user_and_grants.sql
```
The script shows five steps. It asks once `GYM_ADMIN password:` - type the password (the input is hidden, nothing is echoed) and press Enter.

*You should see:* `[1/5]` the connection check (`Container : XEPDB1`), `[2/5]` the prompt, `[3/5]` `User GYM_ADMIN created.` (or `already exists - it was not changed`), `[4/5]` four `Grant succeeded.` and `User altered.`, `[5/5]` a list of exactly four privileges (`CREATE PROCEDURE`, `CREATE SEQUENCE`, `CREATE SESSION`, `CREATE TABLE`), the quota `UNLIMITED` on `USERS`, the account `OPEN`, then `All checks passed ...` and finally **`SUCCESS - GYM_ADMIN is ready.`**

If anything fails the script prints the Oracle error and **SQL*Plus closes immediately** (that is deliberate: it never prints `SUCCESS` after a failed step). Read the message, fix the cause with part 15, and start SQL*Plus again.

If you installed with the old Phase 1+2 version of this script and granted `CREATE SEQUENCE` / `CREATE PROCEDURE` by hand: running the new script is safe (nothing is dropped). It does not remove the extra `CREATE VIEW` and `CREATE TRIGGER` that the old script granted; they are not needed and may be removed with `REVOKE CREATE VIEW FROM GYM_ADMIN;` and `REVOKE CREATE TRIGGER FROM GYM_ADMIN;`.

Leave SQL*Plus with `EXIT`.

## 7. Connect as GYM_ADMIN (verified connection method)
Start SQL*Plus without logging in and connect with the **full connection descriptor**:
```
sqlplus /nolog
```
```
CONNECT GYM_ADMIN@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))"
```
SQL*Plus asks `Enter password:` - type the `GYM_ADMIN` password (hidden). *You should see `Connected.`*

Verify who and where you are:
```
SHOW USER
SELECT SYS_CONTEXT('USERENV','CON_NAME') AS CONTAINER FROM DUAL;
```
*You should see `USER is "GYM_ADMIN"` and `XEPDB1`.*

> On the test computer the short forms `sqlplus system@localhost:1521/XEPDB1` and `CONNECT GYM_ADMIN@"//127.0.0.1:1521/XEPDB1"` failed with `ORA-12154: TNS:could not resolve the connect identifier specified`. The full descriptor above worked and is the method used throughout this guide and in the backend connection string. No reinstall of Oracle is needed (see part 15, ORA-12154).

## 8. Run the SQL scripts - exact order, as GYM_ADMIN
In the SQL*Plus session of part 7 (the current folder is still `DATABASE`; if you opened `/nolog` in another folder, `cd` first):

| Order | Command | What it does | You should see |
|---|---|---|---|
| 1 | `@01_create_tables.sql` | 7 tables, constraints, indexes | `Table created.` x7, `Index created.` x9 |
| 2 | `@02_pkg_membership_management.sql` | `PKG_MEMBERSHIP_MANAGEMENT` | `Package created.` `Package body created.` |
| 3 | `@03_pkg_class_management.sql` | `PKG_CLASS_MANAGEMENT` | same |
| 4 | `@04_pkg_booking_management.sql` | `PKG_BOOKING_MANAGEMENT` | same |
| 5 | `@05_seed_data.sql` | demo plans, trainers, members, memberships, classes, bookings | many `1 row created.`, `PL/SQL procedure successfully completed.` |
| 6 | `@06_seed_admins.sql` | two administrator accounts (`admin`, `manager`) | `2 rows created.` |
| 7 | `@99_verify_installation.sql` | read-only checks | see part 9 |

Run each file **once**. A line `Warning: Package Body created with compilation errors.` means stop and check part 9.
Do **not** run anything from `dev-only\` as part of the normal installation.

## 9. Verify the installation
`@99_verify_installation.sql` should show:
- Section 1: 7 `TABLE` rows, 3 `PACKAGE` and 3 `PACKAGE BODY` rows, **all `VALID`**.
- Section 2 (`USER_ERRORS`): **`no rows selected`**. Section 3 (invalid objects): **`no rows selected`**.
- Section 4 row counts: ADMINS 2, MEMBERSHIP_PLANS 4, MEMBERS 8, MEMBERSHIPS 8, TRAINERS 6, FITNESS_CLASSES 9, CLASS_BOOKINGS 10.

Optional functional test of the PL/SQL packages (changes nothing permanently, ends with `ROLLBACK`; **not yet run on Oracle**):
```
@..\TESTS\database\db_package_tests.sql
```
*Expected last line: `PASS: 15   FAIL: 0`.*

## 10. Development-only administrator login
The two seeded administrators (`admin` = SuperAdmin, `manager` = Admin) are stored as BCrypt hashes; their original passwords are not in the project. If you do not know them and this is a **local test database**:
```
@dev-only\DEV_ONLY_set_known_admin_passwords.sql
```
It sets the throw-away password written in the script header for **both** accounts (*you should see `2 rows updated.`*). This is **unsuitable for production**, is never run by the normal installation, and must never be used on a database that holds real data. On a real deployment set your own passwords (generate a BCrypt hash and update `ADMINS.PASSWORD_HASH`).

Exit SQL*Plus with `EXIT`.

## 11. Configure the backend (user-secrets)
`appsettings.json` contains only `REPLACE_WITH_...` placeholders and the backend refuses to start while one is left. Put the real values into .NET user-secrets (stored outside the project folder, in your Windows profile).

Open **PowerShell** and go to the API project folder:
```
cd "C:\path\to\GymMembershipManagementSystem_Backend_FINAL\BACKEND\GymMembershipManagementSystem.Api"
```

**a) Oracle connection string** (verified working format; replace `YOUR_PASSWORD` with the **`GYM_ADMIN` schema password** from part 6 - not the Oracle administrator password, not the application login password):
```
dotnet user-secrets set "ConnectionStrings:OracleDb" "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=GYM_ADMIN;Password=YOUR_PASSWORD;"
```
*You should see `Successfully saved ConnectionStrings:OracleDb ... to the secret store.`* (Oracle Free 23ai: use `FREEPDB1`.)

**b) JWT signing key** - generate a strong random key and store it without displaying it:
```
$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:SecretKey" ([Convert]::ToBase64String($bytes))
```
*You should see `Successfully saved Jwt:SecretKey ...`.* The key must be at least 32 characters (this one has 64) and must stay private.

Check what is stored (this prints the secrets on screen - do not do it in front of others): `dotnet user-secrets list`.

**Rotate the JWT key / invalidate all issued tokens:** run command (b) again (it overwrites the old key) and restart the backend. Every token signed with the old key is rejected with HTTP 401, and users must log in again. Do the same if a key or token was ever exposed. Token lifetime is `Jwt:ExpiryMinutes` (default 480 minutes).

Alternative without user-secrets: copy `appsettings.Development.example.json` to `appsettings.Development.json` (git-ignored) and replace the placeholders, or use environment variables `ConnectionStrings__OracleDb` and `Jwt__SecretKey`.

## 12. Restore, build and run the backend (verified)
```
cd ..
dotnet restore
dotnet build
dotnet run --project GymMembershipManagementSystem.Api
```
(`cd ..` brings you to the `BACKEND` folder that contains the `.sln` file.)
*You should see `Build succeeded.` with `0 Error(s)`, then `Now listening on: http://localhost:5042` and `Application started.`* Leave the window open; **Ctrl+C** stops the backend. The `Development` environment (which enables Swagger) is set by the launch profile.

## 13. Open Swagger and log in (how to copy the token correctly)
1. Browser: **`http://localhost:5042/swagger`**. *You should see "Apex Athletics - Gym Membership Management API" with the groups Auth, Bookings, Classes, Dashboard, Members, Memberships, Plans, Trainers (28 operations).*
2. Check the database connection first: expand **`GET /api/Plans`** -> *Try it out* -> *Execute*. *Expected: HTTP 200, `"success": true`, `"message": "Membership plans retrieved."` and plans from the database (for example `Essential Monthly`, code `PLN-MON`, 30 days, 55 JOD).*
3. Expand **`POST /api/Auth/login`** -> *Try it out*. Body:
   ```json
   {
     "identifier": "admin",
     "password": "THE_ADMIN_PASSWORD"
   }
   ```
   (`THE_ADMIN_PASSWORD` = the password you know, or the dev-only one from part 10.) *Execute.* A wrong password must return **HTTP 401**; a correct one returns HTTP 200.
4. In the response body find `"token": "eyJhbGciOi....."`. Select **only the characters between the quotation marks** after `"token":` - do **not** copy the quotation marks, the comma after it, the word `token`, or the `expiresAt` line. The token has three parts separated by two dots and contains no spaces.
5. Click the green **Authorize** button (top right), paste the token into the *Value* box (do **not** type the word `Bearer`; Swagger adds it), click **Authorize**, then **Close**.
6. Expand **`GET /api/Auth/me`** -> *Try it out* -> *Execute*. *Expected: HTTP 200 with the administrator's profile (username, role, ...).* HTTP 401 means the token was copied incorrectly (see part 15).
7. Now the protected GET endpoints (`/api/Members`, `/api/Memberships`, `/api/Trainers`, `/api/Classes`, `/api/Bookings`, `/api/Dashboard/stats`) return HTTP 200.

## 14. Postman (optional)
1. Postman -> **Import** -> both files in `TESTS\postman\`.
2. Choose the environment **Gym API - Local Development** -> eye icon -> **Edit**. In the **Current value** column set `adminPassword` (never commit it). `adminIdentifier` = `admin`, `baseUrl` = `http://localhost:5042` (configurable).
3. Run the folders **in order** (Collection Runner). Folder 1 logs in and saves the JWT in the variable `token`; the other requests use it automatically.
4. Requests named **[DESTRUCTIVE]** send `DELETE`. The collection creates its own test records (`Test ...`, `Postman ...`, `@example.com`). Use it **only on a development database**.

No Postman result has been recorded yet (`TESTING_REPORT.md`, all 96 requests are NOT RUN). Record yours there.

Optional, no database needed: `TESTS\offline-smoke-tests\run_offline_smoke_tests.py` (Python 3).

## 15. Troubleshooting

### Oracle connection and privilege errors (no reinstall of Oracle is ever needed for these)

**ORA-12154: TNS:could not resolve the connect identifier specified**
- Meaning: the Oracle client could not turn what follows `@` into an address. It is a name-resolution problem on the client side, not a wrong password.
- Seen on the test computer with `system@localhost:1521/XEPDB1` and `GYM_ADMIN@"//127.0.0.1:1521/XEPDB1"`. A probable cause (not confirmed on that machine) is that the Easy Connect method is not enabled in the client's `sqlnet.ora` (`NAMES.DIRECTORY_PATH`).
- Fix: use the full descriptor, which needs no name resolution:
  `CONNECT GYM_ADMIN@"(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))"`
  Check for typos (every parenthesis), keep the double quotes, and make sure the service is `XEPDB1` (not `XE`).
- Related: `ORA-12514` = the listener does not know the service (wrong name or PDB not open - part 5); `ORA-12541` = no listener running (start the TNS listener service).

**ORA-01017: invalid username/password; logon denied**
- Meaning: the user exists (or not) but the password does not match.
- Diagnose: you typed the wrong password, the wrong **kind** of password (for example the `SYSTEM` password for `GYM_ADMIN`, or the application login password), or typed it inside a command line where characters such as `@` `/` `"` are misread. Always let SQL*Plus prompt for the password.
- Check the user exists in the PDB (as DBA, after `ALTER SESSION SET CONTAINER = XEPDB1;`): `SELECT USERNAME, ACCOUNT_STATUS FROM DBA_USERS WHERE USERNAME = 'GYM_ADMIN';`
- Fix: set a new password with the hidden prompt (as DBA, in `XEPDB1`): `PASSWORD GYM_ADMIN`. Then update the user-secret of part 11 (a). `ACCOUNT_STATUS = LOCKED` -> `ALTER USER GYM_ADMIN ACCOUNT UNLOCK;`
- The same error from the backend (visible in the backend window) means the connection string password is wrong.

**ORA-01031: insufficient privileges**
- Two different situations:
  1. *While running scripts 01-04 as `GYM_ADMIN`* (for example creating a package): the user lacks a privilege. On the test computer packages failed because `CREATE PROCEDURE` had not been granted (the grant line in the old script 00 had failed).
     Diagnose (as DBA in `XEPDB1`): `SELECT PRIVILEGE FROM DBA_SYS_PRIVS WHERE GRANTEE = 'GYM_ADMIN';` - the list must contain `CREATE SESSION`, `CREATE TABLE`, `CREATE SEQUENCE`, `CREATE PROCEDURE`.
     Fix: run the revised script 00 again (safe to repeat) or grant the missing one: `GRANT CREATE PROCEDURE TO GYM_ADMIN;`
  2. *While starting `sqlplus / as sysdba`*: your Windows user is not in the `ORA_DBA` group. Use `sqlplus sys as sysdba` with the `SYS` password.
- Never "fix" this with `GRANT DBA`.

**ORA-28700: Only roles can be attached to or detached from program units**
- Meaning: Oracle received a malformed `GRANT` statement (it reads the text as the form `GRANT role TO PACKAGE/PROCEDURE ...`).
- Cause in this project: in the Phase 1+2 script the two grants that failed (`CREATE SEQUENCE`, `CREATE PROCEDURE`) were exactly the two lines that carried a trailing `-- comment` after the semicolon; the grants without a comment worked. The revised script keeps every comment on its own line and nothing after a `;`. (The exact server-side parsing could not be reproduced without Oracle, so this is the evidence-based explanation, not a proven mechanism.)
- Fix: use the revised script 00, or type the grants by hand, one per line, with nothing after the semicolon:
  ```
  GRANT CREATE SEQUENCE TO GYM_ADMIN;
  GRANT CREATE PROCEDURE TO GYM_ADMIN;
  ```
- When you write your own SQL scripts: do not put comments behind a statement terminator.

### Other messages
| Message / symptom | Cause and fix |
|---|---|
| `'dotnet' is not recognized` | .NET SDK not installed, or the window was opened before installing. Open a new window. |
| `error NU1301: Unable to load the service index` | No internet / proxy blocks nuget.org during `dotnet restore`. Retry with a working connection. |
| `SP2-0310: unable to open file "..."` | SQL*Plus was not started in the `DATABASE` folder. `cd` there (part 4) or use the full path. |
| Script 00 stops with `ORA-20901 ... CDB root` | You are in `CDB$ROOT`. Run `ALTER SESSION SET CONTAINER = XEPDB1;` (part 5). |
| Script 00 stops with `ORA-20903 Password rejected` | Password does not follow the rules in part 2. Nothing was created; start again. |
| Script 00 stops with `ORA-28003` or `ORA-28007` | The Oracle password policy rejects the password. Choose a longer, less common one. |
| `ORA-65096: invalid common user or role name` | A user was created in the root container. Switch to `XEPDB1` and retry. |
| `ORA-01045: user GYM_ADMIN lacks CREATE SESSION privilege` | Run the revised script 00 again. |
| `ORA-01950: no privileges on tablespace 'USERS'` | `ALTER USER GYM_ADMIN QUOTA UNLIMITED ON USERS;` as DBA (script 00 does it). |
| `ORA-00955: name is already used by an existing object` | Scripts 01-04 were run twice. On a test schema use the dev-only drop script, then start again. |
| `ORA-00001: unique constraint ... violated` in 05/06 | Seed scripts were run twice. Same fix. |
| `Package Body created with compilation errors` / `PLS-00201` | Tables missing or scripts out of order. Run 01 first, then 02-04, and query `USER_ERRORS`. |
| Backend stops: `ConnectionStrings:OracleDb still contains a REPLACE_WITH_...` | Part 11 not done, or the `user-secrets` commands were run in the wrong folder (they must run in `BACKEND\GymMembershipManagementSystem.Api`). |
| Backend stops: `Jwt:SecretKey must be a private random value of at least 32 characters` | Part 11 (b). |
| Every database call returns `500 A database error occurred` | The backend cannot reach or log in to Oracle. Read the real `ORA-` number in the backend window and use the sections above. |
| Login returns 401 with the correct user | The password is not the one stored in the hash (part 10), or `IS_ACTIVE = 0`. |
| `GET /api/Auth/me` returns 401 after a successful login | The token was copied wrongly (quotation marks, comma, `expiresAt`, a space, the word `Bearer` typed in Swagger), or it expired, or the JWT key changed since the login. Log in again and copy only the token value. |
| Swagger returns 404 | The environment is not `Development`. Start with `dotnet run --project GymMembershipManagementSystem.Api`. |
| `Failed to determine the https port for redirect` | Harmless with the `http` profile. |
| `Address already in use` | Another program uses port 5042: stop it or add `--urls http://localhost:6000` and change `baseUrl`. |

## 16. Reset a test database (optional, destructive)
Only on a throw-away test schema: connect as `GYM_ADMIN` (part 7), run `@dev-only\DEV_ONLY_drop_all_objects.sql` (it asks you to type `YES`), then run part 8 again.
