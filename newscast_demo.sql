-- ht_ticker için yerel Newscast provası. Kurulum hiçbir kaydı yayına vermez.
SET NAMES utf8mb4;
USE ht_ticker;
CREATE TABLE IF NOT EXISTS tbl_son_dakika_state (
    sd_type VARCHAR(48) NOT NULL,
    sd_value1 TEXT NOT NULL,
    sd_value2 TEXT NULL,
    status TINYINT NOT NULL DEFAULT 0,
    is_debug TINYINT NOT NULL DEFAULT 1,
    updated_at TIMESTAMP(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (is_debug, sd_type),
    CHECK (status IN (0,1))
) ENGINE=InnoDB;
INSERT INTO tbl_son_dakika_state (sd_type, sd_value1, sd_value2) VALUES
('SonDakikaTicker', '["TEST • SON DAKİKA"]', NULL),
('BirazdanTicker', '["TEST • BİRAZDAN"]', NULL),
('KJSonDakika', 'TEST • SON DAKİKA', 'ÖRNEK ALT SATIR'),
('AzSonraLogolu', '["TEST • AZ SONRA LOGOLU"]', '["ÖRNEK ALT SATIR"]'),
('AzSonraCanli', '["TEST • AZ SONRA CANLI"]', '["ÖRNEK ALT SATIR"]')
ON DUPLICATE KEY UPDATE sd_type=tbl_son_dakika_state.sd_type;

-- Workbench'te denemek için yalnızca istenen satırı yorumdan çıkarıp çalıştırın.
-- UPDATE tbl_son_dakika_state SET status=1 WHERE is_debug=1 AND sd_type='SonDakikaTicker';
-- UPDATE tbl_son_dakika_state SET status=0 WHERE is_debug=1 AND sd_type='SonDakikaTicker';
-- Aynı katmanda geçiş için tek sorgu kullanın.
-- UPDATE tbl_son_dakika_state SET status=(sd_type='BirazdanTicker') WHERE is_debug=1 AND sd_type IN ('SonDakikaTicker','BirazdanTicker');
-- UPDATE tbl_son_dakika_state SET status=0 WHERE is_debug=1;
