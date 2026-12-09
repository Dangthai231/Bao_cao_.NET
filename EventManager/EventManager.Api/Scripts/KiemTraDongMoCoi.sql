-- Kiểm tra dòng "mồ côi" (trỏ tới sự kiện / tài khoản không còn tồn tại) TRƯỚC KHI chạy
-- migration ThemKhoaNgoaiVaDuLieuMau. Chỉ đọc dữ liệu, không sửa gì.
-- Số > 0: migration sẽ dọn các dòng này (xóa hoặc chuyển người tạo sang Admin), xem README.
SELECT 'Tasks: EventId không tồn tại' AS KiemTra, COUNT(*) AS SoDong
FROM `Tasks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`)
UNION ALL
SELECT 'Participants: EventId không tồn tại', COUNT(*)
FROM `Participants` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`)
UNION ALL
SELECT 'EventFeedbacks: EventId/UserId không tồn tại', COUNT(*)
FROM `EventFeedbacks` WHERE `EventId` NOT IN (SELECT `Id` FROM `Events`) OR `UserId` NOT IN (SELECT `Id` FROM `Users`)
UNION ALL
SELECT 'Events: CreatedById không tồn tại', COUNT(*)
FROM `Events` WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`)
UNION ALL
SELECT 'Notifications: CreatedById không tồn tại', COUNT(*)
FROM `Notifications` WHERE `CreatedById` NOT IN (SELECT `Id` FROM `Users`);
