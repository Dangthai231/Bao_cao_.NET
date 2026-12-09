-- Áp 2 migration mới nhất khi không có dotnet-ef (chạy lại nhiều lần vẫn an toàn):
--   20261206142051_ThemSoChoKeHoach : thêm Plans.MaxParticipants
--   20261208120000_TinhGonChucNang  : xóa bảng AdminPermissions, ProfileChangeRequests, EventFeedbacks;
--                                     thông báo chưa đăng chuyển thành "Đã gỡ" (bỏ bước duyệt thông báo)
-- Nhớ sao lưu CSDL trước khi chạy.
SET NAMES utf8mb4;
DROP PROCEDURE IF EXISTS TinhGonScript;
DELIMITER //
CREATE PROCEDURE TinhGonScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261206142051_ThemSoChoKeHoach') THEN
        IF NOT EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Plans' AND COLUMN_NAME = 'MaxParticipants') THEN
            ALTER TABLE `Plans` ADD `MaxParticipants` int NOT NULL DEFAULT 0;
        END IF;
        INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ('20261206142051_ThemSoChoKeHoach', '9.0.0');
    END IF;

    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208120000_TinhGonChucNang') THEN
        DROP TABLE IF EXISTS `AdminPermissions`;
        DROP TABLE IF EXISTS `ProfileChangeRequests`;
        DROP TABLE IF EXISTS `EventFeedbacks`;
        UPDATE `Notifications` SET `Status` = 'Đã gỡ' WHERE `Status` IS NULL OR `Status` NOT IN ('Đã đăng', 'Đã gỡ');
        INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ('20261208120000_TinhGonChucNang', '9.0.0');
    END IF;
END //
DELIMITER ;
CALL TinhGonScript();
DROP PROCEDURE TinhGonScript;
