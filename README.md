# Quản lý sự kiện

| Vai trò | Họ và tên |
| :--- | :--- |
| 👑 Nhóm trưởng | Trần Ngọc Anh |
| 👤 Thành viên | Đặng Hồng Thái |
| 👤 Thành viên | Vương Thanh Thúy |

## ⚙️ Cấu hình

Yêu cầu: .NET SDK 10, MySQL 8.

1. Trong `EventManager/EventManager.Api`, copy `appsettings.example.json` thành `appsettings.Local.json` (file này đã nằm trong `.gitignore`, không đưa lên Git) và điền:
   - `ConnectionStrings:DefaultConnection`: chuỗi kết nối MySQL, ví dụ `Server=localhost;Database=event_management_db;Uid=root;Pwd=MAT_KHAU`
   - `Jwt:Key`: chuỗi bí mật tối thiểu 32 ký tự
2. Địa chỉ API mà giao diện gọi tới nằm ở `EventManager/EventManager.UI/appsettings.json` (`ApiBaseUrl`, mặc định `http://localhost:7112/`).

## 🗄️ Cập nhật CSDL (migration)

### Sau khi `git pull` nhánh `Nanh` — làm đúng thứ tự

Hiện có **17 migration**, mới nhất là `20261208120000_TinhGonChucNang`. Các thay đổi sau migration này (thông báo *Chưa đăng → Đăng → Gỡ*, xóa bản nháp; bỏ Báo cáo thống kê, Cán bộ đổi mật khẩu) **không đổi cấu trúc CSDL nên không có migration mới**.

1. **Sao lưu CSDL:** `mysqldump -u root -p event_management_db > saoluu.sql`
2. **Xem CSDL đang ở migration nào** (MySQL Workbench):
   ```sql
   SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId;
   ```
3. **Chọn đúng một cách:**

   | Tình trạng CSDL của bạn | Cách cập nhật |
   |---|---|
   | Máy có `dotnet-ef` (khuyên dùng, đúng với mọi trường hợp) | `dotnet ef database update` trong `EventManager/EventManager.Api` (cần `appsettings.Local.json`, xem phần Cấu hình) |
   | Không có `dotnet-ef`, lịch sử **đã có** `20261201025240_UnifyModuleData` | Chạy lần lượt trong Workbench: `Scripts/CapNhatCSDL_idempotent.sql` rồi `Scripts/TinhGonChucNang.sql` (chạy lại nhiều lần vẫn an toàn) |
   | Lịch sử có `20261124180000_AddAdmin` / `AddAdminAccess` nhưng **chưa có** `20261128054928_IntegrateAdmin` (CSDL từ nhánh cũ) | Chạy `Scripts/NoiCSDLNhanhCu.sql` **một lần**, sau đó `dotnet ef database update` |
   | CSDL mới tinh, hoặc **chưa có** `UnifyModuleData` | Bắt buộc dùng `dotnet ef database update` (script SQL không thay được) |

4. **Kiểm tra:** câu SQL ở bước 2 phải có `20261208120000_TinhGonChucNang` ở dòng cuối. Có thể còn vài dòng lạ của nhánh cũ (`AddAdmin`, `AddAdminAccess`) — không sao, EF bỏ qua.

Dữ liệu (sự kiện, tài khoản, thông báo...) **không đồng bộ qua Git**: mỗi máy giữ dữ liệu riêng, migration chỉ cập nhật cấu trúc và dữ liệu mẫu.

### Chi tiết

