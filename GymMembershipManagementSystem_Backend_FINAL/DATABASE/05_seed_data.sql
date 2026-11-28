-- ============================================================================
-- 05 - SEED DATA (plans, trainers, members, memberships, classes, bookings)
-- Gym Membership Management System (Apex Athletics) - Oracle 19c / 21c XE / 23ai Free
-- Run as: GYM_ADMIN (connected to the pluggable database, e.g. XEPDB1 / FREEPDB1)
-- Content: unchanged from the original GYM_ADMIN_table_insert.sql.
-- Requires: 01..04. Run ONCE on a fresh schema (it relies on identity values starting at 1;
-- running it twice fails safely with ORA-00001 unique constraint errors).
-- ============================================================================

SET DEFINE OFF;

INSERT INTO MEMBERSHIP_PLANS (
    PLAN_NAME, PLAN_CODE, BILLING_CYCLE, DURATION_DAYS, PRICE, CURRENCY,
    DESCRIPTION, BENEFITS, FACILITIES_INCLUDED, TERMS_CONDITIONS, IS_AVAILABLE
) VALUES (
    'Essential Monthly', 'PLN-MON', 'Monthly', 30, 55.00, 'JOD',
    'Flexible 30-day open-gym access at our Khalda & Mecca Street club, built for consistent strength and cardio routines.',
    'Unlimited gym floor access|Locker room and rainfall showers|1 fitness assessment per month|Standard mobile check-in pass',
    'Olympic Lifting Platforms|Free Weights & Strength Zone|Cardio & Sprint Turf Track|Locker Rooms & Showers',
    'Membership renews every 30 days upon member confirmation. Cancellations require 7 days notice prior to cycle end.',
    1
);

INSERT INTO MEMBERSHIP_PLANS (
    PLAN_NAME, PLAN_CODE, BILLING_CYCLE, DURATION_DAYS, PRICE, CURRENCY,
    DESCRIPTION, BENEFITS, FACILITIES_INCLUDED, TERMS_CONDITIONS, IS_AVAILABLE
) VALUES (
    'Performance Quarterly', 'PLN-QTR', 'Quarterly', 90, 145.00, 'JOD',
    'Structured 90-day Amman training block combining full-floor access with group studio sessions (~12% savings vs. monthly).',
    'Unlimited gym floor and studio access|Up to 12 group fitness classes per month|2 body composition scans|Priority class booking window (48h)',
    'Olympic Lifting Platforms|Free Weights & Strength Zone|Cardio & Sprint Turf Track|Sunlit Yoga Studio|Indoor Cycling Studio|Recovery Sauna',
    '90-day fixed term starting on the selected start date. Includes complimentary freeze up to 10 days for travel.',
    1
);

INSERT INTO MEMBERSHIP_PLANS (
    PLAN_NAME, PLAN_CODE, BILLING_CYCLE, DURATION_DAYS, PRICE, CURRENCY,
    DESCRIPTION, BENEFITS, FACILITIES_INCLUDED, TERMS_CONDITIONS, IS_AVAILABLE
) VALUES (
    'All-Access Annual', 'PLN-ANN', 'Annual', 365, 480.00, 'JOD',
    'Full-year comprehensive membership (40.00 JOD/mo equivalent, ~27% savings) with unlimited classes and recovery suite access.',
    'Unlimited club access (06:00-23:00 Asia/Amman)|Unlimited Yoga, Cardio, Strength & Spinning classes|Quarterly 1-on-1 coaching session|2 guest passes per month|Full recovery lounge access',
    'Olympic Lifting Platforms|Free Weights & Strength Zone|Cardio & Sprint Turf Track|Sunlit Yoga Studio|Indoor Cycling Studio|Recovery Sauna & Cold Plunge|Private Coaching Bays',
    '365-day annual commitment with best per-month rate. Includes up to 30 days medical or travel hold.',
    1
);

INSERT INTO MEMBERSHIP_PLANS (
    PLAN_NAME, PLAN_CODE, BILLING_CYCLE, DURATION_DAYS, PRICE, CURRENCY,
    DESCRIPTION, BENEFITS, FACILITIES_INCLUDED, TERMS_CONDITIONS, IS_AVAILABLE
) VALUES (
    'Private Executive Annual', 'PLN-VIP', 'Annual', 365, 850.00, 'JOD',
    'Capped private coaching tier with dedicated locker storage and weekly personalized programming in West Amman.',
    'Dedicated private locker and laundry service|Weekly 1-on-1 personal training|Unlimited classes and priority waitlist|Nutrition & performance programming',
    'All Club Facilities|Executive Locker Suite|Private Performance Lab',
    'Limited to 40 active members club-wide. Currently at capacity until the next quarterly intake.',
    0
);




INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Layla Al-Masri', 'layla.almasri@apexathletics.example.com', '+962 79 412 1001', 'Yoga', 'E-RYT 500 Yoga Alliance', 8,
        'Amman-based mobility coach specializing in athletic vinyasa flow, thoracic mobility, and restorative breathwork.', 1);

INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Tariq Haddad', 'tariq.haddad@apexathletics.example.com', '+962 79 412 1002', 'Strength Training', 'CSCS NSCA Strength Specialist', 11,
        'Former national-level strength coach focused on compound barbell mechanics, hypertrophy, and injury resilience.', 1);

INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Noor Al-Qudah', 'noor.alqudah@apexathletics.example.com', '+962 78 514 1003', 'Cardio', 'ACSM Certified Exercise Physiologist', 6,
        'Designs metabolic conditioning and aerobic threshold intervals built around heart-rate telemetry zones.', 1);

INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Yazan Al-Zoubi', 'yazan.alzoubi@apexathletics.example.com', '+962 77 618 1004', 'Spinning', 'Schwinn & Stages Power Cycling Coach', 7,
        'Leads high-cadence power-zone indoor cycling sessions in our Abdoun-style acoustic cycle theatre.', 1);

INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Reem Khoury', 'reem.khoury@apexathletics.example.com', '+962 79 722 1005', 'Strength Training', 'USAW Level 2 Weightlifting Coach', 9,
        'Teaches kettlebell complexes, Olympic lifts, and core stability progressions for athletes across Amman.', 1);

INSERT INTO TRAINERS (FULL_NAME, EMAIL, PHONE_NUMBER, SPECIALTY, CERTIFICATION, EXPERIENCE_YEARS, BIO, IS_ACTIVE)
VALUES ('Zaid Abu-Laban', 'zaid.abulaban@apexathletics.example.com', '+962 78 830 1006', 'Cardio', 'NASM Performance Enhancement Specialist', 5,
        'Combines sled drives, Concept2 rowing intervals, and sprint mechanics for total-body endurance.', 1);







INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Ahmad Al-Omari', 'ahmad.alomari@example.com', '+962 79 501 2001', DATE '1995-04-12', 'Male');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Sara Al-Kilani', 'sara.alkilani@example.com', '+962 79 502 2002', DATE '1996-09-23', 'Female');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Omar Mansour', 'omar.mansour@example.com', '+962 78 503 2003', DATE '1998-01-17', 'Male');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Leen Al-Tamimi', 'leen.altamimi@example.com', '+962 77 504 2004', DATE '1991-11-05', 'Female');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Mohammad Darwish', 'mohammad.darwish@example.com', '+962 79 505 2005', DATE '1994-07-29', 'Male');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Jana Nassar', 'jana.nassar@example.com', '+962 78 506 2006', DATE '1993-03-14', 'Female');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Laith Al-Smadi', 'laith.alsmadi@example.com', '+962 79 507 2007', DATE '1999-06-08', 'Male');

INSERT INTO MEMBERS (FULL_NAME, EMAIL, PHONE_NUMBER, DATE_OF_BIRTH, GENDER)
VALUES ('Hala Barakat', 'hala.barakat@example.com', '+962 77 508 2008', DATE '1989-12-19', 'Female');






