# API Documentation

Generated from the actual controllers (`BACKEND/GymMembershipManagementSystem.Api/Controllers`). **28 endpoints in 8 controllers.** No endpoint was invented. The same list is available interactively in Swagger (`/swagger`) and in `TESTS/postman/`.

Base URL (development): `http://localhost:5042`

## Conventions
- **Success envelope** (all endpoints): `{ "success": true, "message": "...", "data": <payload> }`. JSON property names are camelCase.
- **Error envelope** (errors raised by services / database, produced by `GlobalExceptionMiddleware`): `{ "success": false, "message": "...", "statusCode": <code> }`. No stack traces or SQL text are returned.
- **Validation errors** (DTO attributes): HTTP 400 with the standard ASP.NET `application/problem+json` body (`errors` dictionary).
- **Authentication**: `Authorization: Bearer <JWT>` obtained from `POST /api/auth/login`. Missing / invalid / expired token on a protected endpoint -> **401** with an empty body. There is no role-based restriction: any valid administrator token is accepted (`Admin` and `SuperAdmin` are equal).
- **Status mapping** (middleware): `KeyNotFoundException` -> 404, `UnauthorizedAccessException` -> 401, `InvalidOperationException` -> 409, `ArgumentException` -> 400, Oracle errors as listed in section 10, anything else -> 500 with a generic message.
- Phone format (members, trainers): `+962` followed by a Jordanian mobile (`7[789]` + 7 digits) or landline (`6` + 7 digits); spaces or hyphens allowed, e.g. `+962 79 123 4567`.
- Dates are ISO 8601. "Today" for all business rules is the date in Asia/Amman (UTC+3).

## 1. Authentication  (`AuthController`, `/api/auth`)

| # | Method & route | Auth | Request | Success | Errors | Service -> DB |
|---|---|---|---|---|---|---|
| 1 | `POST /api/auth/login` | public | body `AdminLoginRequest` `{identifier, password}` (both required; identifier = username **or** e-mail, case-insensitive) | 200 `AdminLoginResponse` `{token, expiresAt, admin{adminId, username, email, fullName, role}}`; updates `LAST_LOGIN_AT` | 400 missing field; 401 unknown user / inactive / wrong password (one generic message) | `AuthService.LoginAsync` -> `ADMINS`; BCrypt verification; JWT HS256 with claims sub, email, name, role |
| 2 | `GET /api/auth/me` | **JWT** | - | 200 `AdminProfileDto` | 401 no/invalid token; 404 admin no longer active | `AuthService.GetProfileAsync` -> `ADMINS` |

## 2. Membership Plans  (`PlansController`, `/api/plans`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 3 | `GET /api/plans` | public | query `includeUnavailable` (bool, default true) | 200 list of `MembershipPlanDto` (ordered by price; `benefits` / `facilitiesIncluded` are split on the pipe character; `availableStartDates` = next 5 days) | - | `MEMBERSHIP_PLANS` |
| 4 | `GET /api/plans/{id}` | public | route `id` int | 200 `MembershipPlanDto` | 404 | `MEMBERSHIP_PLANS` |
| 5 | `POST /api/plans` | **JWT** | `UpsertPlanRequest` | 201 `MembershipPlanDto` (+Location) | 400 validation; 401; 409 name or code already used | `MEMBERSHIP_PLANS` |
| 6 | `PUT /api/plans/{id}` | **JWT** | `UpsertPlanRequest` | 200 `MembershipPlanDto` | 400; 401; 404; 409 name/code used by another plan | `MEMBERSHIP_PLANS` |
| 7 | `DELETE /api/plans/{id}` | **JWT** | - | 200 | 401; 404; 409 memberships reference the plan ("mark it unavailable instead") | `MEMBERSHIP_PLANS`, `MEMBERSHIPS` |

`UpsertPlanRequest`: `planName` (required, <=100), `planCode` (required, <=30, stored upper-case), `billingCycle` (`Monthly|Quarterly|Annual`), `durationDays` (1-3650), `price` (1-100000, currency is always JOD), `description` (required, <=500), `benefits` (required, <=1000, items separated by `|`), `facilitiesIncluded` (required, <=1000), `termsConditions` (required, <=1500), `isAvailable` (default true).

## 3. Members  (`MembersController`, `/api/members`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 8 | `POST /api/members/register` | public | `MemberRegistrationRequest` | 201 `MembershipConfirmationDto` - creates the member **and** a membership in one transaction; reference `APX-<year>-<6 digits>`; status `Active` if start date is today, otherwise `Pending`; end date = start + plan duration; price = plan price | 400 validation (invalid phone/gender/planId, missing or implausible date of birth, under 14 years, start date in the past); 404 plan not found; 409 e-mail or phone already registered, plan unavailable | `MEMBERS`, `MEMBERSHIPS`, `MEMBERSHIP_PLANS` |
| 9 | `GET /api/members` | **JWT** | - | 200 list of `MemberSummaryDto` (newest first, with latest membership reference / plan / status) | 401 | `MEMBERS`, `MEMBERSHIPS`, `MEMBERSHIP_PLANS` |
| 10 | `PUT /api/members/{id}` | **JWT** | `UpdateMemberRequest` (fullName, email, phoneNumber, dateOfBirth, gender) | 200 `MemberSummaryDto` | 400 validation / date of birth missing or not in the past; 401; 404; 409 e-mail or phone used by another member | `MEMBERS` |

