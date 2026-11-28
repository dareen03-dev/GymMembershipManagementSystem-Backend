-- ============================================================================
-- 00 - CREATE THE GYM_ADMIN SCHEMA USER AND GRANT THE REQUIRED PRIVILEGES
-- Gym Membership Management System (Apex Athletics)
--
-- RUN WITH SQL*Plus (21.3 or newer) AS A DBA ACCOUNT (SYSTEM, or SYS AS SYSDBA)
-- INSIDE THE PLUGGABLE DATABASE - XEPDB1 on Oracle XE 21c, FREEPDB1 on Free 23ai.
-- NEVER run it in the CDB root (CDB$ROOT); the script detects this and stops.
--
-- How to run (Windows, cmd or PowerShell opened in the DATABASE folder):
--     sqlplus / as sysdba
--     ALTER SESSION SET CONTAINER = XEPDB1;
--     @00_create_user_and_grants.sql
-- See DATABASE_SETUP.md for the complete, verified procedure.
--
-- What it does:
--   1. Stops unless connected to a pluggable database with enough privileges.
--   2. Asks for the GYM_ADMIN password (hidden input, never printed or stored).
--   3. Creates GYM_ADMIN only if it does not exist (nothing is dropped or reset).
--   4. Grants exactly four system privileges (no DBA role, no ANY privileges):
--        CREATE SESSION, CREATE TABLE, CREATE SEQUENCE, CREATE PROCEDURE
--      and sets an unlimited quota on the USERS tablespace.
--   5. Verifies the result in the data dictionary. The final success message is
--      printed ONLY if every check passed. Any error stops the script at once
--      (WHENEVER SQLERROR EXIT) and SQL*Plus returns a non-zero exit code.
--
-- Password rules (enforced by this script): 10 to 30 characters, starts with a
-- letter, then only letters, digits, underscore (_) or hash (#). Reason: such a
-- password is safe in the SQL*Plus CONNECT command, in the .NET connection string
-- and in PowerShell without any quoting or escaping.
-- If GYM_ADMIN already exists, the password you type is ignored (not changed).
--
-- Why the grants are on their own lines with NO comment after the semicolon:
-- the Phase 1+2 version of this file had a trailing "-- comment" after the
-- semicolon of the CREATE SEQUENCE and CREATE PROCEDURE grants. On the real
-- installation exactly those two grants failed (ORA-28700 and, later,
-- ORA-01031 when the packages were created). All comments are now on separate
-- lines and nothing follows a statement terminator.
-- ============================================================================

SET ECHO OFF
SET VERIFY OFF
SET DEFINE '&'
SET SQLBLANKLINES ON
SET SERVEROUTPUT ON SIZE UNLIMITED
SET FEEDBACK ON
SET LINESIZE 150
SET PAGESIZE 100
SET TAB OFF
WHENEVER OSERROR EXIT FAILURE
WHENEVER SQLERROR EXIT SQL.SQLCODE

PROMPT
PROMPT [1/5] Checking the connection ...

DECLARE
    V_USER      VARCHAR2(128) := SYS_CONTEXT('USERENV', 'SESSION_USER');
    V_CON_NAME  VARCHAR2(128) := SYS_CONTEXT('USERENV', 'CON_NAME');
    V_CON_ID    VARCHAR2(10)  := SYS_CONTEXT('USERENV', 'CON_ID');
    V_PRIVS     NUMBER;
BEGIN
    DBMS_OUTPUT.PUT_LINE('Connected as : ' || V_USER);
    DBMS_OUTPUT.PUT_LINE('Container    : ' || V_CON_NAME || ' (CON_ID ' || V_CON_ID || ')');

    IF V_CON_ID = '1' THEN
        RAISE_APPLICATION_ERROR(-20901,
            'You are connected to the CDB root (' || V_CON_NAME || '). Run: ALTER SESSION SET CONTAINER = XEPDB1;  '
            || '(FREEPDB1 on Oracle Free 23ai) and start this script again.');
    END IF;

    SELECT COUNT(*) INTO V_PRIVS
    FROM   SESSION_PRIVS
    WHERE  PRIVILEGE IN ('CREATE USER', 'ALTER USER', 'GRANT ANY PRIVILEGE');

    IF V_PRIVS < 3 THEN
        RAISE_APPLICATION_ERROR(-20902,
            'The account ' || V_USER || ' cannot create users and grant privileges. Connect as SYSTEM or as SYS AS SYSDBA.');
    END IF;
END;
/

PROMPT
PROMPT [2/5] Password for the GYM_ADMIN schema user.
PROMPT This is NOT the Oracle administrator password and NOT the application login password.
PROMPT Rules: 10-30 characters, starts with a letter, then letters, digits, _ or # only.
PROMPT The input is hidden. Remember it - the backend connection string needs it.
ACCEPT GYM_ADMIN_PASSWORD CHAR PROMPT 'GYM_ADMIN password: ' HIDE

PROMPT
PROMPT [3/5] Creating the GYM_ADMIN user if it does not exist ...

DECLARE
    V_PW     VARCHAR2(200) := q'~&GYM_ADMIN_PASSWORD~';
    V_COUNT  NUMBER;
BEGIN
    SELECT COUNT(*) INTO V_COUNT FROM DBA_USERS WHERE USERNAME = 'GYM_ADMIN';

    IF V_COUNT = 0 THEN
        IF V_PW IS NULL OR NOT REGEXP_LIKE(V_PW, '^[A-Za-z][A-Za-z0-9_#]{9,29}$') THEN
            RAISE_APPLICATION_ERROR(-20903,
                'Password rejected: use 10 to 30 characters, start with a letter, then only letters, digits, _ or #. Nothing was created.');
        END IF;
        EXECUTE IMMEDIATE 'CREATE USER GYM_ADMIN IDENTIFIED BY "' || V_PW || '" '
                       || 'DEFAULT TABLESPACE USERS TEMPORARY TABLESPACE TEMP';
        DBMS_OUTPUT.PUT_LINE('User GYM_ADMIN created.');
    ELSE
        DBMS_OUTPUT.PUT_LINE('User GYM_ADMIN already exists - it was not changed.');
    END IF;
END;
/

UNDEFINE GYM_ADMIN_PASSWORD

PROMPT
PROMPT [4/5] Granting the required privileges ...

GRANT CREATE SESSION TO GYM_ADMIN;

GRANT CREATE TABLE TO GYM_ADMIN;

GRANT CREATE SEQUENCE TO GYM_ADMIN;

GRANT CREATE PROCEDURE TO GYM_ADMIN;

ALTER USER GYM_ADMIN QUOTA UNLIMITED ON USERS;

PROMPT
PROMPT [5/5] Verifying the privileges in the data dictionary ...

COLUMN GRANTEE   FORMAT A12
COLUMN PRIVILEGE FORMAT A22
COLUMN ACCOUNT_STATUS FORMAT A20
COLUMN TABLESPACE_NAME FORMAT A16
COLUMN QUOTA FORMAT A12

SELECT GRANTEE, PRIVILEGE
FROM   DBA_SYS_PRIVS
WHERE  GRANTEE = 'GYM_ADMIN'
ORDER  BY PRIVILEGE;

SELECT TABLESPACE_NAME,
       CASE WHEN MAX_BYTES = -1 THEN 'UNLIMITED' ELSE TO_CHAR(MAX_BYTES) END AS QUOTA
FROM   DBA_TS_QUOTAS
WHERE  USERNAME = 'GYM_ADMIN';

SELECT USERNAME, ACCOUNT_STATUS, DEFAULT_TABLESPACE
FROM   DBA_USERS
WHERE  USERNAME = 'GYM_ADMIN';

DECLARE
    V_MISSING  VARCHAR2(400);
    V_N        NUMBER;
    V_STATUS   VARCHAR2(30);
BEGIN
    FOR R IN (SELECT COLUMN_VALUE AS P
              FROM   TABLE(SYS.ODCIVARCHAR2LIST('CREATE SESSION', 'CREATE TABLE', 'CREATE SEQUENCE', 'CREATE PROCEDURE'))) LOOP
        SELECT COUNT(*) INTO V_N
        FROM   DBA_SYS_PRIVS
        WHERE  GRANTEE = 'GYM_ADMIN' AND PRIVILEGE = R.P;
        IF V_N = 0 THEN
            V_MISSING := V_MISSING || ' ' || R.P || ';';
        END IF;
    END LOOP;

    IF V_MISSING IS NOT NULL THEN
        RAISE_APPLICATION_ERROR(-20904, 'Required privilege(s) missing for GYM_ADMIN:' || V_MISSING);
    END IF;

    SELECT COUNT(*) INTO V_N
    FROM   DBA_TS_QUOTAS
    WHERE  USERNAME = 'GYM_ADMIN' AND TABLESPACE_NAME = 'USERS' AND (MAX_BYTES = -1 OR MAX_BYTES >= 104857600);
    IF V_N = 0 THEN
        RAISE_APPLICATION_ERROR(-20905, 'GYM_ADMIN has no usable quota (at least 100 MB) on the USERS tablespace.');
    END IF;

    SELECT COUNT(*) INTO V_N
    FROM   DBA_ROLE_PRIVS
    WHERE  GRANTEE = 'GYM_ADMIN' AND GRANTED_ROLE = 'DBA';
    IF V_N > 0 THEN
        RAISE_APPLICATION_ERROR(-20906, 'GYM_ADMIN holds the DBA role. Revoke it: REVOKE DBA FROM GYM_ADMIN;');
    END IF;

    SELECT ACCOUNT_STATUS INTO V_STATUS FROM DBA_USERS WHERE USERNAME = 'GYM_ADMIN';
    IF V_STATUS <> 'OPEN' THEN
        RAISE_APPLICATION_ERROR(-20907, 'GYM_ADMIN account status is ' || V_STATUS || ' (expected OPEN). Fix it, for example: ALTER USER GYM_ADMIN ACCOUNT UNLOCK;');
    END IF;

    DBMS_OUTPUT.PUT_LINE('All checks passed: 4 required privileges, quota on USERS, account OPEN, no DBA role.');
END;
/

WHENEVER SQLERROR CONTINUE

PROMPT
PROMPT SUCCESS - GYM_ADMIN is ready.
PROMPT Next: connect as GYM_ADMIN (see DATABASE_SETUP.md) and run 01_create_tables.sql to 06_seed_admins.sql in order.
