#!/usr/bin/env python3
"""
Offline smoke tests - they need NO Oracle database.

They check the parts of the API that are decided BEFORE the database is touched:
Swagger, JWT protection (missing / invalid / expired / valid token), request
validation (HTTP 400) and the JSON error format.

Usage (backend already running, e.g. http://localhost:5042):
    set JWT_SECRET=<the same Jwt:SecretKey the backend uses>
    set JWT_ISSUER=ApexAthletics.Api
    set JWT_AUDIENCE=ApexAthletics.Frontend
    python run_offline_smoke_tests.py http://localhost:5042 [--db-offline]

--db-offline : also run the tests that expect "HTTP 500 + generic message" because the
               database is deliberately unreachable (proves no stack trace / SQL leaks).
Only the Python standard library is used. Exit code 0 = all executed tests passed.
"""
import base64, hashlib, hmac, json, os, sys, time, urllib.request, urllib.error

BASE = (sys.argv[1] if len(sys.argv) > 1 and not sys.argv[1].startswith("--") else "http://localhost:5042").rstrip("/")
DB_OFFLINE = "--db-offline" in sys.argv
SECRET = os.environ.get("JWT_SECRET", "")
ISSUER = os.environ.get("JWT_ISSUER", "ApexAthletics.Api")
AUDIENCE = os.environ.get("JWT_AUDIENCE", "ApexAthletics.Frontend")

def b64(b): return base64.urlsafe_b64encode(b).rstrip(b"=").decode()

def make_token(secret, exp_offset, issuer=ISSUER, audience=AUDIENCE):
    now = int(time.time())
    header = b64(json.dumps({"alg": "HS256", "typ": "JWT"}).encode())
    payload = b64(json.dumps({"sub": "1", "unique_name": "admin", "iss": issuer, "aud": audience,
                              "nbf": now - 60, "exp": now + exp_offset}).encode())
    sig = b64(hmac.new(secret.encode(), f"{header}.{payload}".encode(), hashlib.sha256).digest())
    return f"{header}.{payload}.{sig}"

def call(method, path, body=None, token=None):
    data = json.dumps(body).encode() if body is not None else None
    req = urllib.request.Request(BASE + path, data=data, method=method)
    if data is not None: req.add_header("Content-Type", "application/json")
    if token: req.add_header("Authorization", "Bearer " + token)
    try:
        with urllib.request.urlopen(req, timeout=60) as r:
            return r.status, r.read().decode()
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()

results = []
def check(tid, desc, expected, actual_status, body="", extra_ok=True, note=""):
    ok = (actual_status in expected if isinstance(expected, (list, tuple)) else actual_status == expected) and extra_ok
    results.append((tid, desc, expected, actual_status, "PASS" if ok else "FAIL", note))
    print(f"[{'PASS' if ok else 'FAIL'}] {tid} {desc} -> expected {expected}, got {actual_status} {note}")

valid = make_token(SECRET, 3600) if SECRET else None
expired = make_token(SECRET, -10) if SECRET else None
wrongkey = make_token("this-is-a-different-secret-key-0123456789", 3600)

# --- Swagger -----------------------------------------------------------------
s, b = call("GET", "/swagger/v1/swagger.json")
ops = 0
try:
    doc = json.loads(b)
    ops = sum(1 for p in doc["paths"].values() for m in p if m in ("get", "post", "put", "patch", "delete"))
except Exception:
    pass
check("OFF-01", "Swagger JSON is served and lists 28 operations", 200, s, extra_ok=(ops == 28), note=f"(operations found: {ops})")

# --- Authentication / authorization ------------------------------------------
protected = [("GET", "/api/dashboard/stats"), ("GET", "/api/members"), ("GET", "/api/memberships"),
             ("GET", "/api/bookings"), ("GET", "/api/auth/me"), ("POST", "/api/plans"),
             ("DELETE", "/api/plans/1"), ("POST", "/api/trainers"), ("PUT", "/api/classes/1"),
             ("PATCH", "/api/memberships/1/status"), ("POST", "/api/memberships/1/renew"),
             ("PATCH", "/api/bookings/1/status"), ("PUT", "/api/members/1")]
for i, (m, p) in enumerate(protected, 1):
    s, _ = call(m, p, body={} if m in ("POST", "PUT", "PATCH") else None)
    check(f"OFF-02.{i:02d}", f"{m} {p} without token is rejected", 401, s)

s, _ = call("GET", "/api/dashboard/stats", token="not.a.jwt")
check("OFF-03", "Malformed token is rejected", 401, s)
s, _ = call("GET", "/api/dashboard/stats", token=wrongkey)
check("OFF-04", "Token signed with a different key is rejected", 401, s)
if SECRET:
    s, _ = call("GET", "/api/dashboard/stats", token=expired)
    check("OFF-05", "Expired token is rejected", 401, s)
    s, _ = call("GET", "/api/dashboard/stats", token=make_token(SECRET, 3600, issuer="evil"))
    check("OFF-06", "Token with wrong issuer is rejected", 401, s)

# --- Login validation ---------------------------------------------------------
s, _ = call("POST", "/api/auth/login", body={})
check("OFF-07", "Login with empty body -> validation error", 400, s)
s, _ = call("POST", "/api/auth/login", body={"identifier": "admin"})
check("OFF-08", "Login without password -> validation error", 400, s)