Sao lưu CSDL trước, rồi chạy trong thư mục `EventManager/EventManager.Api`:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet ef database update
```

- Migration chỉ thêm cột / bảng và chép dữ liệu từ bảng cũ (`tai_khoan`, `sinh_vien`, `su_kien`, `dang_ky_su_kien`, `cong_viec`) sang bảng chung; **không xóa bảng cũ**.
- Đăng ký trùng (cùng sinh viên + sự kiện) được gộp còn 1 dòng, các dòng bị gộp được sao lưu sang bảng `Participants_TrungLap`.
- Sự kiện cũ được ghép theo **tên sự kiện**: hai sự kiện cũ trùng tên sẽ gộp thành một.
- Nếu migration lỗi giữa chừng, sửa nguyên nhân rồi chạy lại lệnh trên.

### Migration `ThemKhoaNgoaiVaDuLieuMau` (khóa ngoại + dữ liệu mẫu)

1. **Kiểm tra dòng mồ côi trước** (chỉ đọc, không sửa gì): chạy `EventManager.Api/Scripts/KiemTraDongMoCoi.sql` trên CSDL. Số > 0 nghĩa là có dòng trỏ tới sự kiện / tài khoản không còn tồn tại; migration sẽ tự dọn:
   - đăng ký, công việc, đánh giá của sự kiện đã bị xóa → **xóa**;
   - sự kiện, thông báo có người tạo đã bị xóa → chuyển người tạo sang Admin đầu tiên.
2. Migration thêm khóa ngoại (xóa sự kiện / tài khoản khi còn dữ liệu tham chiếu sẽ bị chặn):
   `Events.CreatedById`, `Tasks.EventId`, `Participants.EventId`, `Notifications.CreatedById`, `EventFeedbacks.EventId`, `EventFeedbacks.UserId`.
3. Dữ liệu mẫu (ngày tính theo **ngày chạy migration**): đổi tên + dời ngày 19 sự kiện mẫu (có sự kiện đã qua, đang diễn ra, sắp diễn ra), giao 4 sự kiện cho `canbo01` phụ trách, thêm 2 thông báo Admin đã đăng và 1 kế hoạch chờ duyệt; xóa dữ liệu mẫu của chức năng đã ẩn (công việc, báo cáo). Chỉ sửa dòng mẫu **còn nguyên gốc**, dòng đã bị sửa thì giữ nguyên.
4. `Down()` chỉ gỡ khóa ngoại, không khôi phục dữ liệu đã dọn / đã đổi → nhớ sao lưu.

**Cách khác, không cần `dotnet-ef`:** chạy script `EventManager.Api/Scripts/CapNhatCSDL_idempotent.sql` (MySQL Workbench hoặc `mysql ... < CapNhatCSDL_idempotent.sql`). Script chạy lại nhiều lần vẫn an toàn (migration nào có rồi thì bỏ qua), nhưng **chỉ dùng cho CSDL đã có migration `20261201025240_UnifyModuleData`** (migration này dùng thủ tục tạm nên không đưa vào script được). Kiểm tra:

```sql
SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId;
```

CSDL mới hoặc cũ hơn thì dùng `dotnet ef database update` ở trên.

### Migration `TinhGonChucNang` (tinh gọn phạm vi báo cáo)

Xóa bảng `AdminPermissions` (phân quyền chi tiết), `ProfileChangeRequests` (duyệt sửa thông tin cá nhân), `EventFeedbacks` (Đánh giá — đã ẩn); thông báo mang trạng thái của bước duyệt cũ (Chờ duyệt / Nháp / Từ chối...) chuyển thành "Đã gỡ". Việc chuyển này chỉ chạy **một lần** khi áp migration, nên thông báo "Chưa đăng" tạo bằng phiên bản mới không bị ảnh hưởng. **Sao lưu trước khi chạy.**
Không có `dotnet-ef`: chạy `EventManager.Api/Scripts/TinhGonChucNang.sql` (gồm cả migration `ThemSoChoKeHoach`, chạy lại vẫn an toàn).

## ▶️ Chạy chương trình

Mở `EventManager/EventManager.Api.slnx`, đặt **Multiple startup projects** cho `EventManager.Api` (chạy trước) và `EventManager.UI`, hoặc chạy bằng lệnh trong thư mục `EventManager`:

```powershell
dotnet run --project .\EventManager.Api --launch-profile http
dotnet run --project .\EventManager.UI
```

Tài khoản mẫu: `admin / admin123`, `canbo01 / canbo123`, `hocsinh01 / hs123`. Tài khoản chép từ bảng cũ dùng mật khẩu mặc định theo vai trò (admin123 / canbo123 / hs123), nên đổi sau khi đăng nhập.
