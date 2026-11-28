-- ============================================================================
-- 06 - ADMINISTRATOR ACCOUNTS
-- Gym Membership Management System (Apex Athletics) - Oracle 19c / 21c XE / 23ai Free
-- Run as: GYM_ADMIN (connected to the pluggable database, e.g. XEPDB1 / FREEPDB1)
-- Content: unchanged from the original GYM_ADMIN_admin_insert.sql.
-- The PASSWORD_HASH values are BCrypt hashes (the plain-text passwords are NOT stored anywhere).
-- Requires: 01_create_tables.sql
-- ============================================================================

INSERT INTO ADMINS (USERNAME, EMAIL, FULL_NAME, PASSWORD_HASH, ROLE, IS_ACTIVE)
VALUES (
    'admin',
    'admin@apexathletics.example.com',
    'Rami Al-Khatib',
    '$2b$12$oxzeptU5yuTqnb8MLVjXleg1joQrQr/JM4NrGp3ZP536MBR5tuiYq',
    'SuperAdmin',
    1
);

INSERT INTO ADMINS (USERNAME, EMAIL, FULL_NAME, PASSWORD_HASH, ROLE, IS_ACTIVE)
VALUES (
    'manager',
    'manager@apexathletics.example.com',
    'Dina Sweis',
    '$2b$12$M4qxKhQ6trzMkCzAtFSQg.2t/xRIGlWKb6KnpDDRVUuN/ga0Xl4Py',
    'Admin',
    1
);

COMMIT;

SELECT ADMIN_ID, USERNAME, EMAIL, ROLE, IS_ACTIVE
FROM ADMINS;
