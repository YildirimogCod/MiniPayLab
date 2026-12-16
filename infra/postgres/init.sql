-- MiniPayLab Database-per-Service initialization
-- Runs automatically on first boot when the Postgres data volume is empty.
CREATE DATABASE checkout_db;
CREATE DATABASE inventory_db;
CREATE DATABASE payment_db;
CREATE DATABASE mockbank_db;
