CREATE DATABASE MastiPatshalaDB;

USE MastiPatshalaDB;
-- Enable strict mode for safety (optional, not a table)
SET sql_mode = 'STRICT_ALL_TABLES';

-- USERS
CREATE TABLE `Users` (
    `id`              CHAR(36)     NOT NULL,
    `email`           VARCHAR(255) NOT NULL,
    `password_hash`   VARCHAR(255) NOT NULL,
    `full_name`       VARCHAR(255) NOT NULL,
    `role`            ENUM('ADMIN', 'PARENT', 'CHILD') NOT NULL,
    `is_active`       TINYINT(1)   NOT NULL DEFAULT 1,
    `created_at`      DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`      DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_users_email` (`email`),
    KEY `idx_users_role` (`role`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- CHILDREN (profile for child users, linked to parent)
CREATE TABLE `Children` (
    `id`              CHAR(36)    NOT NULL,
    `user_id`         CHAR(36)    NOT NULL,
    `parent_id`       CHAR(36)    NOT NULL,
    `nickname`        VARCHAR(255) NOT NULL,
    `date_of_birth`   DATE        NULL,
    `avatar_url`      VARCHAR(512) NULL,
    `created_at`      DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`      DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_children_user_id` (`user_id`),
    KEY `idx_children_parent_id` (`parent_id`),
    CONSTRAINT `fk_children_user`   FOREIGN KEY (`user_id`)  REFERENCES `Users` (`id`),
    CONSTRAINT `fk_children_parent` FOREIGN KEY (`parent_id`) REFERENCES `Users` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- COURSES
CREATE TABLE `Courses` (
    `id`                 CHAR(36)    NOT NULL,
    `title`              VARCHAR(255) NOT NULL,
    `description`        TEXT         NULL,
    `recommended_age_min` TINYINT     NULL,
    `recommended_age_max` TINYINT     NULL,
    `created_by`         CHAR(36)     NULL, -- typically an admin
    `is_published`       TINYINT(1)   NOT NULL DEFAULT 0,
    `created_at`         DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`         DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_courses_created_by` (`created_by`),
    KEY `idx_courses_published` (`is_published`),
    CONSTRAINT `fk_courses_created_by` FOREIGN KEY (`created_by`) REFERENCES `Users` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- LESSONS
CREATE TABLE `Lessons` (
    `id`          CHAR(36)    NOT NULL,
    `course_id`   CHAR(36)    NOT NULL,
    `title`       VARCHAR(255) NOT NULL,
    `content_url` VARCHAR(512) NULL,
    `position`    INT         NOT NULL, -- order within course
    `created_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_lessons_course_id` (`course_id`),
    UNIQUE KEY `uk_lessons_course_position` (`course_id`, `position`),
    CONSTRAINT `fk_lessons_course` FOREIGN KEY (`course_id`) REFERENCES `Courses` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- QUIZZES
CREATE TABLE `Quizzes` (
    `id`           CHAR(36)   NOT NULL,
    `course_id`    CHAR(36)   NULL,
    `lesson_id`    CHAR(36)   NULL,
    `title`        VARCHAR(255) NOT NULL,
    `description`  TEXT        NULL,
    `quiz_type`    ENUM('LESSON', 'COURSE', 'PRACTICE') NOT NULL DEFAULT 'LESSON',
    `passing_score` INT       NULL, -- percentage 0-100
    `time_limit_sec` INT      NULL,
    `is_active`    TINYINT(1) NOT NULL DEFAULT 1,
    `created_at`   DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`   DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_quizzes_course_id` (`course_id`),
    KEY `idx_quizzes_lesson_id` (`lesson_id`),
    KEY `idx_quizzes_is_active` (`is_active`),
    CONSTRAINT `fk_quizzes_course` FOREIGN KEY (`course_id`) REFERENCES `Courses` (`id`),
    CONSTRAINT `fk_quizzes_lesson` FOREIGN KEY (`lesson_id`) REFERENCES `Lessons` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- QUIZ QUESTIONS
CREATE TABLE `QuizQuestions` (
    `id`             CHAR(36)   NOT NULL,
    `quiz_id`        CHAR(36)   NOT NULL,
    `question_text`  TEXT       NOT NULL,
    `question_type`  ENUM('SINGLE_CHOICE', 'MULTIPLE_CHOICE', 'TRUE_FALSE') NOT NULL,
    `options_json`   JSON       NULL, -- answer options for MCQ
    `correct_answer` JSON       NOT NULL, -- representation depends on type
    `position`       INT        NOT NULL,
    `created_at`     DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`     DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_quizquestions_quiz_id` (`quiz_id`),
    UNIQUE KEY `uk_quizquestions_quiz_position` (`quiz_id`, `position`),
    CONSTRAINT `fk_quizquestions_quiz` FOREIGN KEY (`quiz_id`) REFERENCES `Quizzes` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- QUIZ ATTEMPTS
CREATE TABLE `QuizAttempts` (
    `id`             CHAR(36)   NOT NULL,
    `quiz_id`        CHAR(36)   NOT NULL,
    `child_id`       CHAR(36)   NOT NULL,
    `started_at`     DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `completed_at`   DATETIME(6) NULL,
    `score`          INT        NULL,  -- percentage 0-100
    `max_score`      INT        NULL,
    `passed`         TINYINT(1) NULL,
    `attempt_number` INT        NOT NULL DEFAULT 1,
    `answers_json`   JSON       NULL,  -- optionally store responses
    `created_at`     DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`     DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_quizattempts_quiz_child` (`quiz_id`, `child_id`),
    KEY `idx_quizattempts_child_started` (`child_id`, `started_at`),
    CONSTRAINT `fk_quizattempts_quiz`   FOREIGN KEY (`quiz_id`)  REFERENCES `Quizzes` (`id`),
    CONSTRAINT `fk_quizattempts_child`  FOREIGN KEY (`child_id`) REFERENCES `Children` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- PROGRESS (per child per lesson within a course)
CREATE TABLE `Progress` (
    `id`              CHAR(36)   NOT NULL,
    `child_id`        CHAR(36)   NOT NULL,
    `course_id`       CHAR(36)   NOT NULL,
    `lesson_id`       CHAR(36)   NOT NULL,
    `status`          ENUM('NOT_STARTED', 'IN_PROGRESS', 'COMPLETED') NOT NULL DEFAULT 'NOT_STARTED',
    `percent_complete` TINYINT   NOT NULL DEFAULT 0, -- 0-100
    `last_accessed_at` DATETIME(6) NULL,
    `created_at`      DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`      DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_progress_child_lesson` (`child_id`, `lesson_id`),
    KEY `idx_progress_child_course` (`child_id`, `course_id`),
    CONSTRAINT `fk_progress_child`  FOREIGN KEY (`child_id`)  REFERENCES `Children` (`id`),
    CONSTRAINT `fk_progress_course` FOREIGN KEY (`course_id`) REFERENCES `Courses` (`id`),
    CONSTRAINT `fk_progress_lesson` FOREIGN KEY (`lesson_id`) REFERENCES `Lessons` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- REWARDS (e.g., points, coins, etc.)
CREATE TABLE `Rewards` (
    `id`          CHAR(36)    NOT NULL,
    `name`        VARCHAR(255) NOT NULL,
    `description` TEXT         NULL,
    `points`      INT          NOT NULL DEFAULT 0,
    `created_at`  DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_rewards_name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- BADGES (achievement-style)
CREATE TABLE `Badges` (
    `id`          CHAR(36)     NOT NULL,
    `name`        VARCHAR(255) NOT NULL,
    `description` TEXT          NULL,
    `icon_url`    VARCHAR(512)  NULL,
    `criteria_json` JSON        NULL, -- machine-readable criteria
    `created_at`  DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_badges_name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- CHILD REWARDS (link rewards to children)
CREATE TABLE `ChildRewards` (
    `id`          CHAR(36)   NOT NULL,
    `child_id`    CHAR(36)   NOT NULL,
    `reward_id`   CHAR(36)   NOT NULL,
    `source_type` ENUM('QUIZ', 'COURSE', 'LESSON', 'GAME', 'MANUAL') NOT NULL,
    `source_id`   CHAR(36)   NULL, -- ID of quiz/course/lesson/game/etc.
    `points_awarded` INT     NOT NULL DEFAULT 0,
    `awarded_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `created_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_childrewards_child` (`child_id`),
    KEY `idx_childrewards_reward` (`reward_id`),
    CONSTRAINT `fk_childrewards_child`  FOREIGN KEY (`child_id`)  REFERENCES `Children` (`id`),
    CONSTRAINT `fk_childrewards_reward` FOREIGN KEY (`reward_id`) REFERENCES `Rewards` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- CHILD BADGES (link badges to children)
CREATE TABLE `ChildBadges` (
    `id`          CHAR(36)   NOT NULL,
    `child_id`    CHAR(36)   NOT NULL,
    `badge_id`    CHAR(36)   NOT NULL,
    `awarded_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `created_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    UNIQUE KEY `uk_childbadges_child_badge` (`child_id`, `badge_id`),
    KEY `idx_childbadges_badge` (`badge_id`),
    CONSTRAINT `fk_childbadges_child` FOREIGN KEY (`child_id`) REFERENCES `Children` (`id`),
    CONSTRAINT `fk_childbadges_badge` FOREIGN KEY (`badge_id`) REFERENCES `Badges` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- GAME SCORES
CREATE TABLE `GameScores` (
    `id`          CHAR(36)    NOT NULL,
    `child_id`    CHAR(36)    NOT NULL,
    `game_name`   VARCHAR(255) NOT NULL,
    `level`       VARCHAR(100) NULL,
    `score`       INT          NOT NULL,
    `max_score`   INT          NULL,
    `metadata_json` JSON       NULL, -- e.g., duration, moves, etc.
    `achieved_at` DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `created_at`  DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at`  DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`id`),
    KEY `idx_gamescores_child_game` (`child_id`, `game_name`, `achieved_at`),
    CONSTRAINT `fk_gamescores_child` FOREIGN KEY (`child_id`) REFERENCES `Children` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

Select Version();


