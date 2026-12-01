# Tiến độ hoàn thiện EventManager

## 1. Bảo mật — xong, đã test
- API Cán bộ: `[Authorize(Roles = CanBo,Admin)]`; API Sinh viên: `[Authorize(Roles = SinhVien)]` + chỉ thao tác dữ liệu của chính mình (so `userId` với JWT).
- `ActiveUserFilter`: tài khoản bị khóa bị chặn ngay ở mọi API; đăng nhập báo riêng "Tài khoản đã bị khóa".
- Chuẩn hóa vai trò khi đăng nhập: ADMIN/CAN_BO/HocSinh/HOC_SINH → Admin/CanBo/SinhVien. Sửa lỗi đăng ký sự kiện so vai trò "HocSinh".
- Bí mật (mật khẩu MySQL, JWT key) chuyển sang `appsettings.Local.json` (đã .gitignore, mẫu: `appsettings.example.json`). **Mật khẩu/key cũ đã lộ trên GitHub → nên đổi.**
- NuGetAudit bật ở 2 project; nâng MySqlConnector 2.6.2 và các gói phụ thuộc có lỗ hổng của UI → 0 lỗ hổng.
- UI: địa chỉ API đọc từ `EventManager.UI/appsettings.json`; báo lỗi mất kết nối; token hết hạn / bị khóa → quay về đăng nhập.

## 2. Database — xong, đã test trên bản sao và DB mới
- Migration `UnifyModuleData`: chép `tai_khoan`/`sinh_vien` → Users, `su_kien` → Events, `dang_ky_su_kien` → Participants; `cong_viec.su_kien_id` trỏ Events.Id, thêm `nhan_su_id` (FK Users). Không xóa bảng cũ. Unique (EventId, UserId), unique mã công việc.
- Tài khoản chuyển sang có mật khẩu mặc định theo vai trò: admin123 / canbo123 / hs123.
- Migration `PlanCreatorAndDocumentFile`: Plans.CreatedById, Documents.FileData (lưu file trong CSDL).
- **Chưa chạy trên DB thật** — chạy `dotnet ef database update` trong EventManager.Api.

## 3. Liên kết nghiệp vụ — xong, đã test (46/46 API)
- Cán bộ dùng chung Events/Users/Participants với Admin, Sinh viên (điểm danh ↔ SV thấy ngay; Admin thống kê đúng).
- Kế hoạch: Cán bộ gửi (`api/canbo/plans`) → Admin duyệt/từ chối → Cán bộ xem kết quả; duyệt = tạo sự kiện giao cho cán bộ đó.
- Admin phân công cán bộ → sự kiện hiện "(bạn phụ trách)" đầu danh sách của cán bộ.
- Công việc: phân công theo Id tài khoản, tiến độ ↔ trạng thái luôn khớp; Admin xem tiến độ theo Events.Id.
- Thông báo: Cán bộ chỉ đặt Nháp/Đã gửi/Đã hủy, không sửa/xóa khi Admin đã duyệt/đăng; Sinh viên xem thông báo "Đã đăng" (`api/sinhvien/notifications`).
- Tài liệu: tải lên lưu nội dung file, tải về thật; người tải lấy từ JWT.
- Dashboard Cán bộ: sửa PendingTasks, PublishedNotifications (chỉ "Đã đăng"), số SV chưa điểm danh lấy từ Participants.

## 4. Giao diện — xong
- Thêm trang "Kế hoạch sự kiện" (Cán bộ) và "Thông báo" (Sinh viên), cùng kiểu với Admin.
- Tài liệu: nhấp đúp để tải về. Đã chụp kiểm tra toàn bộ màn hình 3 phân hệ.

## 5. Tồn đọng
- Trang "Quản lý thông báo" của Cán bộ vẫn giao diện cũ (hoạt động tốt nên chưa thiết kế lại).
- Chức năng Đánh giá giữ ẩn khỏi menu Sinh viên theo yêu cầu; trang Báo cáo Admin vẫn có ô "Điểm đánh giá TB".
- Bảng cũ (su_kien, tai_khoan, sinh_vien, dang_ky_su_kien) vẫn giữ để bảo toàn dữ liệu, code không dùng nữa.