# --- Request validation (needs a valid token for protected endpoints) --------
if SECRET:
    plan_ok = {"planName": "T", "planCode": "T1", "billingCycle": "Monthly", "durationDays": 30, "price": 10,
               "description": "d", "benefits": "a|b", "facilitiesIncluded": "x|y", "termsConditions": "t", "isAvailable": True}
    s, _ = call("POST", "/api/plans", body={**plan_ok, "price": 0}, token=valid)
    check("OFF-09", "Create plan with price 0 -> 400", 400, s)
    s, _ = call("POST", "/api/plans", body={**plan_ok, "billingCycle": "Weekly"}, token=valid)
    check("OFF-10", "Create plan with invalid billing cycle -> 400", 400, s)
    s, _ = call("POST", "/api/plans", body={**plan_ok, "benefits": "x" * 1001}, token=valid)
    check("OFF-11", "Create plan with Benefits > 1000 chars -> 400 (was ORA-12899 / HTTP 500 before the fix)", 400, s)
    s, _ = call("POST", "/api/plans", body={k: v for k, v in plan_ok.items() if k != "planName"}, token=valid)
    check("OFF-12", "Create plan without planName -> 400", 400, s)

    cls_ok = {"className": "C", "classType": "Yoga", "description": "d", "trainerId": 1, "classDate": "2030-01-01",
              "startTime": "07:30", "endTime": "08:30", "studioRoom": "R", "capacity": 10, "isActive": True}
    s, _ = call("POST", "/api/classes", body={**cls_ok, "classType": "Boxing"}, token=valid)
    check("OFF-13", "Create class with invalid class type -> 400", 400, s)
    s, _ = call("POST", "/api/classes", body={**cls_ok, "startTime": "7:30am"}, token=valid)
    check("OFF-14", "Create class with invalid start time format -> 400", 400, s)
    s, _ = call("POST", "/api/classes", body={**cls_ok, "endTime": "07:00"}, token=valid)
    check("OFF-15", "Create class with EndTime earlier than StartTime -> 400", 400, s)
    s, _ = call("POST", "/api/classes", body={**cls_ok, "capacity": 0}, token=valid)
    check("OFF-16", "Create class with capacity 0 -> 400", 400, s)
    s, _ = call("POST", "/api/classes", body={k: v for k, v in cls_ok.items() if k != "classDate"}, token=valid)
    check("OFF-17", "Create class without classDate (binds to 0001-01-01) -> 400", 400, s)

    tr_ok = {"fullName": "T", "email": "t@example.com", "phoneNumber": "+962 79 123 4567", "specialty": "Yoga",
             "certification": "c", "experienceYears": 3, "bio": "b", "isActive": True}
    s, _ = call("POST", "/api/trainers", body={**tr_ok, "phoneNumber": "0791234567"}, token=valid)
    check("OFF-18", "Create trainer with non-+962 phone -> 400", 400, s)
    s, _ = call("POST", "/api/trainers", body={**tr_ok, "email": "not-an-email"}, token=valid)
    check("OFF-19", "Create trainer with invalid email -> 400", 400, s)
    s, _ = call("POST", "/api/trainers", body={**tr_ok, "experienceYears": -1}, token=valid)
    check("OFF-20", "Create trainer with negative experience -> 400", 400, s)

    s, _ = call("PATCH", "/api/memberships/1/status", body={"status": "Frozen"}, token=valid)
    check("OFF-21", "Membership status 'Frozen' is not allowed -> 400", 400, s)
    s, _ = call("PATCH", "/api/bookings/1/status", body={"status": "Frozen"}, token=valid)
    check("OFF-22", "Booking status 'Frozen' is not allowed -> 400", 400, s)

mem_ok = {"fullName": "T", "email": "t@example.com", "phoneNumber": "+962 79 123 4567", "dateOfBirth": "1995-01-01",
          "gender": "Male", "planId": 1, "preferredStartDate": "2030-01-01"}
s, _ = call("POST", "/api/members/register", body={**mem_ok, "phoneNumber": "12345"})
check("OFF-23", "Register member with invalid phone -> 400", 400, s)
s, _ = call("POST", "/api/members/register", body={**mem_ok, "gender": "Robot"})
check("OFF-24", "Register member with invalid gender -> 400", 400, s)
s, _ = call("POST", "/api/members/register", body={**mem_ok, "planId": 0})
check("OFF-25", "Register member with planId 0 -> 400", 400, s)
s, _ = call("POST", "/api/members/register", body={k: v for k, v in mem_ok.items() if k != "dateOfBirth"})
check("OFF-26", "Register member without dateOfBirth (binds to 0001-01-01) -> 400", 400, s)
s, _ = call("POST", "/api/bookings", body={"classId": 1, "referenceNumber": "APX-1", "email": "bad"})
check("OFF-27", "Create booking with invalid email -> 400", 400, s)
s, _ = call("GET", "/api/memberships/lookup")
check("OFF-28", "Membership lookup without parameters -> 400", 400, s)

# --- Database deliberately unreachable ---------------------------------------
if DB_OFFLINE:
    for i, (m, p, tok) in enumerate([("GET", "/api/plans", None),
                                     ("GET", "/api/classes?scheduleDate=2030-01-01", None),
                                     ("GET", "/api/dashboard/stats", valid)], 1):
        s, b = call(m, p, token=tok)
        leak = any(w in b for w in ("Oracle", "ORA-", "   at ", "StackTrace", "Exception"))
        check(f"OFF-DB-{i:02d}", f"{m} {p} with DB down -> 500 JSON, no stack trace / driver text", 500, s,
              extra_ok=(not leak and '"success":false' in b.replace(" ", "")), note=f"body={b[:110]}")
    s, b = call("GET", "/api/classes?scheduleDate=not-a-date")
    check("OFF-DB-04", "Invalid scheduleDate -> 400 (rejected before the database is used)", 400, s)

failed = [r for r in results if r[4] == "FAIL"]
print(f"\nExecuted {len(results)} tests: {len(results) - len(failed)} PASS, {len(failed)} FAIL")
sys.exit(1 if failed else 0)
