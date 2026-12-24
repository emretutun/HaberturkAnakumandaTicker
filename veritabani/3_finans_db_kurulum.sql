-- =====================================================================
-- Finans tablosu (tbl_security) - YEREL kurulum
-- Yayindaki haberturktv.tbl_security tablosunun tanimiyla ayni yapidadir.
-- Yalnizca yerel MySQL'de (127.0.0.1, ht_ticker) calistirilir.
-- Yayin sunucusunda CALISTIRILMAZ: orada tablo zaten vardir ve canli beslenir.
-- Tekrar calistirilabilir: var olan tabloyu ve kayitlari bozmaz.
-- =====================================================================
USE ht_ticker;
SET NAMES utf8mb4;
SET SESSION sql_mode = '';

CREATE TABLE IF NOT EXISTS `tbl_security` (
  `sec_id` int(11) NOT NULL AUTO_INCREMENT,
  `sec_code` varchar(100) CHARACTER SET utf8 COLLATE utf8_unicode_ci NOT NULL,
  `sec_code_source` varchar(100) CHARACTER SET utf8 COLLATE utf8_unicode_ci NOT NULL DEFAULT '' COMMENT 'Optional security code source information to be used on subscription',
  `sec_code_reverse` varchar(100) COLLATE utf8_turkish_ci NOT NULL DEFAULT '',
  `sec_name` varchar(50) COLLATE utf8_turkish_ci NOT NULL,
  `sec_long_name` varchar(100) COLLATE utf8_turkish_ci NOT NULL DEFAULT '',
  `num_decimals` tinyint(3) unsigned NOT NULL DEFAULT '2' COMMENT 'Gösterimde tercih edilen virgülden sonraki ondalık adedi',
  `price_field` varchar(20) COLLATE utf8_turkish_ci NOT NULL DEFAULT 'LAST_PRICE',
  `security_options` text COLLATE utf8_turkish_ci COMMENT 'JSON additional security options',
  `type` tinyint(3) unsigned NOT NULL DEFAULT '1' COMMENT '1: Hisse, 2: Vob, 3: Cds, 4: Emtia, 5: Repo, 6: Tahvil, 7: Eurobond, 8: Endeks, 9: Kurlar/Pariteler',
  `data_source` tinyint(3) unsigned NOT NULL DEFAULT '0' COMMENT '0: BB SAPI, 1: ForeksDB',
  `data_source_code` varchar(60) COLLATE utf8_turkish_ci NOT NULL DEFAULT '' COMMENT 'Source code for the alternative data source',
  `livedata_check_enabled` tinyint(1) unsigned NOT NULL DEFAULT '1',
  `livedata_check_age` int(11) NOT NULL DEFAULT '300',
  `last_price` decimal(18,4) NOT NULL DEFAULT '0.0000' COMMENT 'Son fiyat',
  `percent_change` decimal(18,6) NOT NULL DEFAULT '0.000000' COMMENT 'Son kapanışa göre yüzde değişimi',
  `price_change` decimal(18,4) NOT NULL DEFAULT '0.0000' COMMENT 'Son kapanışa göre fiyat değişimi',
  `extra_data` text COLLATE utf8_turkish_ci COMMENT 'JSON additional security data',
  `price_change_time` datetime(3) NOT NULL DEFAULT '0000-00-00 00:00:00.000',
  `is_enabled` tinyint(1) unsigned NOT NULL DEFAULT '1',
  `last_update_time` datetime(3) NOT NULL DEFAULT '0000-00-00 00:00:00.000',
  PRIMARY KEY (`sec_id`),
  UNIQUE KEY `sec_code` (`sec_code`),
  KEY `sec_long_name` (`sec_long_name`),
  KEY `sec_name` (`sec_name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

-- Ornek kayitlar: numara, kod, ad ve ondalik sayisi yayindaki kayitlarla aynidir.
-- Fiyatlar 2026-12-24 gunu okunan ornek degerlerdir; yerelde kendiliginden degismez.
-- Tablo bossa eklenir.
INSERT INTO tbl_security
  (sec_id, sec_code, sec_name, sec_long_name, num_decimals, data_source, last_price, percent_change, price_change, price_change_time, last_update_time)
SELECT * FROM (
  SELECT 108 AS sec_id, 'EURTRY Curncy' AS sec_code, 'EURO/TL' AS sec_name, 'EURO/TL' AS sec_long_name, 4 AS num_decimals, 0 AS data_source, 55.2582 AS last_price, 0.112000 AS percent_change, 0.0618 AS price_change, NOW(3) AS price_change_time, NOW(3) AS last_update_time
  UNION ALL SELECT 109, 'USDTRY Curncy', 'DOLAR/TL',  'DOLAR/TL',     4, 0, 51.6275,    0.160800,  0.0829,   NOW(3), NOW(3)
  UNION ALL SELECT 110, 'XU100 Index',   'BIST 100',  'BIST 100',     2, 1, 11075.1500, 1.150000,  125.7200, NOW(3), NOW(3)
  UNION ALL SELECT 117, 'CL1 Comdty',    'PETROL',    'ABD HAM PETROL', 2, 0, 80.7000,  -0.725800, -0.5900,  NOW(3), NOW(3)
  UNION ALL SELECT 120, 'CO1 Comdty',    'BRENT',     'BRENT PETROL', 2, 0, 90.1300,    -0.573600, -0.5200,  NOW(3), NOW(3)
  UNION ALL SELECT 123, 'EURUSD Curncy', 'EURO/DOLAR', 'EURO/DOLAR',  4, 0, 1.0695,     0.178000,  0.0019,   NOW(3), NOW(3)
  UNION ALL SELECT 169, 'XAU Curncy',    'ALTIN ONS', 'ALTIN ONS',    2, 0, 3642.3800,  0.473900,  17.1800,  NOW(3), NOW(3)
  UNION ALL SELECT 22501, 'GAU/TRY',     'Ons Altın Gram Altın', 'GRAM ALTIN', 3, 1, 6046.7510, 0.901207, 54.0070, NOW(3), NOW(3)
  UNION ALL SELECT 83373, 'XU050 Index', 'BIST 50',   'BIST 50',      2, 1, 10477.3100, 1.160000,  119.9600, NOW(3), NOW(3)
  UNION ALL SELECT 83379, 'XU030 Index', 'BIST 30',   'BIST 30',      2, 1, 14051.7200, 1.140000,  158.9900, NOW(3), NOW(3)
  UNION ALL SELECT 83501, 'XAG Curncy',  'GÜMÜŞ',     'GÜMÜŞ (SPOT)', 2, 0, 42.5510,    1.877800,  0.7843,   NOW(3), NOW(3)
) ornek
WHERE NOT EXISTS (SELECT 1 FROM tbl_security);

-- Sponsor piyasa tablolarinin "Endeksler" sayfasi icin iki endeks (kayit varsa dokunulmaz).
INSERT IGNORE INTO tbl_security
  (sec_id, sec_code, sec_name, sec_long_name, num_decimals, data_source, last_price, percent_change, price_change, price_change_time, last_update_time)
VALUES
  (83415, 'XUSIN Index', 'BIST SINAİ',      'BIST SINAİ',      2, 0, 12798.0700, 0.980900, 124.3200, NOW(3), NOW(3)),
  (83416, 'XBANK Index', 'BIST BANKACILIK', 'BIST BANKACILIK', 2, 0, 14829.1000, 3.083700, 443.6000, NOW(3), NOW(3));

-- Programin kendi tablosu (economy_items): hangi kalemin hangi finans kaydindan okunacagi.
-- sec_code sutunu yoksa eklenir.
SET @var := (SELECT COUNT(*) FROM information_schema.columns
             WHERE table_schema = DATABASE() AND table_name = 'economy_items' AND column_name = 'sec_code');
SET @sql := IF(@var = 0, 'ALTER TABLE economy_items ADD COLUMN sec_code VARCHAR(100) NULL', 'SELECT 1');
PREPARE s FROM @sql; EXECUTE s; DEALLOCATE PREPARE s;

-- Mevcut dort kalem, fiyat kodu bos olanlar icin eslestirilir (ALTIN = gram altin).
UPDATE economy_items SET sec_code = 'XU100 Index'   WHERE sec_code IS NULL AND shm_base_key = '/economy/1604';
UPDATE economy_items SET sec_code = 'USDTRY Curncy' WHERE sec_code IS NULL AND shm_base_key = '/economy/1590';
UPDATE economy_items SET sec_code = 'EURTRY Curncy' WHERE sec_code IS NULL AND shm_base_key = '/economy/1586';
UPDATE economy_items SET sec_code = 'GAU/TRY'       WHERE sec_code IS NULL AND shm_base_key = '/economy/1415';

SELECT e.id, e.display_name, e.shm_base_key, e.sec_code, s.last_price, s.price_change, s.num_decimals
FROM economy_items e LEFT JOIN tbl_security s ON s.sec_code = e.sec_code AND s.is_enabled = 1
ORDER BY e.sort_order, e.id;
