-- ============================================================================
-- DATABASE PACKAGE TESTS  (non-destructive: everything is rolled back at the end)
-- Run as GYM_ADMIN AFTER scripts 01-06 have been installed on a DEVELOPMENT / TEST
-- schema that still holds the ORIGINAL seed data (the tests assume it).
-- SQL*Plus (from the project root, after CONNECT GYM_ADMIN@"(DESCRIPTION=...)"):
--     @TESTS/database/db_package_tests.sql
-- (SQL Developer: "Run Script", F5, also works.)
-- Each line printed starts with PASS or FAIL. Expected result: 15 PASS, 0 FAIL.
-- Safety: the script only calls the package procedures and ends with ROLLBACK.
-- If SQL*Plus is closed before the final ROLLBACK, the uncommitted rows are
-- discarded by Oracle as well (the script never issues COMMIT).
-- STATUS: NOT RUN. The package compilation was confirmed locally by the project
-- owner, but this functional test script has not been executed against Oracle.
-- ============================================================================
SET SERVEROUTPUT ON SIZE UNLIMITED
SET DEFINE OFF

DECLARE
    V_PASS  PLS_INTEGER := 0;
    V_FAIL  PLS_INTEGER := 0;
    V_COUNT NUMBER;
    V_TEXT  VARCHAR2(200);
    V_DATE  DATE;
    V_PRICE NUMBER;

    -- Runs one anonymous block and compares the Oracle error number it raises
    -- with the expected one (0 = must succeed).
    PROCEDURE RUN_TEST(P_NAME IN VARCHAR2, P_EXPECTED IN NUMBER, P_BLOCK IN VARCHAR2) IS
        V_CODE NUMBER := 0;
    BEGIN
        BEGIN
            EXECUTE IMMEDIATE P_BLOCK;
        EXCEPTION
            WHEN OTHERS THEN V_CODE := SQLCODE;
        END;
        IF V_CODE = P_EXPECTED THEN
            V_PASS := V_PASS + 1;
            DBMS_OUTPUT.PUT_LINE('PASS  ' || P_NAME || '  (error code ' || V_CODE || ')');
        ELSE
            V_FAIL := V_FAIL + 1;
            DBMS_OUTPUT.PUT_LINE('FAIL  ' || P_NAME || '  expected ' || P_EXPECTED || ' but got ' || V_CODE);
        END IF;
    END RUN_TEST;

    PROCEDURE CHECK_TRUE(P_NAME IN VARCHAR2, P_CONDITION IN BOOLEAN) IS
    BEGIN
        IF P_CONDITION THEN
            V_PASS := V_PASS + 1;
            DBMS_OUTPUT.PUT_LINE('PASS  ' || P_NAME);
        ELSE
            V_FAIL := V_FAIL + 1;
            DBMS_OUTPUT.PUT_LINE('FAIL  ' || P_NAME);
        END IF;
    END CHECK_TRUE;
BEGIN
    -- Class 8 has capacity 2 and already 2 active bookings in the seed data.
    RUN_TEST('T01 booking into a FULL class is rejected (ORA-20001)', -20001,
             q'[BEGIN PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-T-01', 8, 4, 'Confirmed'); END;]');

    RUN_TEST('T02 booking with an invalid status is rejected (ORA-20002)', -20002,
             q'[BEGIN PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-T-02', 1, 8, 'Bogus'); END;]');

    RUN_TEST('T03 booking a nonexistent class is rejected (ORA-20012)', -20012,
             q'[BEGIN PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-T-03', 99999, 1, 'Confirmed'); END;]');

    -- Class 5 (capacity 10) has no bookings in the seed data; member 1 has not booked it.
    RUN_TEST('T04 valid booking succeeds', 0,
             q'[BEGIN PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-T-04', 5, 1); END;]');

    SELECT COUNT(*) INTO V_COUNT FROM CLASS_BOOKINGS
    WHERE BOOKING_REFERENCE = 'BKG-T-04' AND STATUS = 'Confirmed';
    CHECK_TRUE('T05 the new booking row exists with status Confirmed', V_COUNT = 1);

    RUN_TEST('T06 the same member booking the same class again violates the unique index (ORA-00001)', -1,
             q'[BEGIN PKG_BOOKING_MANAGEMENT.CREATE_BOOKING('BKG-T-06', 5, 1); END;]');

    RUN_TEST('T07 cancelling the booking succeeds', 0,
             q'[DECLARE V_ID NUMBER; BEGIN SELECT BOOKING_ID INTO V_ID FROM CLASS_BOOKINGS WHERE BOOKING_REFERENCE = 'BKG-T-04'; PKG_BOOKING_MANAGEMENT.CANCEL_BOOKING(V_ID); END;]');

    SELECT STATUS INTO V_TEXT FROM CLASS_BOOKINGS WHERE BOOKING_REFERENCE = 'BKG-T-04';
    CHECK_TRUE('T08 the booking status is now Cancelled', V_TEXT = 'Cancelled');

    RUN_TEST('T09 reducing capacity below active bookings is rejected (ORA-20003)', -20003,
             q'[BEGIN PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(8, 1); END;]');

    RUN_TEST('T10 capacity 0 is rejected (ORA-20002)', -20002,
             q'[BEGIN PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(8, 0); END;]');

    RUN_TEST('T11 capacity change on a nonexistent class is rejected (ORA-20004)', -20004,
             q'[BEGIN PKG_CLASS_MANAGEMENT.UPDATE_CLASS_CAPACITY(99999, 5); END;]');

    RUN_TEST('T12 membership for a nonexistent plan is rejected (ORA-20010)', -20010,
             q'[BEGIN PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP('APX-T-12', 8, 99999, TRUNC(SYSDATE)); END;]');

    -- Plan 1 = Essential Monthly: 30 days, 55.00 JOD. End date and price must be derived from the plan.
    RUN_TEST('T13 membership with defaults succeeds', 0,
             q'[BEGIN PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP('APX-T-13', 8, 1, TRUNC(SYSDATE)); END;]');
    SELECT END_DATE, PRICE_PAID INTO V_DATE, V_PRICE FROM MEMBERSHIPS WHERE REFERENCE_NUMBER = 'APX-T-13';
    CHECK_TRUE('T13b end date = start + 30 days and price = plan price (55)', V_DATE = TRUNC(SYSDATE) + 30 AND V_PRICE = 55);

    RUN_TEST('T14 updating a nonexistent membership is rejected (ORA-20011)', -20011,
             q'[BEGIN PKG_MEMBERSHIP_MANAGEMENT.UPDATE_MEMBERSHIP(99999, 1, TRUNC(SYSDATE)); END;]');

    DBMS_OUTPUT.PUT_LINE('--------------------------------------------------');
    DBMS_OUTPUT.PUT_LINE('PASS: ' || V_PASS || '   FAIL: ' || V_FAIL || '   (expected 15 PASS / 0 FAIL)');
END;
/

-- Remove every row created by this test script.
ROLLBACK;
