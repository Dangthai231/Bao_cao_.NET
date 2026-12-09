-- Dành cho CSDL tạo từ NHÁNH CŨ (lịch sử có 20261124180000_AddAdmin, 20261124223000_AddAdminAccess).
-- Nhánh cũ đã thêm sẵn các cột / bảng của migration 20261128054928_IntegrateAdmin nhưng
-- KHÔNG có index và khóa ngoại, nên "dotnet ef database update" báo lỗi Duplicate column 'IsActive'.
-- Script này bổ sung phần còn thiếu của IntegrateAdmin rồi đánh dấu nó "đã chạy".
-- Sau đó chạy "dotnet ef database update" như bình thường. NHỚ SAO LƯU TRƯỚC.
-- Chạy lại lần 2 sẽ báo lỗi trùng index => chỉ chạy 1 lần, khi IntegrateAdmin chưa có trong lịch sử.

-- 1. Dọn dòng mồ côi (nếu có) trước khi tạo khóa ngoại
UPDATE `Events` SET `ManagerId` = NULL WHERE `ManagerId` IS NOT NULL AND `ManagerId` NOT IN (SELECT `Id` FROM `Users`);
UPDATE `Plans` SET `EventId` = NULL WHERE `EventId` IS NOT NULL AND `EventId` NOT IN (SELECT `Id` FROM `Events`);
DELETE FROM `AdminPermissions` WHERE `UserId` NOT IN (SELECT `Id` FROM `Users`);
DELETE FROM `ProfileChangeRequests` WHERE `UserId` NOT IN (SELECT `Id` FROM `Users`);

-- 2. Cột Permission phải có độ dài giới hạn mới tạo được index unique
ALTER TABLE `AdminPermissions` MODIFY `Permission` varchar(191) CHARACTER SET utf8mb4 NOT NULL;

-- 3. Index + khóa ngoại của IntegrateAdmin
CREATE INDEX `IX_Plans_EventId` ON `Plans` (`EventId`);
CREATE INDEX `IX_Events_ManagerId` ON `Events` (`ManagerId`);
CREATE UNIQUE INDEX `IX_AdminPermissions_UserId_Permission` ON `AdminPermissions` (`UserId`, `Permission`);
CREATE INDEX `IX_ProfileChangeRequests_UserId` ON `ProfileChangeRequests` (`UserId`);
ALTER TABLE `AdminPermissions` ADD CONSTRAINT `FK_AdminPermissions_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT;
ALTER TABLE `ProfileChangeRequests` ADD CONSTRAINT `FK_ProfileChangeRequests_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT;
ALTER TABLE `Events` ADD CONSTRAINT `FK_Events_Users_ManagerId` FOREIGN KEY (`ManagerId`) REFERENCES `Users` (`Id`) ON DELETE SET NULL;
ALTER TABLE `Plans` ADD CONSTRAINT `FK_Plans_Events_EventId` FOREIGN KEY (`EventId`) REFERENCES `Events` (`Id`) ON DELETE SET NULL;

-- 4. Đánh dấu IntegrateAdmin đã chạy
INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES ('20261128054928_IntegrateAdmin', '9.0.0');
