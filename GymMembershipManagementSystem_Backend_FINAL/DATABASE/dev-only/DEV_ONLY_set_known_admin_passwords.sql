-- ############################################################################
-- #  DEVELOPMENT / TEST ONLY - sets a KNOWN, PUBLICLY DOCUMENTED password     #
-- ############################################################################
-- Why this exists: the plain-text passwords of the two administrators seeded by
-- 06_seed_admins.sql are not stored anywhere in the project (only BCrypt hashes),
-- so a person who does not know them cannot log in to test the API.
--
-- This script replaces the BCrypt hash of BOTH seeded administrators
-- ('admin' and 'manager') with the hash of the throw-away test password
--
--        DevOnly#Admin2026
--
-- UNSUITABLE FOR PRODUCTION. It is not part of the normal installation (00-06, 99).
-- Use it ONLY on a local development / test database. Never run it on a database
-- that holds real data, and never keep this password on a real deployment.
-- (If you already know the original passwords you do not need this script.)
--
-- Run as: GYM_ADMIN, after 06_seed_admins.sql.
-- ============================================================================

UPDATE ADMINS
SET    PASSWORD_HASH = '$2b$12$iRbKLMrfN.R00Q8VBID4..OovngcBbnWkHtUaPEULylB/TQ0wNilK'
WHERE  USERNAME IN ('admin', 'manager');

COMMIT;

SELECT USERNAME, ROLE, IS_ACTIVE FROM ADMINS;