`MemberRegistrationRequest`: `fullName` (<=120), `email` (valid, <=150, stored lower-case), `phoneNumber` (+962 format), `dateOfBirth`, `gender` (`Male|Female|Other|Prefer not to say`), `planId` (>=1), `preferredStartDate` (not before today). There is no member delete endpoint in the source.

## 4. Memberships  (`MembershipsController`, `/api/memberships`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 11 | `GET /api/memberships/lookup` | public | query `referenceNumber`, `email` (both required) | 200 `MemberPortalDto` `{membership, bookedClasses[]}` | 400 missing parameter; 404 no match | `MEMBERSHIPS`, `MEMBERS`, `MEMBERSHIP_PLANS`, `CLASS_BOOKINGS`, `FITNESS_CLASSES`, `TRAINERS` |
| 12 | `GET /api/memberships/confirmation/{referenceNumber}` | public | route reference | 200 `MembershipConfirmationDto` (includes member name, e-mail, phone, date of birth) | 404 | `MEMBERSHIPS`, `MEMBERS`, `MEMBERSHIP_PLANS` |
| 13 | `GET /api/memberships` | **JWT** | - | 200 list of `MembershipAdminDto` incl. `daysRemaining` | 401 | `MEMBERSHIPS`, `MEMBERS`, `MEMBERSHIP_PLANS` |
| 14 | `PATCH /api/memberships/{id}/status` | **JWT** | `{status}` = `Active / Pending / Expired / Cancelled` | 200 `MembershipAdminDto` | 400; 401; 404 | `MEMBERSHIPS` |
| 15 | `POST /api/memberships/{id}/renew` | **JWT** | - | 200 `MembershipAdminDto`: new end date = (current end date, or today if already past) + plan duration; status -> `Active`; price -> current plan price | 401; 404 | `MEMBERSHIPS`, `MEMBERSHIP_PLANS` |

## 5. Trainers  (`TrainersController`, `/api/trainers`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 16 | `GET /api/trainers` | public | query `activeOnly` (default false) | 200 list of `TrainerDto` (ordered by name) | - | `TRAINERS` |
| 17 | `POST /api/trainers` | **JWT** | `UpsertTrainerRequest` | 200 `TrainerDto` | 400; 401; 409 e-mail exists | `TRAINERS` |
| 18 | `PUT /api/trainers/{id}` | **JWT** | `UpsertTrainerRequest` | 200 `TrainerDto` | 400; 401; 404; 409 | `TRAINERS` |
| 19 | `DELETE /api/trainers/{id}` | **JWT** | - | 200 | 401; 404; 409 classes are assigned ("deactivate instead") | `TRAINERS`, `FITNESS_CLASSES` |

`UpsertTrainerRequest`: `fullName` (<=120), `email`, `phoneNumber` (+962), `specialty` (<=60), `certification` (<=150), `experienceYears` (0-60), `bio` (<=600), `isActive` (default true).

## 6. Fitness Classes  (`ClassesController`, `/api/classes`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 20 | `GET /api/classes` | public | query `classType`, `trainerId`, `scheduleDate` (yyyy-MM-dd), `activeOnly` (default **true**) | 200 list of `FitnessClassDto` with `bookedSeats` (Confirmed + Attended) and `availableSeats` | 400 `scheduleDate` not a date | `FITNESS_CLASSES`, `TRAINERS`, `CLASS_BOOKINGS` |
| 21 | `GET /api/classes/{id}` | public | - | 200 `FitnessClassDto` | 404 | same |
| 22 | `POST /api/classes` | **JWT** | `UpsertFitnessClassRequest` | 201 `FitnessClassDto` | 400 validation / missing date / end time not after start time; 401; 404 trainer not found or inactive | `FITNESS_CLASSES`, `TRAINERS` |
| 23 | `PUT /api/classes/{id}` | **JWT** | `UpsertFitnessClassRequest` | 200 `FitnessClassDto` | 400; 401; 404 class/trainer; 409 capacity below current bookings | `FITNESS_CLASSES`, `TRAINERS`, `CLASS_BOOKINGS` |
| 24 | `DELETE /api/classes/{id}` | **JWT** | - | 200 | 401; 404; 409 class has bookings ("deactivate it instead") | `FITNESS_CLASSES`, `CLASS_BOOKINGS` |

`UpsertFitnessClassRequest`: `className` (<=120), `classType` (`Yoga|Cardio|Strength Training|Spinning`), `description` (<=500), `trainerId` (>=1), `classDate`, `startTime` / `endTime` (24-hour `HH:mm`, end later than start), `studioRoom` (<=60), `capacity` (1-500), `isActive`.

## 7. Class Bookings  (`BookingsController`, `/api/bookings`)

