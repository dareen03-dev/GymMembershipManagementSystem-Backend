-- ############################################################################
-- #  DEVELOPMENT-ONLY  -  DESTRUCTIVE  -  NOT PART OF THE NORMAL INSTALLATION #
-- ############################################################################
-- Drops every project table and package from the CURRENT schema so that scripts
-- 01 - 06 can be re-run from scratch on a throw-away DEVELOPMENT/TEST schema.
--
-- ALL DATA IN THESE TABLES WILL BE LOST. NEVER run this against a database whose
-- data matters. Only objects with the project's own names are dropped; the
-- user itself and any other objects are untouched.
--
-- To prevent accidents the script does nothing unless you type YES when asked.
-- ============================================================================

SET DEFINE ON
SET SERVEROUTPUT ON
ACCEPT CONFIRM CHAR PROMPT 'This will DELETE all gym tables and data in the current schema. Type YES to continue: '

DECLARE
    PROCEDURE RUN_DDL(P_SQL VARCHAR2) IS
    BEGIN
        EXECUTE IMMEDIATE P_SQL;
        DBMS_OUTPUT.PUT_LINE('OK   : ' || P_SQL);
    EXCEPTION
        WHEN OTHERS THEN
            DBMS_OUTPUT.PUT_LINE('SKIP : ' || P_SQL || '  (' || SQLERRM || ')');
    END;
BEGIN
    IF '&CONFIRM' <> 'YES' THEN
        DBMS_OUTPUT.PUT_LINE('Aborted - nothing was dropped.');
        RETURN;
    END IF;

    RUN_DDL('DROP PACKAGE PKG_BOOKING_MANAGEMENT');
    RUN_DDL('DROP PACKAGE PKG_CLASS_MANAGEMENT');
    RUN_DDL('DROP PACKAGE PKG_MEMBERSHIP_MANAGEMENT');
    RUN_DDL('DROP TABLE CLASS_BOOKINGS CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE FITNESS_CLASSES CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE TRAINERS CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE MEMBERSHIPS CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE MEMBERS CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE MEMBERSHIP_PLANS CASCADE CONSTRAINTS PURGE');
    RUN_DDL('DROP TABLE ADMINS CASCADE CONSTRAINTS PURGE');
END;
/

UNDEFINE CONFIRM
