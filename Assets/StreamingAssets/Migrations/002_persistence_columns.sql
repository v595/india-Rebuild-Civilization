-- Migration 002: columns needed for full building/citizen persistence
ALTER TABLE Citizens ADD COLUMN Hunger REAL NOT NULL DEFAULT 0;
ALTER TABLE Buildings ADD COLUMN Is_Constructed INTEGER NOT NULL DEFAULT 0;
