-- =====================================================================
-- Haber tabloları: yayın veritabanındaki (haberturktv_news) düzenin yerel kopyası
--
-- Bu betik YALNIZCA yerel MySQL'de (127.0.0.1) çalıştırılır. Yayın sunucusunda çalıştırmayın.
-- Program haberleri artık bu tablolardan okur:
--
--   tbl_kayan_yazi                  ana bant haberleri
--   tbl_kayan_yazi_group            ana bant kategorileri
--   tbl_sondakika_ticker            tek satır son dakika
--   tbl_sondakika_ticker_birazdan   birazdan
--   tbl_son_dakika                  iki satırlı son dakika (KJ)
--
-- Tablo tanımları yayın sunucusundaki SHOW CREATE TABLE çıktılarıyla aynıdır.
-- Betik tekrar çalıştırılabilir: var olan tabloya ve içindeki veriye dokunmaz.
-- Eski tablolar (categories, ticker_messages) silinmez; haberleri yeni tablolar boşsa bir kez kopyalanır.
-- =====================================================================

USE ht_ticker;

-- Yayın tablolarındaki '0000-00-00 00:00:00' varsayılanları MySQL 8'in katı kipinde kabul edilmez.
SET SESSION sql_mode = '';

CREATE TABLE IF NOT EXISTS `tbl_kayan_yazi_group` (
 `kyg_id` int(11) NOT NULL AUTO_INCREMENT,
 `kyg_name` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `kyg_name_tr` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `kyg_gecis_sec` int(10) unsigned NOT NULL DEFAULT '0',
 `kyg_header_color` varchar(20) COLLATE utf8_turkish_ci NOT NULL DEFAULT '0,0,0',
 `kyg_al` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `kyg_ver` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `kyg_status` int(11) NOT NULL,
 PRIMARY KEY (`kyg_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

CREATE TABLE IF NOT EXISTS `tbl_kayan_yazi` (
 `rec_id` int(11) NOT NULL AUTO_INCREMENT,
 `parent_id` int(11) NOT NULL DEFAULT '0',
 `dir_id` int(5) NOT NULL DEFAULT '0',
 `kayan_yazi_group_id` int(10) unsigned NOT NULL,
 `title` text COLLATE utf8_turkish_ci NOT NULL,
 `order` int(11) NOT NULL,
 `onay` tinyint(1) NOT NULL,
 `kayan_yazi_date` datetime NOT NULL,
 `kayan_yazi_expire_date` datetime DEFAULT NULL,
 `updated` tinyint(4) NOT NULL DEFAULT '1',
 `status` tinyint(4) NOT NULL DEFAULT '1',
 PRIMARY KEY (`rec_id`),
 KEY `order` (`order`),
 KEY `onay` (`onay`),
 KEY `kayan_yazi_date` (`kayan_yazi_date`),
 KEY `dir_id` (`dir_id`),
 KEY `updated` (`updated`),
 KEY `kayan_yazi_expire_date` (`kayan_yazi_expire_date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

CREATE TABLE IF NOT EXISTS `tbl_sondakika_ticker` (
 `rec_id` int(11) NOT NULL AUTO_INCREMENT,
 `parent_id` int(11) NOT NULL DEFAULT '0',
 `dir_id` int(11) NOT NULL DEFAULT '0',
 `title` text COLLATE utf8_turkish_ci NOT NULL,
 `order` int(11) NOT NULL,
 `onay` tinyint(1) NOT NULL DEFAULT '0',
 `kayan_yazi_date` datetime NOT NULL,
 `updated` tinyint(4) NOT NULL DEFAULT '1',
 `sdt_tweet_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT '',
 `sdt_tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
 `status` tinyint(4) NOT NULL DEFAULT '1',
 PRIMARY KEY (`rec_id`),
 KEY `order` (`order`),
 KEY `onay` (`onay`),
 KEY `kayan_yazi_date` (`kayan_yazi_date`),
 KEY `dir_id` (`dir_id`),
 KEY `updated` (`updated`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

CREATE TABLE IF NOT EXISTS `tbl_sondakika_ticker_birazdan` (
 `rec_id` int(11) NOT NULL AUTO_INCREMENT,
 `parent_id` int(11) NOT NULL DEFAULT '0',
 `dir_id` int(11) NOT NULL DEFAULT '0',
 `title` text COLLATE utf8_turkish_ci NOT NULL,
 `order` int(11) NOT NULL,
 `onay` tinyint(1) NOT NULL DEFAULT '0',
 `kayan_yazi_date` datetime NOT NULL,
 `updated` tinyint(4) NOT NULL DEFAULT '1',
 `sdt_tweet_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT '',
 `sdt_tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
 `status` tinyint(4) NOT NULL DEFAULT '1',
 PRIMARY KEY (`rec_id`),
 KEY `order` (`order`),
 KEY `onay` (`onay`),
 KEY `kayan_yazi_date` (`kayan_yazi_date`),
 KEY `dir_id` (`dir_id`),
 KEY `updated` (`updated`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

CREATE TABLE IF NOT EXISTS `tbl_son_dakika` (
 `rec_id` int(10) unsigned NOT NULL AUTO_INCREMENT,
 `type_code` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT 'SonDakikaKJ',
 `yazi1` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `yazi2` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `yazi3` varchar(255) COLLATE utf8_turkish_ci NOT NULL,
 `rec_date` date NOT NULL,
 `rec_time` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
 `sira_no` int(10) unsigned NOT NULL DEFAULT '0',
 `rec_status` tinyint(1) NOT NULL,
 `edit_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT ' ',
 `onay_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT ' ',
 `delete_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT ' ',
 `tweet_username` varchar(50) COLLATE utf8_turkish_ci NOT NULL DEFAULT '',
 `tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
 `yayin_status` tinyint(4) NOT NULL DEFAULT '0',
 PRIMARY KEY (`rec_id`),
 KEY `rec_time` (`rec_time`),
 KEY `yayin_status` (`yayin_status`),
 KEY `IX_sondakika_order` (`rec_status`,`sira_no`,`rec_time`),
 KEY `rec_date` (`rec_date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_turkish_ci;

-- ---------------------------------------------------------------------
-- Kategoriler: yayın sunucusundaki altı satırın aynısı.
-- Gündem (7) yayın sunucusunda da bu tabloda yoktur; program onu kendisi tanır.
-- ---------------------------------------------------------------------
INSERT INTO tbl_kayan_yazi_group (kyg_id, kyg_name, kyg_name_tr, kyg_gecis_sec, kyg_header_color, kyg_al, kyg_ver, kyg_status)
SELECT * FROM (
  SELECT 1 AS kyg_id, 'HABER' AS kyg_name, 'HABER' AS kyg_name_tr, 3 AS kyg_gecis_sec, '0.322,0,0' AS kyg_header_color, 'HABER TICKER AL' AS kyg_al, 'HABER TICKER VER' AS kyg_ver, 1 AS kyg_status
  UNION ALL SELECT 2, 'EKONOMI',  'EKONOMİ',  2, '0,0,0.282', 'EKONOMI TICKER AL',  'EKONOMI TICKER VER',  1
  UNION ALL SELECT 3, 'SPOR',     'SPOR',     4, '0,0.282,0', 'SPOR TICKER AL',     'SPOR TICKER VER',     1
  UNION ALL SELECT 4, 'HAVA_YOL', 'HAVA YOL', 0, '0,0,0',     'HAVA YOL TICKER AL', 'HAVA YOL TICKER VER', 1
  UNION ALL SELECT 5, 'BUGUN',    'BUGÜN',    5, '0,0,0',     'BUGUN TICKER AL',    'BUGUN TICKER VER',    1
  UNION ALL SELECT 6, 'DUNYA',    'DÜNYA',    1, '0.322,0,0', 'DUNYA TICKER AL',    'DUNYA TICKER VER',    1
) AS yayin
WHERE NOT EXISTS (SELECT 1 FROM tbl_kayan_yazi_group);

-- ---------------------------------------------------------------------
-- Eski yerel haberleri yeni tablolara kopyala (yalnızca yeni tablo boşsa).
-- Eski kategori kodu -> yayın grubu: GUNDEM ve GENEL 7, EKONOMI 2, SPOR 3, HAVAYOL 4, DUNYA 6.
-- Sıra bütün bant için tek olduğundan kategori sırası binler basamağına yazılır.
-- ---------------------------------------------------------------------
INSERT INTO tbl_kayan_yazi (kayan_yazi_group_id, title, `order`, onay, kayan_yazi_date, kayan_yazi_expire_date, status)
SELECT CASE c.code WHEN 'EKONOMI' THEN 2 WHEN 'SPOR' THEN 3 WHEN 'HAVAYOL' THEN 4 WHEN 'DUNYA' THEN 6 ELSE 7 END,
       m.text1,
       CASE c.code WHEN 'EKONOMI' THEN 2000 WHEN 'DUNYA' THEN 3000 WHEN 'SPOR' THEN 4000 WHEN 'HAVAYOL' THEN 5000
                   WHEN 'GENEL' THEN 1500 ELSE 1000 END + m.sort_order,
       m.is_active, m.created_at, m.valid_to, 1
FROM ticker_messages m JOIN categories c ON c.id = m.category_id
WHERE m.message_type = 'MAIN' AND NOT EXISTS (SELECT 1 FROM tbl_kayan_yazi)
ORDER BY c.sort_order, m.sort_order, m.id;

INSERT INTO tbl_sondakika_ticker (title, `order`, onay, kayan_yazi_date, status)
SELECT m.text1, m.sort_order, 0, m.created_at, m.is_active
FROM ticker_messages m
WHERE m.message_type = 'SD_TEK' AND NOT EXISTS (SELECT 1 FROM tbl_sondakika_ticker)
ORDER BY m.sort_order, m.id;

INSERT INTO tbl_sondakika_ticker_birazdan (title, `order`, onay, kayan_yazi_date, status)
SELECT m.text1, m.sort_order, 0, m.created_at, m.is_active
FROM ticker_messages m
WHERE m.message_type = 'BIRAZDAN' AND NOT EXISTS (SELECT 1 FROM tbl_sondakika_ticker_birazdan)
ORDER BY m.sort_order, m.id;

INSERT INTO tbl_son_dakika (type_code, yazi1, yazi2, yazi3, rec_date, rec_time, sira_no, rec_status)
SELECT 'SonDakikaKJ2021', m.text1, IFNULL(m.text2, ''), m.bumper_type, DATE(m.created_at), m.created_at, m.sort_order, m.is_active
FROM ticker_messages m
WHERE m.message_type = 'SD_KJ' AND NOT EXISTS (SELECT 1 FROM tbl_son_dakika)
ORDER BY m.sort_order, m.id;

-- Kontrol: her bantta yayına hazır kaç kayıt var?
SELECT 'ana bant' AS bant, COUNT(*) AS yayinda FROM tbl_kayan_yazi WHERE status = 1 AND onay = 1
UNION ALL SELECT 'son dakika', COUNT(*) FROM tbl_sondakika_ticker WHERE status = 1
UNION ALL SELECT 'birazdan', COUNT(*) FROM tbl_sondakika_ticker_birazdan WHERE status = 1
UNION ALL SELECT 'son dakika KJ', COUNT(*) FROM tbl_son_dakika WHERE rec_status = 1;
