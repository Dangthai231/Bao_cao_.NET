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
- Chức năng Đánh giá giữ ẩn khỏi menu Sinh viên theo yêu cầu; ô "Điểm đánh giá TB" trên Báo cáo Admin đã đổi thành "Tỉ lệ tham gia" (mục 6).
- Bảng cũ (su_kien, tai_khoan, sinh_vien, dang_ky_su_kien) vẫn giữ để bảo toàn dữ liệu, code không dùng nữa.

## 6. Rà soát tổng thể — nhánh `sua-loi-tong-the` (từ main a1f5029)
Lỗi đã xác nhận trên main và đã sửa:
- Công việc chưa gắn sự kiện (`SuKienId` null) lộ cho mọi Cán bộ → chỉ người được giao và Admin thấy; Cán bộ tạo/sửa công việc phải chọn sự kiện.
- Người được giao không thấy việc do Cán bộ khác giao → thấy được (`NhanSuId`).
- Tách quyền: người được giao chỉ cập nhật tiến độ/trạng thái và đánh dấu hoàn thành; sửa nội dung, phân công lại, xóa chỉ dành cho Cán bộ phụ trách sự kiện hoặc Admin (`AuthHelper.EditableTasks`).
- Trạng thái công việc lạ bị chuẩn hóa; tiến độ và trạng thái luôn khớp.
- Mã công việc (CVxxx) và mã thông báo (TBxxx) trùng khi tạo đồng thời → sinh mã dưới khóa `GET_LOCK` + thử lại; thêm unique index `NotificationCode` (migration `UniqueNotificationCode`, chỉ thêm index, không xóa dữ liệu). Admin và Cán bộ dùng chung một hàm sinh mã.
- Tài liệu: chỉ người tải lên hoặc Admin được xóa; kích thước file tính từ nội dung thật.
- Điểm danh: chặn khi sự kiện đã hủy hoặc chưa đến giờ (mở trước giờ bắt đầu 30 phút); áp dụng cho cả điểm danh lẻ, hàng loạt và API cũ.
- Kế hoạch: Cán bộ sửa/rút kế hoạch đúng lúc Admin đang duyệt có thể đưa kế hoạch đã duyệt về "Chờ duyệt" → cập nhật/xóa có điều kiện trạng thái trong một câu lệnh, trả 409 nếu Admin đã xử lý.
- Quyền chi tiết Cán bộ/Sinh viên Admin cấp nhưng không có tác dụng → `[Permission]` kiểm tra mỗi request (cấp/thu hồi có hiệu lực ngay); `GET api/auth/my-permissions`; UI khóa nút menu chức năng chưa được cấp. Không cho lưu danh sách quyền rỗng (rỗng = mặc định toàn quyền; muốn chặn hết thì khóa tài khoản).
- Bỏ so sánh mật khẩu chữ thường khi đăng nhập (đã kiểm tra: mọi tài khoản trên DB thật, bản sao và DB mới đều đã là BCrypt).
- `ApiService`: bỏ các `catch { }` rỗng ở API công việc, lỗi máy chủ/mất kết nối giờ hiện thông báo thay vì danh sách trống.
- Báo cáo Admin: ô "Điểm đánh giá TB" → "Tỉ lệ tham gia".
- `.gitignore`: thêm lại `.vscode/`, `.idea/`, `*.log`, `.postman/`, `TestResults/`.

Kiểm thử (API cổng 7113, DB `event_test` là bản sao DB thật; 1 Admin, 2 Cán bộ, 3 Sinh viên):
- Bộ kiểm thử mới 48/48 PASS (phạm vi công việc, tạo đồng thời 8 việc/8 thông báo, tài liệu, điểm danh, kế hoạch, phân quyền, báo cáo).
- Bộ cũ `api_test.py` 42/46: 3 ca điểm danh sự kiện năm 2027 nay bị chặn đúng quy tắc mới; 1 ca gọi `/publish` không còn trên main (duyệt = đăng).
- Bộ cũ `api_test2.py`: 3 ca về luồng "Sinh viên đổi hồ sơ chờ Admin duyệt" không có trên main (chỉ có trong stash cũ) nên dừng tại đó.
- Migration chạy được trên bản sao DB cũ và DB trống. Build Debug/Release: 0 lỗi.

Còn tồn đọng:
- Tài liệu chưa gắn sự kiện (cột `EventId` có nhưng UI tải lên chưa chọn sự kiện) nên Cán bộ vẫn xem/tải được mọi tài liệu; chỉ phần xóa đã giới hạn.
- Chưa có luồng Sinh viên đổi hồ sơ cần Admin duyệt.
- Chưa kiểm thử giao diện WinForms thủ công ở các độ phân giải/DPI; chưa xử lý giữ dữ liệu đang nhập khi chuyển trang.
- Chưa chạy migration lên DB thật (chỉ chạy trên `event_test` và DB trống).
