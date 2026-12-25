-- =====================================================================
-- Habertürk Anakumanda Ticker - yerel test veritabanı (tek dosya)
--
-- Boş bir yerel MySQL 8'de bir kez çalıştırın: ht_ticker veritabanını,
-- bütün tabloları ve örnek kayıtları kurar. Yayın sunucusunda çalıştırmayın.
-- Var olan bir ht_ticker üzerinde çalışmaz (tablo zaten var hatası verir,
-- hiçbir şeyi silmez).
--
-- Programın kendi tabloları : app_settings, economy_items, playlist_templates,
--                             playlist_template_items, tbl_son_dakika_state (Newscast provası),
--                             bist_demo_quotes (sponsor için örnek hisseler)
--                             panel_layouts tablosunu program ilk açılışta kendisi kurar.
-- Yayın düzenindeki tablolar: tbl_kayan_yazi, tbl_kayan_yazi_group, tbl_sondakika_ticker,
--                             tbl_sondakika_ticker_birazdan, tbl_son_dakika  (haberturktv_news)
--                             tbl_security                                    (haberturktv)
-- =====================================================================

CREATE DATABASE ht_ticker CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE ht_ticker;


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `app_settings` (
  `setting_key` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `setting_value` varchar(255) COLLATE utf8mb4_turkish_ci NOT NULL,
  `viz_container` varchar(100) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  `description` varchar(255) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  PRIMARY KEY (`setting_key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `app_settings` VALUES ('ramazan_city_list','6,34,35','DataRoot$sabitList','Iftar/imsak sehir plakalari');
INSERT INTO `app_settings` VALUES ('ramazan_status','0','HIDDEN_CONTROLLERS$ramazanStatus','Ramazan banner 0/1');
INSERT INTO `app_settings` VALUES ('sd_kj_type','NORMAL','SonDkKj$down$type','NORMAL / YAS');
INSERT INTO `app_settings` VALUES ('sd_main_volume_on','1','SonDkKj$down$isMainSdBumperVolumeOn','Master ses 0/1');
INSERT INTO `app_settings` VALUES ('sd_volume_level','55','SonDkKj$down$SdBumperVolumeControl','Bumper ses seviyesi');
INSERT INTO `app_settings` VALUES ('sd_volume_on','1','SonDkKj$down$isSdBumperVolumeOn','Mesaj bazli ses 0/1');
INSERT INTO `app_settings` VALUES ('tobleron_status','ON','HIDDEN_CONTROLLERS$tobleronStatus','Tobleron durumu ON/OFF');
INSERT INTO `app_settings` VALUES ('viz_host','127.0.0.1',NULL,'SADECE 127.0.0.1 - degistirilmez');
INSERT INTO `app_settings` VALUES ('viz_port','6100',NULL,'Viz Engine portu');
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `bist_demo_quotes` (
  `symbol` varchar(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  `index_slot` tinyint unsigned DEFAULT NULL,
  `last_price` decimal(12,2) NOT NULL,
  `previous_close` decimal(12,2) NOT NULL,
  `volume_tl` bigint unsigned NOT NULL DEFAULT '0',
  PRIMARY KEY (`symbol`),
  UNIQUE KEY `index_slot` (`index_slot`),
  CONSTRAINT `bist_demo_quotes_chk_1` CHECK (((`index_slot` is null) or (`index_slot` between 1 and 4))),
  CONSTRAINT `bist_demo_quotes_chk_2` CHECK (((`last_price` > 0) and (`previous_close` > 0)))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `bist_demo_quotes` VALUES ('BIST 100',1,10452.40,10320.10,0);
INSERT INTO `bist_demo_quotes` VALUES ('BIST 30',2,11580.16,11603.00,0);
INSERT INTO `bist_demo_quotes` VALUES ('BIST BANKA',3,14140.50,14001.20,0);
INSERT INTO `bist_demo_quotes` VALUES ('BIST SINAI',4,13090.00,13090.00,0);
INSERT INTO `bist_demo_quotes` VALUES ('TEST001',NULL,56.23,59.71,78451329);
INSERT INTO `bist_demo_quotes` VALUES ('TEST002',NULL,96.78,99.42,151902658);
INSERT INTO `bist_demo_quotes` VALUES ('TEST003',NULL,139.84,139.13,225353987);
INSERT INTO `bist_demo_quotes` VALUES ('TEST004',NULL,185.42,178.84,298805316);
INSERT INTO `bist_demo_quotes` VALUES ('TEST005',NULL,233.52,218.55,372256645);
INSERT INTO `bist_demo_quotes` VALUES ('TEST006',NULL,237.63,258.26,445707974);
INSERT INTO `bist_demo_quotes` VALUES ('TEST007',NULL,283.61,297.97,519159303);
INSERT INTO `bist_demo_quotes` VALUES ('TEST008',NULL,332.11,337.68,592610632);
INSERT INTO `bist_demo_quotes` VALUES ('TEST009',NULL,383.13,377.39,666061961);
INSERT INTO `bist_demo_quotes` VALUES ('TEST010',NULL,436.66,417.10,739513290);
INSERT INTO `bist_demo_quotes` VALUES ('TEST011',NULL,492.72,456.81,812964619);
INSERT INTO `bist_demo_quotes` VALUES ('TEST012',NULL,461.86,496.52,886415948);
INSERT INTO `bist_demo_quotes` VALUES ('TEST013',NULL,54.09,56.23,9867277);
INSERT INTO `bist_demo_quotes` VALUES ('TEST014',NULL,95.33,95.94,83318606);
INSERT INTO `bist_demo_quotes` VALUES ('TEST015',NULL,139.08,135.65,156769935);
INSERT INTO `bist_demo_quotes` VALUES ('TEST016',NULL,185.36,175.36,230221264);
INSERT INTO `bist_demo_quotes` VALUES ('TEST017',NULL,234.15,215.07,303672593);
INSERT INTO `bist_demo_quotes` VALUES ('TEST018',NULL,239.57,254.78,377123922);
INSERT INTO `bist_demo_quotes` VALUES ('TEST019',NULL,286.24,294.49,450575251);
INSERT INTO `bist_demo_quotes` VALUES ('TEST020',NULL,335.44,334.20,524026580);
INSERT INTO `bist_demo_quotes` VALUES ('TEST021',NULL,387.15,373.91,597477909);
INSERT INTO `bist_demo_quotes` VALUES ('TEST022',NULL,441.37,413.62,670929238);
INSERT INTO `bist_demo_quotes` VALUES ('TEST023',NULL,416.47,453.33,744380567);
INSERT INTO `bist_demo_quotes` VALUES ('TEST024',NULL,468.59,493.04,817831896);
INSERT INTO `bist_demo_quotes` VALUES ('TEST025',NULL,51.81,52.75,891283225);
INSERT INTO `bist_demo_quotes` VALUES ('TEST026',NULL,93.74,92.46,14734554);
INSERT INTO `bist_demo_quotes` VALUES ('TEST027',NULL,138.18,132.17,88185883);
INSERT INTO `bist_demo_quotes` VALUES ('TEST028',NULL,185.15,171.88,161637212);
INSERT INTO `bist_demo_quotes` VALUES ('TEST029',NULL,196.52,211.59,235088541);
INSERT INTO `bist_demo_quotes` VALUES ('TEST030',NULL,241.37,251.30,308539870);
INSERT INTO `bist_demo_quotes` VALUES ('TEST031',NULL,288.74,291.01,381991199);
INSERT INTO `bist_demo_quotes` VALUES ('TEST032',NULL,338.62,330.72,455442528);
INSERT INTO `bist_demo_quotes` VALUES ('TEST033',NULL,391.03,370.43,528893857);
INSERT INTO `bist_demo_quotes` VALUES ('TEST034',NULL,445.95,410.14,602345186);
INSERT INTO `bist_demo_quotes` VALUES ('TEST035',NULL,422.36,449.85,675796515);
INSERT INTO `bist_demo_quotes` VALUES ('TEST036',NULL,475.17,489.56,749247844);
INSERT INTO `bist_demo_quotes` VALUES ('TEST037',NULL,49.38,49.27,822699173);
INSERT INTO `bist_demo_quotes` VALUES ('TEST038',NULL,92.01,88.98,896150502);
INSERT INTO `bist_demo_quotes` VALUES ('TEST039',NULL,137.14,128.69,19601831);
INSERT INTO `bist_demo_quotes` VALUES ('TEST040',NULL,154.47,168.40,93053160);
INSERT INTO `bist_demo_quotes` VALUES ('TEST041',NULL,197.50,208.11,166504489);
INSERT INTO `bist_demo_quotes` VALUES ('TEST042',NULL,243.04,247.82,239955818);
INSERT INTO `bist_demo_quotes` VALUES ('TEST043',NULL,291.10,287.53,313407147);
INSERT INTO `bist_demo_quotes` VALUES ('TEST044',NULL,341.67,327.24,386858476);
INSERT INTO `bist_demo_quotes` VALUES ('TEST045',NULL,394.76,366.95,460309805);
INSERT INTO `bist_demo_quotes` VALUES ('TEST046',NULL,377.14,406.66,533761134);
INSERT INTO `bist_demo_quotes` VALUES ('TEST047',NULL,428.11,446.37,607212463);
INSERT INTO `bist_demo_quotes` VALUES ('TEST048',NULL,481.61,486.08,680663792);
INSERT INTO `bist_demo_quotes` VALUES ('TEST049',NULL,46.82,45.79,754115121);
INSERT INTO `bist_demo_quotes` VALUES ('TEST050',NULL,90.13,85.50,827566450);
INSERT INTO `bist_demo_quotes` VALUES ('TEST051',NULL,135.97,125.21,901017779);
INSERT INTO `bist_demo_quotes` VALUES ('TEST052',NULL,154.61,164.92,24469108);
INSERT INTO `bist_demo_quotes` VALUES ('TEST053',NULL,198.33,204.63,97920437);
INSERT INTO `bist_demo_quotes` VALUES ('TEST054',NULL,244.56,244.34,171371766);
INSERT INTO `bist_demo_quotes` VALUES ('TEST055',NULL,293.31,284.05,244823095);
INSERT INTO `bist_demo_quotes` VALUES ('TEST056',NULL,344.58,323.76,318274424);
INSERT INTO `bist_demo_quotes` VALUES ('TEST057',NULL,332.90,363.47,391725753);
INSERT INTO `bist_demo_quotes` VALUES ('TEST058',NULL,382.05,403.18,465177082);
INSERT INTO `bist_demo_quotes` VALUES ('TEST059',NULL,433.72,442.89,538628411);
INSERT INTO `bist_demo_quotes` VALUES ('TEST060',NULL,487.91,482.60,612079740);
INSERT INTO `bist_demo_quotes` VALUES ('TEST061',NULL,44.12,42.31,685531069);
INSERT INTO `bist_demo_quotes` VALUES ('TEST062',NULL,88.12,82.02,758982398);
INSERT INTO `bist_demo_quotes` VALUES ('TEST063',NULL,112.72,121.73,832433727);
INSERT INTO `bist_demo_quotes` VALUES ('TEST064',NULL,154.61,161.44,905885056);
INSERT INTO `bist_demo_quotes` VALUES ('TEST065',NULL,199.02,201.15,29336385);
INSERT INTO `bist_demo_quotes` VALUES ('TEST066',NULL,245.94,240.86,102787714);
INSERT INTO `bist_demo_quotes` VALUES ('TEST067',NULL,295.38,280.57,176239043);
INSERT INTO `bist_demo_quotes` VALUES ('TEST068',NULL,347.34,320.28,249690372);
INSERT INTO `bist_demo_quotes` VALUES ('TEST069',NULL,336.99,359.99,323141701);
INSERT INTO `bist_demo_quotes` VALUES ('TEST070',NULL,386.83,399.70,396593030);
INSERT INTO `bist_demo_quotes` VALUES ('TEST071',NULL,439.19,439.41,470044359);
INSERT INTO `bist_demo_quotes` VALUES ('TEST072',NULL,494.07,479.12,543495688);
INSERT INTO `bist_demo_quotes` VALUES ('TEST073',NULL,41.27,38.83,616947017);
INSERT INTO `bist_demo_quotes` VALUES ('TEST074',NULL,71.82,78.54,690398346);
INSERT INTO `bist_demo_quotes` VALUES ('TEST075',NULL,111.89,118.25,763849675);
INSERT INTO `bist_demo_quotes` VALUES ('TEST076',NULL,154.47,157.96,837301004);
INSERT INTO `bist_demo_quotes` VALUES ('TEST077',NULL,199.57,197.67,910752333);
INSERT INTO `bist_demo_quotes` VALUES ('TEST078',NULL,247.18,237.38,34203662);
INSERT INTO `bist_demo_quotes` VALUES ('TEST079',NULL,297.32,277.09,107654991);
INSERT INTO `bist_demo_quotes` VALUES ('TEST080',NULL,292.91,316.80,181106320);
INSERT INTO `bist_demo_quotes` VALUES ('TEST081',NULL,340.93,356.51,254557649);
INSERT INTO `bist_demo_quotes` VALUES ('TEST082',NULL,391.47,396.22,328008978);
INSERT INTO `bist_demo_quotes` VALUES ('TEST083',NULL,444.52,435.93,401460307);
INSERT INTO `bist_demo_quotes` VALUES ('TEST084',NULL,500.09,475.64,474911636);
INSERT INTO `bist_demo_quotes` VALUES ('TEST085',NULL,38.29,35.35,548362965);
INSERT INTO `bist_demo_quotes` VALUES ('TEST086',NULL,70.16,75.06,621814294);
INSERT INTO `bist_demo_quotes` VALUES ('TEST087',NULL,110.91,114.77,695265623);
INSERT INTO `bist_demo_quotes` VALUES ('TEST088',NULL,154.19,154.48,768716952);
INSERT INTO `bist_demo_quotes` VALUES ('TEST089',NULL,199.98,194.19,842168281);
INSERT INTO `bist_demo_quotes` VALUES ('TEST090',NULL,248.28,233.90,915619610);
INSERT INTO `bist_demo_quotes` VALUES ('TEST091',NULL,249.83,273.61,39070939);
INSERT INTO `bist_demo_quotes` VALUES ('TEST092',NULL,296.02,313.32,112522268);
INSERT INTO `bist_demo_quotes` VALUES ('TEST093',NULL,344.73,353.03,185973597);
INSERT INTO `bist_demo_quotes` VALUES ('TEST094',NULL,395.96,392.74,259424926);
INSERT INTO `bist_demo_quotes` VALUES ('TEST095',NULL,449.70,432.45,332876255);
INSERT INTO `bist_demo_quotes` VALUES ('TEST096',NULL,505.97,472.16,406327584);
INSERT INTO `bist_demo_quotes` VALUES ('TEST097',NULL,29.42,31.87,479778913);
INSERT INTO `bist_demo_quotes` VALUES ('TEST098',NULL,68.35,71.58,553230242);
INSERT INTO `bist_demo_quotes` VALUES ('TEST099',NULL,109.80,111.29,626681571);
INSERT INTO `bist_demo_quotes` VALUES ('TEST100',NULL,153.76,151.00,700132900);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `economy_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `display_name` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `shm_base_key` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `decimal_places` tinyint DEFAULT NULL,
  `value_num` decimal(18,6) DEFAULT NULL,
  `change_dir` tinyint NOT NULL DEFAULT '0',
  `sort_order` int NOT NULL DEFAULT '0',
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `sec_code` varchar(100) COLLATE utf8mb4_turkish_ci DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `economy_items` VALUES (1,'BIST 100','/economy/1604',2,14300.550000,1,1,1,'2026-12-25 09:44:02','XU100 Index');
INSERT INTO `economy_items` VALUES (2,'DOLAR','/economy/1590',4,48.700100,-1,2,1,'2026-12-25 09:44:02','USDTRY Curncy');
INSERT INTO `economy_items` VALUES (3,'EURO','/economy/1586',4,52.315000,0,3,1,'2026-12-25 09:44:02','EURTRY Curncy');
INSERT INTO `economy_items` VALUES (4,'ALTIN','/economy/1415',2,5123.400000,1,4,1,'2026-12-25 09:44:02','GAU/TRY');
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `playlist_template_items` (
  `template_id` int NOT NULL,
  `category_id` int NOT NULL,
  `item_count` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`template_id`,`category_id`),
  KEY `fk_pti_category` (`category_id`),
  CONSTRAINT `fk_pti_template` FOREIGN KEY (`template_id`) REFERENCES `playlist_templates` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `playlist_template_items` VALUES (1,3,3);
INSERT INTO `playlist_template_items` VALUES (1,6,3);
INSERT INTO `playlist_template_items` VALUES (1,7,10);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `playlist_templates` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `hours_back` int NOT NULL DEFAULT '24',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `name` (`name`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `playlist_templates` VALUES (1,'Örnek: 10 gündem + 3 spor + 3 dünya',24,'2026-12-25 09:44:02','2026-12-25 09:44:27');
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_kayan_yazi` (
  `rec_id` int NOT NULL AUTO_INCREMENT,
  `parent_id` int NOT NULL DEFAULT '0',
  `dir_id` int NOT NULL DEFAULT '0',
  `kayan_yazi_group_id` int unsigned NOT NULL,
  `title` text CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `order` int NOT NULL,
  `onay` tinyint(1) NOT NULL,
  `kayan_yazi_date` datetime NOT NULL,
  `kayan_yazi_expire_date` datetime DEFAULT NULL,
  `updated` tinyint NOT NULL DEFAULT '1',
  `status` tinyint NOT NULL DEFAULT '1',
  PRIMARY KEY (`rec_id`),
  KEY `order` (`order`),
  KEY `onay` (`onay`),
  KEY `kayan_yazi_date` (`kayan_yazi_date`),
  KEY `dir_id` (`dir_id`),
  KEY `updated` (`updated`),
  KEY `kayan_yazi_expire_date` (`kayan_yazi_expire_date`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_kayan_yazi` VALUES (1,0,0,7,'Test genel haberi 1',1501,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (2,0,0,7,'Test genel haberi 2',1502,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (3,0,0,7,'Test genel haberi 3',1503,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (4,0,0,7,'Test genel haberi 4',1504,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (5,0,0,7,'Test genel haberi 5',1505,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (6,0,0,7,'Test genel haberi 6',1506,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (7,0,0,7,'Test genel haberi 7',1507,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (8,0,0,7,'Test genel haberi 8',1508,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (9,0,0,7,'Test genel haberi 9',1509,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (10,0,0,7,'Test genel haberi 10',1510,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (11,0,0,3,'Test spor haberi 1',4001,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (12,0,0,3,'Test spor haberi 2',4002,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (13,0,0,3,'Test spor haberi 3',4003,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (14,0,0,6,'Test dünya haberi 1',3001,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (15,0,0,6,'Test dünya haberi 2',3002,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (16,0,0,6,'Test dünya haberi 3',3003,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (17,0,0,7,'Test gündem haberi 1',1001,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (18,0,0,7,'Test gündem haberi 2',1002,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (19,0,0,7,'Test gündem haberi 3',1003,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (20,0,0,2,'Test ekonomi haberi 1',2001,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (21,0,0,2,'Test ekonomi haberi 2',2002,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (22,0,0,2,'Test ekonomi haberi 3',2003,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (23,0,0,4,'Test havayolu haberi 1',5001,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (24,0,0,4,'Test havayolu haberi 2',5002,1,'2026-12-25 09:44:02',NULL,1,1);
INSERT INTO `tbl_kayan_yazi` VALUES (25,0,0,4,'Test havayolu haberi 3',5003,1,'2026-12-25 09:44:02',NULL,1,1);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_kayan_yazi_group` (
  `kyg_id` int NOT NULL AUTO_INCREMENT,
  `kyg_name` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `kyg_name_tr` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `kyg_gecis_sec` int unsigned NOT NULL DEFAULT '0',
  `kyg_header_color` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '0,0,0',
  `kyg_al` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `kyg_ver` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `kyg_status` int NOT NULL,
  PRIMARY KEY (`kyg_id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_kayan_yazi_group` VALUES (1,'HABER','HABER',3,'0.322,0,0','HABER TICKER AL','HABER TICKER VER',1);
INSERT INTO `tbl_kayan_yazi_group` VALUES (2,'EKONOMI','EKONOMİ',2,'0,0,0.282','EKONOMI TICKER AL','EKONOMI TICKER VER',1);
INSERT INTO `tbl_kayan_yazi_group` VALUES (3,'SPOR','SPOR',4,'0,0.282,0','SPOR TICKER AL','SPOR TICKER VER',1);
INSERT INTO `tbl_kayan_yazi_group` VALUES (4,'HAVA_YOL','HAVA YOL',0,'0,0,0','HAVA YOL TICKER AL','HAVA YOL TICKER VER',1);
INSERT INTO `tbl_kayan_yazi_group` VALUES (5,'BUGUN','BUGÜN',5,'0,0,0','BUGUN TICKER AL','BUGUN TICKER VER',1);
INSERT INTO `tbl_kayan_yazi_group` VALUES (6,'DUNYA','DÜNYA',1,'0.322,0,0','DUNYA TICKER AL','DUNYA TICKER VER',1);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_security` (
  `sec_id` int NOT NULL AUTO_INCREMENT,
  `sec_code` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_unicode_ci NOT NULL,
  `sec_code_source` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_unicode_ci NOT NULL DEFAULT '' COMMENT 'Optional security code source information to be used on subscription',
  `sec_code_reverse` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '',
  `sec_name` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `sec_long_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '',
  `num_decimals` tinyint unsigned NOT NULL DEFAULT '2' COMMENT 'Gösterimde tercih edilen virgülden sonraki ondalık adedi',
  `price_field` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT 'LAST_PRICE',
  `security_options` text CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci COMMENT 'JSON additional security options',
  `type` tinyint unsigned NOT NULL DEFAULT '1' COMMENT '1: Hisse, 2: Vob, 3: Cds, 4: Emtia, 5: Repo, 6: Tahvil, 7: Eurobond, 8: Endeks, 9: Kurlar/Pariteler',
  `data_source` tinyint unsigned NOT NULL DEFAULT '0' COMMENT '0: BB SAPI, 1: ForeksDB',
  `data_source_code` varchar(60) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '' COMMENT 'Source code for the alternative data source',
  `livedata_check_enabled` tinyint unsigned NOT NULL DEFAULT '1',
  `livedata_check_age` int NOT NULL DEFAULT '300',
  `last_price` decimal(18,4) NOT NULL DEFAULT '0.0000' COMMENT 'Son fiyat',
  `percent_change` decimal(18,6) NOT NULL DEFAULT '0.000000' COMMENT 'Son kapanışa göre yüzde değişimi',
  `price_change` decimal(18,4) NOT NULL DEFAULT '0.0000' COMMENT 'Son kapanışa göre fiyat değişimi',
  `extra_data` text CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci COMMENT 'JSON additional security data',
  `price_change_time` datetime(3) NOT NULL DEFAULT '0000-00-00 00:00:00.000',
  `is_enabled` tinyint unsigned NOT NULL DEFAULT '1',
  `last_update_time` datetime(3) NOT NULL DEFAULT '0000-00-00 00:00:00.000',
  PRIMARY KEY (`sec_id`),
  UNIQUE KEY `sec_code` (`sec_code`),
  KEY `sec_long_name` (`sec_long_name`),
  KEY `sec_name` (`sec_name`)
) ENGINE=InnoDB AUTO_INCREMENT=83502 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_security` VALUES (108,'EURTRY Curncy','','','EURO/TL','EURO/TL',4,'LAST_PRICE',NULL,1,0,'',1,300,55.2582,0.112000,0.0618,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (109,'USDTRY Curncy','','','DOLAR/TL','DOLAR/TL',4,'LAST_PRICE',NULL,1,0,'',1,300,51.6275,0.160800,0.0829,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (110,'XU100 Index','','','BIST 100','BIST 100',2,'LAST_PRICE',NULL,1,1,'',1,300,11075.1500,1.150000,125.7200,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (117,'CL1 Comdty','','','PETROL','ABD HAM PETROL',2,'LAST_PRICE',NULL,1,0,'',1,300,80.7000,-0.725800,-0.5900,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (120,'CO1 Comdty','','','BRENT','BRENT PETROL',2,'LAST_PRICE',NULL,1,0,'',1,300,90.1300,-0.573600,-0.5200,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (123,'EURUSD Curncy','','','EURO/DOLAR','EURO/DOLAR',4,'LAST_PRICE',NULL,1,0,'',1,300,1.0695,0.178000,0.0019,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (169,'XAU Curncy','','','ALTIN ONS','ALTIN ONS',2,'LAST_PRICE',NULL,1,0,'',1,300,3642.3800,0.473900,17.1800,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (22501,'GAU/TRY','','','Ons Altın Gram Altın','GRAM ALTIN',3,'LAST_PRICE',NULL,1,1,'',1,300,6046.7510,0.901207,54.0070,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (83373,'XU050 Index','','','BIST 50','BIST 50',2,'LAST_PRICE',NULL,1,1,'',1,300,10477.3100,1.160000,119.9600,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (83379,'XU030 Index','','','BIST 30','BIST 30',2,'LAST_PRICE',NULL,1,1,'',1,300,14051.7200,1.140000,158.9900,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
INSERT INTO `tbl_security` VALUES (83415,'XUSIN Index','','','BIST SINAİ','BIST SINAİ',2,'LAST_PRICE',NULL,1,0,'',1,300,12798.0700,0.980900,124.3200,NULL,'2026-12-25 09:44:02.935',1,'2026-12-25 09:44:02.935');
INSERT INTO `tbl_security` VALUES (83416,'XBANK Index','','','BIST BANKACILIK','BIST BANKACILIK',2,'LAST_PRICE',NULL,1,0,'',1,300,14829.1000,3.083700,443.6000,NULL,'2026-12-25 09:44:02.935',1,'2026-12-25 09:44:02.935');
INSERT INTO `tbl_security` VALUES (83501,'XAG Curncy','','','GÜMÜŞ','GÜMÜŞ (SPOT)',2,'LAST_PRICE',NULL,1,0,'',1,300,42.5510,1.877800,0.7843,NULL,'2026-12-25 09:44:02.930',1,'2026-12-25 09:44:02.930');
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_son_dakika` (
  `rec_id` int unsigned NOT NULL AUTO_INCREMENT,
  `type_code` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT 'SonDakikaKJ',
  `yazi1` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `yazi2` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `yazi3` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `rec_date` date NOT NULL,
  `rec_time` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `sira_no` int unsigned NOT NULL DEFAULT '0',
  `rec_status` tinyint(1) NOT NULL,
  `edit_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT ' ',
  `onay_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT ' ',
  `delete_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT ' ',
  `tweet_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '',
  `tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
  `yayin_status` tinyint NOT NULL DEFAULT '0',
  PRIMARY KEY (`rec_id`),
  KEY `rec_time` (`rec_time`),
  KEY `yayin_status` (`yayin_status`),
  KEY `IX_sondakika_order` (`rec_status`,`sira_no`,`rec_time`),
  KEY `rec_date` (`rec_date`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_son_dakika` VALUES (1,'SonDakikaKJ2021','SON DAKİKA ÜST SATIR','Alt satır test metni','0','2026-12-25','2026-12-25 09:44:02',1,1,' ',' ',' ','','0000-00-00 00:00:00',0);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_son_dakika_state` (
  `sd_type` varchar(48) COLLATE utf8mb4_turkish_ci NOT NULL,
  `sd_value1` text COLLATE utf8mb4_turkish_ci NOT NULL,
  `sd_value2` text COLLATE utf8mb4_turkish_ci,
  `status` tinyint NOT NULL DEFAULT '0',
  `is_debug` tinyint NOT NULL DEFAULT '1',
  `updated_at` timestamp(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`is_debug`,`sd_type`),
  CONSTRAINT `tbl_son_dakika_state_chk_1` CHECK ((`status` in (0,1)))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_son_dakika_state` VALUES ('AzSonraCanli','[\"TEST • AZ SONRA CANLI\"]','[\"ÖRNEK ALT SATIR\"]',0,1,'2026-12-25 09:44:03.098928');
INSERT INTO `tbl_son_dakika_state` VALUES ('AzSonraLogolu','[\"TEST • AZ SONRA LOGOLU\"]','[\"ÖRNEK ALT SATIR\"]',0,1,'2026-12-25 09:44:03.098928');
INSERT INTO `tbl_son_dakika_state` VALUES ('BirazdanTicker','[\"TEST • BİRAZDAN\"]',NULL,0,1,'2026-12-25 09:44:03.098928');
INSERT INTO `tbl_son_dakika_state` VALUES ('KJSonDakika','TEST • SON DAKİKA','ÖRNEK ALT SATIR',0,1,'2026-12-25 09:44:03.098928');
INSERT INTO `tbl_son_dakika_state` VALUES ('SonDakikaTicker','[\"TEST • SON DAKİKA\"]',NULL,0,1,'2026-12-25 09:44:03.098928');
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_sondakika_ticker` (
  `rec_id` int NOT NULL AUTO_INCREMENT,
  `parent_id` int NOT NULL DEFAULT '0',
  `dir_id` int NOT NULL DEFAULT '0',
  `title` text CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `order` int NOT NULL,
  `onay` tinyint(1) NOT NULL DEFAULT '0',
  `kayan_yazi_date` datetime NOT NULL,
  `updated` tinyint NOT NULL DEFAULT '1',
  `sdt_tweet_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '',
  `sdt_tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
  `status` tinyint NOT NULL DEFAULT '1',
  PRIMARY KEY (`rec_id`),
  KEY `order` (`order`),
  KEY `onay` (`onay`),
  KEY `kayan_yazi_date` (`kayan_yazi_date`),
  KEY `dir_id` (`dir_id`),
  KEY `updated` (`updated`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_sondakika_ticker` VALUES (1,0,0,'TEST SON DAKİKA TEK SATIR',1,0,'2026-12-25 09:44:02',1,'','0000-00-00 00:00:00',1);
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tbl_sondakika_ticker_birazdan` (
  `rec_id` int NOT NULL AUTO_INCREMENT,
  `parent_id` int NOT NULL DEFAULT '0',
  `dir_id` int NOT NULL DEFAULT '0',
  `title` text CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL,
  `order` int NOT NULL,
  `onay` tinyint(1) NOT NULL DEFAULT '0',
  `kayan_yazi_date` datetime NOT NULL,
  `updated` tinyint NOT NULL DEFAULT '1',
  `sdt_tweet_username` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_turkish_ci NOT NULL DEFAULT '',
  `sdt_tweet_daytime` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
  `status` tinyint NOT NULL DEFAULT '1',
  PRIMARY KEY (`rec_id`),
  KEY `order` (`order`),
  KEY `onay` (`onay`),
  KEY `kayan_yazi_date` (`kayan_yazi_date`),
  KEY `dir_id` (`dir_id`),
  KEY `updated` (`updated`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_turkish_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

INSERT INTO `tbl_sondakika_ticker_birazdan` VALUES (1,0,0,'Birazdan: Test Programı',1,0,'2026-12-25 09:44:02',1,'','0000-00-00 00:00:00',1);

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

