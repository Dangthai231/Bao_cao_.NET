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

## 7. Hoàn thiện phân quyền và đồng bộ — nhánh `hoan-thien-phan-quyen` (từ main 58ba259)
Lỗi đã xác nhận và đã sửa:
- Admin bị giới hạn quyền gọi được mọi API Cán bộ → `[Permission]` yêu cầu quyền Admin tương ứng ("Quản lý sự kiện"; báo cáo: "Báo cáo"; thông báo Cán bộ: "Quản lý thông báo"); Admin toàn quyền / Admin duy nhất không đổi.
- Người chỉ có quyền "Cập nhật tiến độ" không mở được trang Công việc (API danh sách sự kiện trả 403) → cho phép; API trả `CanEdit` từng việc; UI làm mờ Phân công/Xóa, hộp thoại chỉ cho sửa tiến độ/trạng thái, nút tạo công việc khóa (màu xám) khi thiếu quyền "Phân công nhiệm vụ".
- Quyền trên UI chỉ cập nhật lúc mở form → `PermissionGate` tự tải lại mỗi 20 giây, Admin cấp/thu hồi là menu đổi theo không cần đăng nhập lại.
- Tìm kiếm chung của Cán bộ hỏng hoàn toàn khi thiếu quyền một chức năng → từng nguồn lỗi riêng thì bỏ qua.
- Tài liệu: gắn `EventId` khi tải lên (ô "Gắn với": Tài liệu chung / sự kiện mình phụ trách), cột "Sự kiện"; tài liệu chung ai cũng xem/tải, tài liệu sự kiện chỉ người phụ trách, người tải lên và Admin; xóa vẫn chỉ người tải lên/Admin; thông báo lỗi tải lên/xóa lấy từ máy chủ.
- Trạng thái sự kiện lệch giữa 3 phân hệ (Admin/Cán bộ dùng trạng thái lưu "Ongoing", Sinh viên tính theo giờ) → dùng chung `SinhVienHelper.GetDisplayStatus`: lưới sự kiện Admin, ô "Sắp diễn ra", thống kê Cán bộ ("Sắp/đang diễn ra", "Đã kết thúc", "Đã hủy" cộng lại bằng tổng), dashboard Cán bộ.
- `GET_LOCK` không kiểm tra kết quả (hết 15 giây vẫn chạy tiếp không có khóa) → kiểm tra giá trị trả về, hết thời gian trả 503 "Hệ thống đang bận".
- Migration `UniqueNotificationCode` chuẩn hóa dữ liệu cũ trước khi tạo unique index (mã rỗng → NULL, mã trùng → thêm hậu tố "-Id", không xóa dòng nào); đã thử trên DB có mã trùng.
- Mất nội dung đang nhập khi chuyển trang → giữ lại trang Kế hoạch, Soạn thông báo (Cán bộ) và Thông tin cá nhân (Sinh viên).
- Nhãn mức ưu tiên bị cắt chữ khi DPI cao (độ rộng cố định 75px) → tính theo chữ thật.

Kiểm thử (API cổng 7113, DB `event_test`; 2 Admin, 2 Cán bộ, 8 Sinh viên):
- 4 bộ test API: 48/48, 20/20, 48/48, 41/41 PASS (bộ cũ đã sửa theo nghiệp vụ hiện tại: điểm danh phải đúng giờ, duyệt thông báo = đăng, Sinh viên cập nhật hồ sơ trực tiếp).
- WinForms chạy thật (máy DPI cao, cửa sổ 1366x768 và 1920x1080): Cán bộ chỉ có quyền "Cập nhật tiến độ" → menu Kế hoạch/Tài liệu/Báo cáo/Người tham gia bị khóa, trang Công việc mở được, icon Phân công/Xóa mờ; lưới sự kiện Admin hiện "Sắp diễn ra"; trang Sinh viên mở bình thường.
- Build Debug/Release: 0 lỗi.

Còn tồn đọng / chưa kiểm thử:
- Chưa kiểm thử GUI việc tự cập nhật quyền sau 20 giây và việc giữ nội dung khi chuyển trang (chỉ kiểm qua API / đọc code).
- Chưa thử thay đổi DPI hệ thống (100%/125%), chỉ chạy ở DPI hiện tại của máy.
- Cột "Trạng thái" công việc vẫn hơi hẹp ở 1366x768 ("Đang thực hiệ…").
- Chưa chạy migration lên DB thật.


## 8. Làm phẳng giao diện (nhóm 1 sau rà soát)

