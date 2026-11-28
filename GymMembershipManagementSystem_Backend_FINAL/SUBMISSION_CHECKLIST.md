# Submission Checklist

## 1. What is known about the official requirements
The only evidence is a screenshot of the e-mail "**Backend Evaluation - Final Project Submission Requirements**". The screenshot is **incomplete**: only the first requirement can be read. **No other official requirement has been seen, and none is claimed as verified here.** Open the full e-mail and check every remaining bullet against this package before you submit.

## 2. Confirmed official requirements (visible in the screenshot)
| # | Official requirement (as visible) | Delivered in | Status |
|---|---|---|---|
| 1 | **Database Files** - complete SQL scripts, including database creation, packages and stored procedures | `DATABASE/00_create_user_and_grants.sql` (schema/user creation and grants), `01_create_tables.sql` (tables, constraints, indexes), `02_pkg_membership_management.sql`, `03_pkg_class_management.sql`, `04_pkg_booking_management.sql` (3 PL/SQL packages with 6 stored procedures), `05_seed_data.sql`, `06_seed_admins.sql`, `99_verify_installation.sql`, `ERD.png` | Delivered. Reported as executed on Oracle 21c XE by the owner for 01-06 and 99; the rewritten `00` is **NOT RUN** yet. Note: the Oracle database itself is created by the Oracle installer (service `XEPDB1`), so "database creation" is the schema creation in script 00. All stored procedures live inside the three packages; there are no stand-alone procedures. |

## 3. Requirements NOT seen (cannot be verified)
| Item | Status |
|---|---|
| Every other bullet of the e-mail (for example what is expected for the Web API project, documentation, demo, report, file format, naming, team or deadline rules) | **Not visible - UNVERIFIED.** Read the full e-mail. |

## 4. Supporting documentation (additional, not confirmed as official requirements)
| Item | File | Notes |
|---|---|---|
| Backend source (ASP.NET Core 8 solution and API project) | `BACKEND/` | complete source, no `bin/`, `obj/`, `.vs/` |
| Database ERD | `DATABASE/ERD.png` (+ `ERD_original_as_received.png`) | revised to remove non-existent triggers |
| Development-only SQL (isolated, labelled) | `DATABASE/dev-only/` | not part of a normal installation |
| Project overview and quick start | `README.md`, `BACKEND/README.md` | |
| Windows installation guide | `INSTALLATION_GUIDE.md` | based on the verified workflow |
| Database setup reference | `DATABASE_SETUP.md` | includes SQL examples for the stored procedures |
| API documentation (28 endpoints) | `API_DOCUMENTATION.md` | generated from the controllers |
| Testing evidence and open tests | `TESTING_REPORT.md`, `TESTS/offline-smoke-tests/evidence_*.txt` | evidence levels stated; NOT RUN items listed |
| API test collection + environment template | `TESTS/postman/` | 96 requests, 28 endpoints, no credentials |
| Manual checklist | `TESTS/MANUAL_VERIFICATION_CHECKLIST.md` | |
| Database package tests | `TESTS/database/db_package_tests.sql` | NOT RUN |
| Audit and change history | `AUDIT_REPORT.md`, `CHANGELOG.md` | |

## 5. Final self-check before you submit (tick on your computer)
- [ ] Full submission e-mail read; every requirement mapped to a file above
- [ ] Revised `00_create_user_and_grants.sql` executed once on Oracle (`SUCCESS - GYM_ADMIN is ready.`)
- [ ] `01`-`06` and `99` still pass on a clean schema (or on the existing one)
- [ ] `dotnet restore` + `dotnet build` of **this** package succeeded
- [ ] Backend starts, Swagger opens, login and `GET /api/Auth/me` work
- [ ] Postman collection run recorded in `TESTING_REPORT.md` (or the open items accepted)
- [ ] No password, JWT key, token, `secrets.json` or `appsettings.Development.json` inside the ZIP
- [ ] No frontend files inside the ZIP
- [ ] Open decisions noted: the API does not call the stored procedures (I-15); public endpoints expose personal data (I-16, I-17); .NET 8 is out of support (I-34)
