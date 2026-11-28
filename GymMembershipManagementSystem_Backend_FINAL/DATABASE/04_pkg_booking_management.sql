-- ============================================================================
-- 04 - PACKAGE PKG_BOOKING_MANAGEMENT
-- Gym Membership Management System (Apex Athletics) - Oracle 19c / 21c XE / 23ai Free
-- Run as: GYM_ADMIN (connected to the pluggable database, e.g. XEPDB1 / FREEPDB1)
-- Content: unchanged from the original GYM_ADMIN_tables_pkg.sql (package part).
-- Requires: 01_create_tables.sql
-- ============================================================================

CREATE OR REPLACE PACKAGE PKG_BOOKING_MANAGEMENT AS

    PROCEDURE CREATE_BOOKING(
        P_BOOKING_REFERENCE IN VARCHAR2,
        P_CLASS_ID          IN NUMBER,
        P_MEMBER_ID         IN NUMBER,
        P_STATUS            IN VARCHAR2 DEFAULT 'Confirmed'
    );

    PROCEDURE UPDATE_BOOKING(
        P_BOOKING_ID IN NUMBER,
        P_CLASS_ID   IN NUMBER,
        P_STATUS     IN VARCHAR2
    );

    PROCEDURE CANCEL_BOOKING(
        P_BOOKING_ID IN NUMBER
    );

END PKG_BOOKING_MANAGEMENT;
/

CREATE OR REPLACE PACKAGE BODY PKG_BOOKING_MANAGEMENT AS


    PROCEDURE VALIDATE_STATUS(
        P_STATUS IN VARCHAR2
    ) IS
    BEGIN
        IF P_STATUS NOT IN ('Confirmed', 'Attended', 'Cancelled') THEN
            RAISE_APPLICATION_ERROR(
                -20002,
                'Invalid booking status.'
            );
        END IF;
    END VALIDATE_STATUS;


    PROCEDURE LOCK_CLASS(
        P_CLASS_ID IN NUMBER,
        P_CAPACITY OUT NUMBER
    ) IS
        V_IS_ACTIVE NUMBER;
    BEGIN
        SELECT CAPACITY, IS_ACTIVE
        INTO P_CAPACITY, V_IS_ACTIVE
        FROM FITNESS_CLASSES
        WHERE CLASS_ID = P_CLASS_ID
        FOR UPDATE;

        IF V_IS_ACTIVE <> 1 THEN
            RAISE_APPLICATION_ERROR(
                -20014,
                'Cannot book an inactive class.'
            );
        END IF;

    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(
                -20012,
                'Class not found.'
            );
    END LOCK_CLASS;


    PROCEDURE CREATE_BOOKING(
        P_BOOKING_REFERENCE IN VARCHAR2,
        P_CLASS_ID          IN NUMBER,
        P_MEMBER_ID         IN NUMBER,
        P_STATUS            IN VARCHAR2 DEFAULT 'Confirmed'
    ) IS
        V_CAPACITY NUMBER;
        V_BOOKING_COUNT NUMBER;
    BEGIN
        VALIDATE_STATUS(P_STATUS);

        LOCK_CLASS(P_CLASS_ID, V_CAPACITY);

        IF P_STATUS <> 'Cancelled' THEN

            SELECT COUNT(*)
            INTO V_BOOKING_COUNT
            FROM CLASS_BOOKINGS
            WHERE CLASS_ID = P_CLASS_ID
              AND STATUS IN ('Confirmed', 'Attended');

            IF V_BOOKING_COUNT >= V_CAPACITY THEN
                RAISE_APPLICATION_ERROR(
                    -20001,
                    'Class capacity is full. Booking rejected.'
                );
            END IF;

        END IF;

        INSERT INTO CLASS_BOOKINGS (
            BOOKING_REFERENCE,
            CLASS_ID,
            MEMBER_ID,
            STATUS
        )
        VALUES (
            P_BOOKING_REFERENCE,
            P_CLASS_ID,
            P_MEMBER_ID,
            P_STATUS
        );

    END CREATE_BOOKING;


    PROCEDURE UPDATE_BOOKING(
        P_BOOKING_ID IN NUMBER,
        P_CLASS_ID   IN NUMBER,
        P_STATUS     IN VARCHAR2
    ) IS
        V_OLD_CLASS_ID NUMBER;
        V_CAPACITY NUMBER;
        V_OLD_CAPACITY NUMBER;
        V_BOOKING_COUNT NUMBER;
    BEGIN
        VALIDATE_STATUS(P_STATUS);

        SELECT CLASS_ID
        INTO V_OLD_CLASS_ID
        FROM CLASS_BOOKINGS
        WHERE BOOKING_ID = P_BOOKING_ID;


        IF V_OLD_CLASS_ID = P_CLASS_ID THEN

            LOCK_CLASS(P_CLASS_ID, V_CAPACITY);

        ELSIF V_OLD_CLASS_ID < P_CLASS_ID THEN

            LOCK_CLASS(V_OLD_CLASS_ID, V_OLD_CAPACITY);
            LOCK_CLASS(P_CLASS_ID, V_CAPACITY);

        ELSE

            LOCK_CLASS(P_CLASS_ID, V_CAPACITY);
            LOCK_CLASS(V_OLD_CLASS_ID, V_OLD_CAPACITY);

        END IF;

        IF P_STATUS <> 'Cancelled' THEN

            SELECT COUNT(*)
            INTO V_BOOKING_COUNT
            FROM CLASS_BOOKINGS
            WHERE CLASS_ID = P_CLASS_ID
              AND STATUS IN ('Confirmed', 'Attended')
              AND BOOKING_ID <> P_BOOKING_ID;

            IF V_BOOKING_COUNT >= V_CAPACITY THEN
                RAISE_APPLICATION_ERROR(
                    -20001,
                    'Class capacity is full. Booking update rejected.'
                );
            END IF;

        END IF;

        UPDATE CLASS_BOOKINGS
        SET CLASS_ID = P_CLASS_ID,
            STATUS = P_STATUS
        WHERE BOOKING_ID = P_BOOKING_ID;

    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(
                -20013,
                'Booking or target class not found.'
            );
    END UPDATE_BOOKING;


    PROCEDURE CANCEL_BOOKING(
        P_BOOKING_ID IN NUMBER
    ) IS
        V_CLASS_ID NUMBER;
        V_CAPACITY NUMBER;
    BEGIN
        SELECT CLASS_ID
        INTO V_CLASS_ID
        FROM CLASS_BOOKINGS
        WHERE BOOKING_ID = P_BOOKING_ID;

        LOCK_CLASS(V_CLASS_ID, V_CAPACITY);

        UPDATE CLASS_BOOKINGS
        SET STATUS = 'Cancelled'
        WHERE BOOKING_ID = P_BOOKING_ID;

    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(
                -20013,
                'Booking not found.'
            );
    END CANCEL_BOOKING;

END PKG_BOOKING_MANAGEMENT;
/