BEGIN

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1001',
        P_MEMBER_ID => 1,
        P_PLAN_ID => 3,
        P_START_DATE => TRUNC(SYSDATE) - 60,
        P_END_DATE => TRUNC(SYSDATE) + 305,
        P_PRICE_PAID => 480.00,
        P_STATUS => 'Active'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1002',
        P_MEMBER_ID => 2,
        P_PLAN_ID => 2,
        P_START_DATE => TRUNC(SYSDATE) - 25,
        P_END_DATE => TRUNC(SYSDATE) + 65,
        P_PRICE_PAID => 145.00,
        P_STATUS => 'Active'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1003',
        P_MEMBER_ID => 3,
        P_PLAN_ID => 1,
        P_START_DATE => TRUNC(SYSDATE) - 23,
        P_END_DATE => TRUNC(SYSDATE) + 7,
        P_PRICE_PAID => 55.00,
        P_STATUS => 'Active'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1004',
        P_MEMBER_ID => 4,
        P_PLAN_ID => 2,
        P_START_DATE => TRUNC(SYSDATE) - 78,
        P_END_DATE => TRUNC(SYSDATE) + 12,
        P_PRICE_PAID => 145.00,
        P_STATUS => 'Active'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1005',
        P_MEMBER_ID => 5,
        P_PLAN_ID => 3,
        P_START_DATE => TRUNC(SYSDATE) - 110,
        P_END_DATE => TRUNC(SYSDATE) + 255,
        P_PRICE_PAID => 480.00,
        P_STATUS => 'Active'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1006',
        P_MEMBER_ID => 6,
        P_PLAN_ID => 1,
        P_START_DATE => TRUNC(SYSDATE) - 55,
        P_END_DATE => TRUNC(SYSDATE) - 25,
        P_PRICE_PAID => 55.00,
        P_STATUS => 'Expired'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1007',
        P_MEMBER_ID => 7,
        P_PLAN_ID => 2,
        P_START_DATE => TRUNC(SYSDATE) - 120,
        P_END_DATE => TRUNC(SYSDATE) - 30,
        P_PRICE_PAID => 145.00,
        P_STATUS => 'Expired'
    );

    PKG_MEMBERSHIP_MANAGEMENT.CREATE_MEMBERSHIP(
        P_REFERENCE_NUMBER => 'APX-2026-1008',
        P_MEMBER_ID => 8,
        P_PLAN_ID => 1,
        P_START_DATE => TRUNC(SYSDATE) + 2,
        P_END_DATE => TRUNC(SYSDATE) + 32,
        P_PRICE_PAID => 55.00,
        P_STATUS => 'Pending'
    );

END;
/




INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Morning Mobility & Vinyasa Flow', 'Yoga', 'Dynamic morning flow targeting hip flexors, thoracic spine mobility, and core stabilization.', 1, TRUNC(SYSDATE) + 1, '07:30', '08:30', 'Khalda Loft Studio B', 16, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Barbell Foundations & Hypertrophy', 'Strength Training', 'Evening coach-led squat, press, and hinge mechanics with progressive overload tracking.', 2, TRUNC(SYSDATE) + 1, '18:00', '19:00', 'Mecca St. Main Lifting Bay', 12, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Metabolic Turf & Erg Intervals', 'Cardio', 'High-output rowing, ski-erg, and turf sled intervals designed for aerobic power.', 3, TRUNC(SYSDATE) + 2, '08:00', '08:50', 'Sweifieh Performance Turf', 14, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Power Zone Indoor Ride', 'Spinning', 'Structured 45-minute wattage climbs and threshold sprints with live cadence pacing.', 4, TRUNC(SYSDATE) + 2, '17:30', '18:15', 'Cycle Theatre', 20, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Kettlebell & Core Conditioning', 'Strength Training', 'Midday full-body ballistic kettlebell complexes paired with anti-rotation core work.', 5, TRUNC(SYSDATE) + 3, '12:15', '13:05', 'Functional Zone', 10, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Evening Restorative Yin Yoga', 'Yoga', 'Slow deep-tissue stretching and guided recovery breathing after evening strength sessions.', 1, TRUNC(SYSDATE) + 3, '19:00', '20:00', 'Khalda Loft Studio B', 16, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Threshold Endurance Run & Row', 'Cardio', 'Sustained pace intervals alternating curved treadmill sprints and 500m rows.', 6, TRUNC(SYSDATE) + 4, '07:00', '07:50', 'Sweifieh Performance Turf', 12, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Small-Group Olympic Lifting Clinic', 'Strength Training', 'Focused technical snatch and clean & jerk workshop capped at 2 lifters.', 5, TRUNC(SYSDATE) + 4, '18:30', '19:30', 'Platform 1 & 2', 2, 1);

INSERT INTO FITNESS_CLASSES (CLASS_NAME, CLASS_TYPE, DESCRIPTION, TRAINER_ID, CLASS_DATE, START_TIME, END_TIME, STUDIO_ROOM, CAPACITY, IS_ACTIVE)
VALUES ('Sunrise Peloton Endurance Climb', 'Spinning', 'Morning hill-climb simulation focusing on sustained aerobic cadence.', 4, TRUNC(SYSDATE) + 5, '09:00', '09:55', 'Cycle Theatre', 18, 1);








INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5001', 1, 1, 'Confirmed');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5002', 2, 1, 'Attended');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5003', 4, 2, 'Confirmed');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5004', 1, 3, 'Attended');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5005', 3, 4, 'Confirmed');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5006', 4, 5, 'Confirmed');





INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5007', 8, 1, 'Confirmed');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5008', 8, 2, 'Confirmed');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5009', 8, 3, 'Cancelled');

INSERT INTO CLASS_BOOKINGS (BOOKING_REFERENCE, CLASS_ID, MEMBER_ID, STATUS)
VALUES ('BKG-2026-5010', 9, 5, 'Confirmed');

COMMIT;
