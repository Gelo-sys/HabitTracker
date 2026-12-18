CREATE DATABASE IF NOT EXISTS habit_tracker
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE habit_tracker;

CREATE TABLE IF NOT EXISTS users (
    id            INT UNSIGNED NOT NULL AUTO_INCREMENT,
    username      VARCHAR(20)  NOT NULL,
    password_hash VARCHAR(128) NOT NULL,
    salt          VARCHAR(128) NOT NULL,
    iterations    INT          NOT NULL,
    created_at    DATETIME     NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_users_username (username)
) ENGINE = InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS habits (
    id         INT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id    INT UNSIGNED NOT NULL,
    name       VARCHAR(40)  NOT NULL,
    mode       VARCHAR(10)  NOT NULL,
    color      CHAR(7)      NOT NULL,
    created_at DATETIME     NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_habits_user_name (user_id, name),
    CONSTRAINT fk_habits_user FOREIGN KEY (user_id)
        REFERENCES users (id) ON DELETE CASCADE
) ENGINE = InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS habit_logs (
    id        INT UNSIGNED NOT NULL AUTO_INCREMENT,
    habit_id  INT UNSIGNED NOT NULL,
    log_date  DATE         NOT NULL,
    note      VARCHAR(500) NULL,
    logged_at DATETIME     NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_logs_habit_date (habit_id, log_date),
    CONSTRAINT fk_logs_habit FOREIGN KEY (habit_id)
        REFERENCES habits (id) ON DELETE CASCADE
) ENGINE = InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_0900_ai_ci;