- Trang Người tham gia (`ucManageParticipants.cs`): bỏ khung bo góc, icon tròn ở ô số liệu, nút tự vẽ và pill trong lưới. Thay bằng viền 1px, chữ màu theo trạng thái, nút Flat chuẩn. Font dùng chung thay vì tạo mới mỗi lần vẽ. File giảm từ 1203 xuống 954 dòng.
- Trang Tài liệu (`ucQuanLyTaiLieu.cs`): bỏ hàm bo góc nút riêng.
- Bỏ `AdminHelper.ShowError` (chỉ chuyển tiếp), các chỗ gọi dùng thẳng `UiHelper.ShowError`.
- Không đổi nghiệp vụ, API hay Database. Build Debug/Release 0 lỗi. Đã chạy WinForms thật (Cán bộ, 1366x768): trang Người tham gia (có chọn sự kiện có sinh viên) và trang Tài liệu hiển thị đúng. Chưa bấm thử điểm danh/lưu trên GUI.

## 9. Thông báo, mật khẩu, giao sự kiện và lập kế hoạch — nhánh `sua-nghiep-vu-ke-hoach` (từ main 26def39)

- **Đăng thông báo:** khi bấm Đăng, Admin phải chọn đối tượng (Tất cả / Cán bộ phụ trách sự kiện / Sinh viên); không chọn sẵn mục nào. Hộp xác nhận ghi rõ đối tượng. API `PUT api/admin/notifications/{id}/publish` bắt buộc có `targetAudience` và lưu đối tượng lúc đăng. Form tạo thông báo cũng không còn chọn sẵn "Tất cả".
- **Mật khẩu:** bỏ nút "Đặt lại MK" và API `PUT api/admin/accounts/{id}/password` (Admin không đổi mật khẩu thay người khác). Thêm `PUT api/auth/password` để tự đổi mật khẩu (kiểm tra mật khẩu hiện tại, mật khẩu mới ít nhất 6 ký tự và khác mật khẩu cũ, lưu BCrypt). Admin và Cán bộ bấm vào tên mình ở góc trên để đổi; Sinh viên vẫn đổi trong trang Thông tin cá nhân. Bảng tài khoản không trả về mật khẩu.
- **Giao diện:** bỏ dòng "Hệ thống Quản lý Sự kiện • Phiên bản 1.0" ở màn hình đăng nhập. Bỏ cột "Theo dõi" ở danh sách sự kiện của Admin, cùng form `TheoDoiSuKienForm` không còn dùng. Các cột còn lại tự giãn theo chiều rộng.
- **Quy trình Admin tạo sự kiện → giao Cán bộ → Cán bộ lập kế hoạch → Admin duyệt:**
  - Khôi phục chức năng Admin tạo sự kiện (nút "+ Tạo sự kiện", `POST api/admin/events`), chức năng này đã bị bỏ ở commit 56557ab. Tạo sự kiện không tự tạo kế hoạch.
  - Kế hoạch mới bắt buộc chọn sự kiện được giao. API kiểm tra: đúng cán bộ được giao (sai thì 403), sự kiện chưa hủy và chưa kết thúc, mỗi sự kiện chỉ có một kế hoạch. Nếu Admin đổi người phụ trách thì người cũ không sửa được kế hoạch nữa.
  - Thêm `GET api/canbo/plans/events`: chỉ trả về sự kiện được giao cho người gọi. Duyệt kế hoạch đã gắn sự kiện thì không tạo thêm sự kiện.
- **Kinh phí:** ô kinh phí để trống, cán bộ phải tự nhập. Chỉ sửa được khi kế hoạch Chờ duyệt hoặc Từ chối. API từ chối kinh phí âm, lẻ hoặc trên 100 tỷ.
- **Database:** không đổi cấu trúc, không có migration hoặc SQL mới.
- **Kiểm thử:**
  - Build Debug/Release 0 lỗi.
  - API trên DB test `event_test`: 56/56 đạt. Gồm gọi trái quyền trực tiếp: Cán bộ không được giao, Admin, Sinh viên, chưa đăng nhập.
  - WinForms thật ở 1366x768: màn hình đăng nhập, Sự kiện, Tài khoản (Admin), Kế hoạch (Cán bộ), hộp chọn đối tượng, hộp đổi mật khẩu, form tạo sự kiện.
  - Chưa bấm tay qua toàn bộ luồng trên GUI.
- **Còn lại:** kế hoạch cũ chưa gắn sự kiện vẫn duyệt được theo cách cũ (tạo sự kiện mới) để không mất dữ liệu.
