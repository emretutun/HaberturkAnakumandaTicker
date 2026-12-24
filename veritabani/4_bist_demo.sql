-- Yalnızca Ziraat prova kayıtları. Mevcut değerler tekrar kurulumda korunur.
SET NAMES utf8mb4;
USE ht_ticker;
CREATE TABLE IF NOT EXISTS bist_demo_quotes (
    symbol VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin PRIMARY KEY,
    index_slot TINYINT UNSIGNED NULL UNIQUE,
    last_price DECIMAL(12,2) NOT NULL,
    previous_close DECIMAL(12,2) NOT NULL,
    volume_tl BIGINT UNSIGNED NOT NULL DEFAULT 0,
    CHECK (index_slot IS NULL OR index_slot BETWEEN 1 AND 4),
    CHECK (last_price > 0 AND previous_close > 0)
) ENGINE=InnoDB;

INSERT INTO bist_demo_quotes (symbol,index_slot,last_price,previous_close,volume_tl)
VALUES ('BIST 100',1,10452.40,10320.10,0),('BIST 30',2,11580.16,11603.00,0),
       ('BIST BANKA',3,14140.50,14001.20,0),('BIST SINAI',4,13090.00,13090.00,0)
ON DUPLICATE KEY UPDATE symbol=bist_demo_quotes.symbol;

INSERT INTO bist_demo_quotes (symbol,last_price,previous_close,volume_tl)
WITH RECURSIVE series(n) AS (
    SELECT 1 UNION ALL SELECT n+1 FROM series WHERE n<100
), prices AS (
    SELECT n, 20 + MOD(n*3971,48000)/100 AS base_price FROM series
)
SELECT CONCAT('TEST', LPAD(n,3,'0')), ROUND(base_price*(10000+MOD(n*317,1801)-900)/10000,2),
       base_price, 5000000+MOD(n*73451329,950000000)
FROM prices
ON DUPLICATE KEY UPDATE symbol=bist_demo_quotes.symbol;
