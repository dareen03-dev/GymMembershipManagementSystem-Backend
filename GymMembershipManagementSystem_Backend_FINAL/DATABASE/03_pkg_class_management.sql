-- ============================================================================
-- 03 - PACKAGE PKG_CLASS_MANAGEMENT
-- Gym Membership Management System (Apex Athletics) - Oracle 19c / 21c XE / 23ai Free
-- Run as: GYM_ADMIN (connected to the pluggable database, e.g. XEPDB1 / FREEPDB1)
-- Content: unchanged from the original GYM_ADMIN_tables_pkg.sql (package part).
-- Requires: 01_create_tables.sql
-- ============================================================================

CREATE OR REPLACE PACKAGE PKG_CLASS_MANAGEMENT AS

    PROCEDURE UPDATE_CLASS_CAPACITY(
        P_CLASS_ID IN NUMBER,
        P_NEW_CAPACITY IN NUMBER
    );

END PKG_CLASS_MANAGEMENT;
/

CREATE OR REPLACE PACKAGE BODY PKG_CLASS_MANAGEMENT AS

    PROCEDURE UPDATE_CLASS_CAPACITY(
        P_CLASS_ID IN NUMBER,
        P_NEW_CAPACITY IN NUMBER
    )
    IS
        V_OLD_CAPACITY NUMBER;
        V_ACTIVE_BOOKED NUMBER;
    BEGIN
        IF P_NEW_CAPACITY <= 0 THEN
            RAISE_APPLICATION_ERROR(
                -20002,
                'Capacity must be greater than zero.'
            );
        END IF;

        SELECT CAPACITY
        INTO V_OLD_CAPACITY
        FROM FITNESS_CLASSES
        WHERE CLASS_ID = P_CLASS_ID
        FOR UPDATE;

        IF P_NEW_CAPACITY < V_OLD_CAPACITY THEN

            SELECT COUNT(*)
            INTO V_ACTIVE_BOOKED
            FROM CLASS_BOOKINGS
            WHERE CLASS_ID = P_CLASS_ID
              AND STATUS IN ('Confirmed', 'Attended');

            IF P_NEW_CAPACITY < V_ACTIVE_BOOKED THEN
                RAISE_APPLICATION_ERROR(
                    -20003,
                    'Cannot reduce capacity below existing active bookings (' 
                    || V_ACTIVE_BOOKED || ').'
                );
            END IF;

        END IF;

        UPDATE FITNESS_CLASSES
        SET CAPACITY = P_NEW_CAPACITY
        WHERE CLASS_ID = P_CLASS_ID;

        DBMS_OUTPUT.PUT_LINE('Class capacity updated successfully.');

    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(-20004, 'Class not found.');

    END UPDATE_CLASS_CAPACITY;

END PKG_CLASS_MANAGEMENT;
/
