START TRANSACTION;
DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    ALTER TABLE `Plans` ADD `CreatedById` int NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    ALTER TABLE `Documents` ADD `ContentType` longtext CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    ALTER TABLE `Documents` ADD `FileData` longblob NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    UPDATE `Documents` SET `ContentType` = NULL, `FileData` = NULL
    WHERE `Id` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    CREATE INDEX `IX_Plans_CreatedById` ON `Plans` (`CreatedById`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    ALTER TABLE `Plans` ADD CONSTRAINT `FK_Plans_Users_CreatedById` FOREIGN KEY (`CreatedById`) REFERENCES `Users` (`Id`) ON DELETE SET NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201025947_PlanCreatorAndDocumentFile') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261201025947_PlanCreatorAndDocumentFile', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    UPDATE Notifications SET NotificationCode = NULL WHERE NotificationCode IS NOT NULL AND TRIM(NotificationCode) = '';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    UPDATE Notifications SET NotificationCode = CONCAT(LEFT(NotificationCode, 40), '-', Id) WHERE CHAR_LENGTH(NotificationCode) > 50;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    UPDATE Notifications n
    JOIN (SELECT NotificationCode AS Code, MIN(Id) AS KeepId FROM Notifications
          WHERE NotificationCode IS NOT NULL GROUP BY NotificationCode HAVING COUNT(*) > 1) d
      ON n.NotificationCode = d.Code AND n.Id <> d.KeepId
    SET n.NotificationCode = CONCAT(LEFT(n.NotificationCode, 38), '-', n.Id);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    ALTER TABLE `Notifications` MODIFY COLUMN `NotificationCode` varchar(50) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    CREATE UNIQUE INDEX `IX_Notifications_NotificationCode` ON `Notifications` (`NotificationCode`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201162915_UniqueNotificationCode') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261201162915_UniqueNotificationCode', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Tasks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Participants` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `EventFeedbacks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`) OR `UserId` NOT IN (SELECT `Id` FROM `Users`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` SET `CreatedById` = (SELECT MIN(`Id`) FROM `Users` WHERE `Role` = 'Admin') WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Notifications` SET `CreatedById` = (SELECT MIN(`Id`) FROM `Users` WHERE `Role` = 'Admin') WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Tasks` WHERE (`Id` = 1 AND `Title` = 'Chuẩn bị tài liệu') OR (`Id` = 2 AND `Title` = 'Gửi thư mời');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Reports` WHERE `Id` IN (1, 2, 3) AND `Title` IN ('Báo cáo Q1', 'Báo cáo Q2', 'Báo cáo Q3');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Notifications` WHERE `Id` = 1 AND `Message` = 'Nhắc nhở sự kiện T10';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    DELETE FROM `Documents` WHERE `Id` = 1 AND `FileName` = 'chuong_trinh.pdf' AND `FileData` IS NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -270 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 1 AND e.`Title` = 'Hội thảo T1' AND e.`StartDate` = '2026-01-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -270 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 1 AND e.`Title` = 'Hội thảo T1' AND e.`StartDate` = '2026-01-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội thảo Kỹ năng mềm cho sinh viên', e.`StartDate` = CURDATE() + INTERVAL -270 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -270 DAY + INTERVAL 8 HOUR + INTERVAL 180 MINUTE WHERE e.`Id` = 1 AND e.`Title` = 'Hội thảo T1' AND e.`StartDate` = '2026-01-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -240 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 2 AND e.`Title` = 'Sự kiện T2' AND e.`StartDate` = '2026-02-10 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -240 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 2 AND e.`Title` = 'Sự kiện T2' AND e.`StartDate` = '2026-02-10 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Ngày hội Chào tân sinh viên', e.`StartDate` = CURDATE() + INTERVAL -240 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -240 DAY + INTERVAL 8 HOUR + INTERVAL 240 MINUTE WHERE e.`Id` = 2 AND e.`Title` = 'Sự kiện T2' AND e.`StartDate` = '2026-02-10 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -210 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 3 AND e.`Title` = 'Hội nghị T3' AND e.`StartDate` = '2026-03-20 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -210 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 3 AND e.`Title` = 'Hội nghị T3' AND e.`StartDate` = '2026-03-20 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội nghị Đại biểu Liên Chi đoàn', e.`StartDate` = CURDATE() + INTERVAL -210 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -210 DAY + INTERVAL 8 HOUR + INTERVAL 180 MINUTE WHERE e.`Id` = 3 AND e.`Title` = 'Hội nghị T3' AND e.`StartDate` = '2026-03-20 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -180 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 4 AND e.`Title` = 'Workshop T4' AND e.`StartDate` = '2026-04-05 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -180 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 4 AND e.`Title` = 'Workshop T4' AND e.`StartDate` = '2026-04-05 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Workshop Thiết kế giao diện', e.`StartDate` = CURDATE() + INTERVAL -180 DAY + INTERVAL 14 HOUR, e.`EndDate` = CURDATE() + INTERVAL -180 DAY + INTERVAL 14 HOUR + INTERVAL 180 MINUTE WHERE e.`Id` = 4 AND e.`Title` = 'Workshop T4' AND e.`StartDate` = '2026-04-05 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -150 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 5 AND e.`Title` = 'Triển lãm T5' AND e.`StartDate` = '2026-05-18 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -150 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 5 AND e.`Title` = 'Triển lãm T5' AND e.`StartDate` = '2026-05-18 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Triển lãm Sản phẩm sáng tạo CNTT', e.`StartDate` = CURDATE() + INTERVAL -150 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -150 DAY + INTERVAL 8 HOUR + INTERVAL 480 MINUTE WHERE e.`Id` = 5 AND e.`Title` = 'Triển lãm T5' AND e.`StartDate` = '2026-05-18 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -120 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 6 AND e.`Title` = 'Tập huấn T6' AND e.`StartDate` = '2026-06-22 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -120 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 6 AND e.`Title` = 'Tập huấn T6' AND e.`StartDate` = '2026-06-22 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Tập huấn Kỹ năng tình nguyện', e.`StartDate` = CURDATE() + INTERVAL -120 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -120 DAY + INTERVAL 8 HOUR + INTERVAL 240 MINUTE WHERE e.`Id` = 6 AND e.`Title` = 'Tập huấn T6' AND e.`StartDate` = '2026-06-22 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -90 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 7 AND e.`Title` = 'Hội thi T7' AND e.`StartDate` = '2026-07-12 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -90 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 7 AND e.`Title` = 'Hội thi T7' AND e.`StartDate` = '2026-07-12 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội thi Lập trình sinh viên', e.`StartDate` = CURDATE() + INTERVAL -90 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -90 DAY + INTERVAL 8 HOUR + INTERVAL 300 MINUTE WHERE e.`Id` = 7 AND e.`Title` = 'Hội thi T7' AND e.`StartDate` = '2026-07-12 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -60 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 8 AND e.`Title` = 'Giao lưu T8' AND e.`StartDate` = '2026-08-08 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -60 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 8 AND e.`Title` = 'Giao lưu T8' AND e.`StartDate` = '2026-08-08 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Giao lưu Cựu sinh viên CNTT', e.`StartDate` = CURDATE() + INTERVAL -60 DAY + INTERVAL 14 HOUR, e.`EndDate` = CURDATE() + INTERVAL -60 DAY + INTERVAL 14 HOUR + INTERVAL 180 MINUTE WHERE e.`Id` = 8 AND e.`Title` = 'Giao lưu T8' AND e.`StartDate` = '2026-08-08 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -30 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 9 AND e.`Title` = 'Hội thảo T9' AND e.`StartDate` = '2026-09-25 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -30 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 9 AND e.`Title` = 'Hội thảo T9' AND e.`StartDate` = '2026-09-25 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội thảo An toàn thông tin', e.`StartDate` = CURDATE() + INTERVAL -30 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -30 DAY + INTERVAL 8 HOUR + INTERVAL 180 MINUTE WHERE e.`Id` = 9 AND e.`Title` = 'Hội thảo T9' AND e.`StartDate` = '2026-09-25 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -10 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 13 AND e.`Title` = 'Hội thảo AI & Chuyển đổi số' AND e.`StartDate` = '2026-11-20 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -10 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 13 AND e.`Title` = 'Hội thảo AI & Chuyển đổi số' AND e.`StartDate` = '2026-11-20 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội thảo AI & Chuyển đổi số', e.`StartDate` = CURDATE() + INTERVAL -10 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -10 DAY + INTERVAL 8 HOUR + INTERVAL 210 MINUTE WHERE e.`Id` = 13 AND e.`Title` = 'Hội thảo AI & Chuyển đổi số' AND e.`StartDate` = '2026-11-20 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -7 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 10 AND e.`Title` = 'Sự kiện T10' AND e.`StartDate` = '2026-10-01 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -7 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 10 AND e.`Title` = 'Sự kiện T10' AND e.`StartDate` = '2026-10-01 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Chiến dịch Sinh viên 5 tốt', e.`StartDate` = CURDATE() + INTERVAL -7 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -7 DAY + INTERVAL 8 HOUR + INTERVAL 20160 MINUTE WHERE e.`Id` = 10 AND e.`Title` = 'Sự kiện T10' AND e.`StartDate` = '2026-10-01 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -3 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 11 AND e.`Title` = 'Sự kiện T10b' AND e.`StartDate` = '2026-10-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -3 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 11 AND e.`Title` = 'Sự kiện T10b' AND e.`StartDate` = '2026-10-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Cuộc thi Ảnh đẹp đoàn viên', e.`StartDate` = CURDATE() + INTERVAL -3 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL -3 DAY + INTERVAL 8 HOUR + INTERVAL 10080 MINUTE WHERE e.`Id` = 11 AND e.`Title` = 'Sự kiện T10b' AND e.`StartDate` = '2026-10-15 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -1 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 12 AND e.`Title` = 'Sự kiện T10c' AND e.`StartDate` = '2026-10-16 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL -1 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 12 AND e.`Title` = 'Sự kiện T10c' AND e.`StartDate` = '2026-10-16 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Tuần lễ Hiến máu tình nguyện', e.`StartDate` = CURDATE() + INTERVAL -1 DAY + INTERVAL 7 HOUR, e.`EndDate` = CURDATE() + INTERVAL -1 DAY + INTERVAL 7 HOUR + INTERVAL 7200 MINUTE WHERE e.`Id` = 12 AND e.`Title` = 'Sự kiện T10c' AND e.`StartDate` = '2026-10-16 00:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 3 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Cuộc thi Lập trình Sinh viên EPU 2026' AND e.`StartDate` = '2026-12-02 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 3 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Cuộc thi Lập trình Sinh viên EPU 2026' AND e.`StartDate` = '2026-12-02 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Cuộc thi Lập trình Sinh viên EPU', e.`StartDate` = CURDATE() + INTERVAL 3 DAY + INTERVAL 8 HOUR, e.`EndDate` = CURDATE() + INTERVAL 3 DAY + INTERVAL 8 HOUR + INTERVAL 540 MINUTE WHERE e.`Title` = 'Cuộc thi Lập trình Sinh viên EPU 2026' AND e.`StartDate` = '2026-12-02 08:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 7 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Hội thảo Kỹ năng phỏng vấn IT' AND e.`StartDate` = '2026-12-10 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 7 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Hội thảo Kỹ năng phỏng vấn IT' AND e.`StartDate` = '2026-12-10 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Hội thảo Kỹ năng phỏng vấn IT', e.`StartDate` = CURDATE() + INTERVAL 7 DAY + INTERVAL 14 HOUR, e.`EndDate` = CURDATE() + INTERVAL 7 DAY + INTERVAL 14 HOUR + INTERVAL 150 MINUTE WHERE e.`Title` = 'Hội thảo Kỹ năng phỏng vấn IT' AND e.`StartDate` = '2026-12-10 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 10 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 14 AND e.`Title` = 'Giải bóng đá Liên Chi đoàn CNTT' AND e.`StartDate` = '2026-12-05 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 10 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 14 AND e.`Title` = 'Giải bóng đá Liên Chi đoàn CNTT' AND e.`StartDate` = '2026-12-05 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Giải bóng đá Liên Chi đoàn CNTT', e.`StartDate` = CURDATE() + INTERVAL 10 DAY + INTERVAL 14 HOUR, e.`EndDate` = CURDATE() + INTERVAL 10 DAY + INTERVAL 14 HOUR + INTERVAL 10260 MINUTE WHERE e.`Id` = 14 AND e.`Title` = 'Giải bóng đá Liên Chi đoàn CNTT' AND e.`StartDate` = '2026-12-05 14:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 20 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 15 AND e.`Title` = 'Ngày hội Tình nguyện mùa đông' AND e.`StartDate` = '2026-12-20 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 20 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Id` = 15 AND e.`Title` = 'Ngày hội Tình nguyện mùa đông' AND e.`StartDate` = '2026-12-20 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Ngày hội Tình nguyện mùa đông', e.`StartDate` = CURDATE() + INTERVAL 20 DAY + INTERVAL 7 HOUR, e.`EndDate` = CURDATE() + INTERVAL 20 DAY + INTERVAL 7 HOUR + INTERVAL 600 MINUTE WHERE e.`Id` = 15 AND e.`Title` = 'Ngày hội Tình nguyện mùa đông' AND e.`StartDate` = '2026-12-20 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 22 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Đêm nhạc Chào năm mới 2027' AND e.`StartDate` = '2026-12-28 19:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 22 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Đêm nhạc Chào năm mới 2027' AND e.`StartDate` = '2026-12-28 19:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Đêm nhạc Chào năm mới', e.`StartDate` = CURDATE() + INTERVAL 22 DAY + INTERVAL 19 HOUR, e.`EndDate` = CURDATE() + INTERVAL 22 DAY + INTERVAL 19 HOUR + INTERVAL 180 MINUTE WHERE e.`Title` = 'Đêm nhạc Chào năm mới 2027' AND e.`StartDate` = '2026-12-28 19:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Participants` p JOIN `Events` e ON e.`Id` = p.`EventId` SET p.`RegisteredAt` = p.`RegisteredAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 40 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Chiến dịch Xuân tình nguyện 2027' AND e.`StartDate` = '2027-01-15 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `EventFeedbacks` f JOIN `Events` e ON e.`Id` = f.`EventId` SET f.`CreatedAt` = f.`CreatedAt` + INTERVAL DATEDIFF(CURDATE() + INTERVAL 40 DAY, DATE(e.`StartDate`)) DAY WHERE e.`Title` = 'Chiến dịch Xuân tình nguyện 2027' AND e.`StartDate` = '2027-01-15 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` e SET e.`Title` = 'Chiến dịch Xuân tình nguyện', e.`StartDate` = CURDATE() + INTERVAL 40 DAY + INTERVAL 7 HOUR, e.`EndDate` = CURDATE() + INTERVAL 40 DAY + INTERVAL 7 HOUR + INTERVAL 4920 MINUTE WHERE e.`Title` = 'Chiến dịch Xuân tình nguyện 2027' AND e.`StartDate` = '2027-01-15 07:00:00';

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` SET `Status` = 'Completed' WHERE `Id` = 13 AND `Title` = 'Hội thảo AI & Chuyển đổi số' AND `Status` = 'Ongoing' AND `EndDate` < NOW();

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Events` SET `ManagerId` = 2 WHERE `ManagerId` IS NULL AND `Title` IN ('Chiến dịch Sinh viên 5 tốt', 'Hội thảo AI & Chuyển đổi số', 'Giải bóng đá Liên Chi đoàn CNTT', 'Cuộc thi Lập trình Sinh viên EPU') AND EXISTS (SELECT 1 FROM `Users` WHERE `Id` = 2 AND `Username` = 'canbo01');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    INSERT INTO `Notifications` (`NotificationCode`, `Title`, `Content`, `Message`, `TargetAudience`, `SendDate`, `SentAt`, `Status`, `CreatedById`) SELECT CONCAT('MAU-', UUID()), 'Lịch họp BCH Liên Chi đoàn', 'Mời các đồng chí cán bộ dự họp BCH Liên Chi đoàn lúc 14h thứ Sáu tuần này tại văn phòng Khoa.', 'Mời các đồng chí cán bộ dự họp BCH Liên Chi đoàn lúc 14h thứ Sáu tuần này tại văn phòng Khoa.', 'Cán bộ', CURDATE() + INTERVAL -2 DAY + INTERVAL 9 HOUR, CURDATE() + INTERVAL -2 DAY + INTERVAL 9 HOUR, 'Đã đăng', u.`Id` FROM `Users` u WHERE u.`Id` = 1 AND u.`Role` = 'Admin' AND NOT EXISTS (SELECT 1 FROM `Notifications` WHERE `Title` = 'Lịch họp BCH Liên Chi đoàn');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    INSERT INTO `Notifications` (`NotificationCode`, `Title`, `Content`, `Message`, `TargetAudience`, `SendDate`, `SentAt`, `Status`, `CreatedById`) SELECT CONCAT('MAU-', UUID()), 'Mở đăng ký Giải bóng đá Liên Chi đoàn CNTT', 'Các bạn sinh viên đăng ký tham gia giải bóng đá trên phần mềm trước ngày thi đấu.', 'Các bạn sinh viên đăng ký tham gia giải bóng đá trên phần mềm trước ngày thi đấu.', 'Sinh viên', CURDATE() + INTERVAL -1 DAY + INTERVAL 9 HOUR, CURDATE() + INTERVAL -1 DAY + INTERVAL 9 HOUR, 'Đã đăng', u.`Id` FROM `Users` u WHERE u.`Id` = 1 AND u.`Role` = 'Admin' AND NOT EXISTS (SELECT 1 FROM `Notifications` WHERE `Title` = 'Mở đăng ký Giải bóng đá Liên Chi đoàn CNTT');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    UPDATE `Notifications` n LEFT JOIN `Notifications` d ON d.`NotificationCode` = CONCAT('TB', LPAD(n.`Id`, 3, '0')) SET n.`NotificationCode` = CONCAT('TB', LPAD(n.`Id`, 3, '0')) WHERE n.`NotificationCode` LIKE 'MAU-%' AND d.`Id` IS NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    INSERT INTO `Plans` (`PlanName`, `Objective`, `Description`, `StartDate`, `EndDate`, `Location`, `Budget`, `Status`, `CreatedById`) SELECT 'Ngày hội Việc làm CNTT', 'Kết nối sinh viên với doanh nghiệp', 'Mời 10 doanh nghiệp tham gia tuyển dụng và tư vấn nghề nghiệp cho sinh viên năm cuối.', CURDATE() + INTERVAL 30 DAY + INTERVAL 8 HOUR, CURDATE() + INTERVAL 30 DAY + INTERVAL 17 HOUR, 'Hội trường A - ĐH Điện lực', 5000000, 'Chờ duyệt', u.`Id` FROM `Users` u WHERE u.`Id` = 2 AND u.`Username` = 'canbo01' AND NOT EXISTS (SELECT 1 FROM `Plans` WHERE `PlanName` = 'Ngày hội Việc làm CNTT');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    CREATE INDEX `IX_Tasks_EventId` ON `Tasks` (`EventId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    CREATE INDEX `IX_Notifications_CreatedById` ON `Notifications` (`CreatedById`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    CREATE INDEX `IX_Events_CreatedById` ON `Events` (`CreatedById`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    CREATE INDEX `IX_EventFeedbacks_EventId` ON `EventFeedbacks` (`EventId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    CREATE INDEX `IX_EventFeedbacks_UserId` ON `EventFeedbacks` (`UserId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `EventFeedbacks` ADD CONSTRAINT `FK_EventFeedbacks_Events_EventId` FOREIGN KEY (`EventId`) REFERENCES `Events` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `EventFeedbacks` ADD CONSTRAINT `FK_EventFeedbacks_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `Events` ADD CONSTRAINT `FK_Events_Users_CreatedById` FOREIGN KEY (`CreatedById`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `Notifications` ADD CONSTRAINT `FK_Notifications_Users_CreatedById` FOREIGN KEY (`CreatedById`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `Participants` ADD CONSTRAINT `FK_Participants_Events_EventId` FOREIGN KEY (`EventId`) REFERENCES `Events` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    ALTER TABLE `Tasks` ADD CONSTRAINT `FK_Tasks_Events_EventId` FOREIGN KEY (`EventId`) REFERENCES `Events` (`Id`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206131950_ThemKhoaNgoaiVaDuLieuMau') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261206131950_ThemKhoaNgoaiVaDuLieuMau', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