| # | Method & route | Auth | Request | Success | Errors | DB |
|---|---|---|---|---|---|---|
| 25 | `POST /api/bookings` | public (the member proves identity with membership reference + e-mail) | `CreateClassBookingRequest` `{classId, referenceNumber, email}` | 200 `BookedClassItemDto`; status `Confirmed`; reference `BKG-<year>-<6 digits>`; class row locked with `FOR UPDATE` inside a transaction | 400 validation; 404 membership (reference+e-mail) or active class not found; 409 membership not `Active`, already booked, class full | `MEMBERSHIPS`, `MEMBERS`, `FITNESS_CLASSES`, `CLASS_BOOKINGS`, `TRAINERS` |
| 26 | `GET /api/bookings` | **JWT** | - | 200 list of `ClassBookingAdminDto` (newest first) | 401 | `CLASS_BOOKINGS`, `FITNESS_CLASSES`, `MEMBERS` |
| 27 | `PATCH /api/bookings/{id}/status` | **JWT** | `{status}` = `Confirmed / Attended / Cancelled` | 200 `ClassBookingAdminDto`; re-activating a cancelled booking is refused when the class is full | 400; 401; 404; 409 class full / duplicate active booking (ORA-00001) | `CLASS_BOOKINGS`, `FITNESS_CLASSES` |

A cancelled booking frees the seat and the member may book the same class again.

## 8. Dashboard  (`DashboardController`, `/api/dashboard`)

| # | Method & route | Auth | Success | DB |
|---|---|---|---|---|
| 28 | `GET /api/dashboard/stats` | **JWT** (controller-level) | 200 `DashboardStatsDto`: `totalMembers`, `totalMembershipPlans`, `activeMemberships`, `totalFitnessClasses` (active only), `expiredMemberships`, `expiringSoonMemberships` (Active and ending within 14 days), `activeMembershipsByPlan[]`, `mostPopularClasses[]` (top 5 active classes by non-cancelled bookings) | `MEMBERS`, `MEMBERSHIP_PLANS`, `MEMBERSHIPS`, `FITNESS_CLASSES`, `CLASS_BOOKINGS`, `TRAINERS` |

The source has no separate "trainer statistics" or "booking statistics" endpoint; only the figures above exist.

## 9. Routes and conflicts
No duplicate or ambiguous routes. Literal routes (`register`, `lookup`, `confirmation/...`, `stats`, `login`, `me`) do not collide with `{id:int}` routes.

## 10. Oracle error -> HTTP mapping (`GlobalExceptionMiddleware`)

| ORA code | HTTP | Meaning |
|---|---|---|
| -20001 | 409 | class full |
| -20002 | 400 | invalid status or capacity <= 0 |
| -20003 | 409 | capacity below active bookings |
| -20004, -20010, -20011, -20012, -20013 | 404 | class / plan / membership / booking not found |
| -20014 | 409 | class inactive |
| 00001 | 409 | unique constraint |
| 01400, 01438, 02290, 02291, 12899 | 400 | NULL value, numeric precision, check constraint, missing parent row, text too long |
| 02292 | 409 | dependent records exist |
| any other | 500 | generic message |

## 11. Known API limitations (see AUDIT_REPORT.md)
Endpoints 12 and 16 are public and return personal / contact data; there is no login rate limit; roles are not enforced; membership status is not changed automatically when the end date passes.

## 11. Local verification status (Phase 3)
Evidence levels as in `TESTING_REPORT.md`: **user-reported** = the project owner executed it on Windows 11 with Oracle 21c XE (no artefact supplied to the preparer); **offline** = executed by the preparer without a database; **NOT RUN** = not executed anywhere.

| Endpoint | Executed with Oracle (owner) | Offline checks (preparer) |
|---|---|---|
| `POST /api/auth/login` | user-reported: wrong password -> 401, valid login -> token | validation 400 (empty / missing password) |
| `GET /api/auth/me` | user-reported PASS (after a correct token copy) | 401 without token |
| `GET /api/plans` | user-reported PASS, real records returned | - |
| `GET /api/members`, `/api/memberships`, `/api/bookings`, `/api/classes`, `/api/trainers`, `/api/dashboard/stats` | user-reported PASS (list calls) | 401 without token on the protected ones |
| `POST /api/trainers` | user-reported PASS (created and read back) | 400 invalid phone / e-mail / experience; 401 without token |
| every other endpoint (plans by id / create / update / delete, trainers update / delete, classes by id / create / update / delete, `members/register`, `members/{id}` update, memberships lookup / confirmation / status / renew, `POST /api/bookings`, `PATCH /api/bookings/{id}/status`) | **NOT RUN** | validation (400) and 401 cases only, where applicable |

It is **not** claimed that all 28 endpoints were tested. Run `TESTS/postman/` to cover them.

### Swagger login in short
`POST /api/auth/login` -> copy only the value of `data.token` (no quotation marks, no comma, no `expiresAt`) -> **Authorize** -> paste the token only (Swagger adds `Bearer`) -> `GET /api/auth/me` must return 200. Details: `INSTALLATION_GUIDE.md` part 13.
