## 👥 Giới thiệu thành viên nhóm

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

Sao lưu CSDL trước, rồi chạy trong thư mục `EventManager/EventManager.Api`:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet ef database update
```

- Migration chỉ thêm cột / bảng và chép dữ liệu từ bảng cũ (`tai_khoan`, `sinh_vien`, `su_kien`, `dang_ky_su_kien`, `cong_viec`) sang bảng chung; **không xóa bảng cũ**.
- Đăng ký trùng (cùng sinh viên + sự kiện) được gộp còn 1 dòng, các dòng bị gộp được sao lưu sang bảng `Participants_TrungLap`.
- Sự kiện cũ được ghép theo **tên sự kiện**: hai sự kiện cũ trùng tên sẽ gộp thành một.
- Nếu migration lỗi giữa chừng, sửa nguyên nhân rồi chạy lại lệnh trên.

## ▶️ Chạy chương trình

Mở `EventManager/EventManager.Api.slnx`, đặt **Multiple startup projects** cho `EventManager.Api` (chạy trước) và `EventManager.UI`, hoặc chạy bằng lệnh trong thư mục `EventManager`:

```powershell
dotnet run --project .\EventManager.Api --launch-profile http
dotnet run --project .\EventManager.UI
```

Tài khoản mẫu: `admin / admin123`, `canbo01 / canbo123`, `hocsinh01 / hs123`. Tài khoản chép từ bảng cũ dùng mật khẩu mặc định theo vai trò (admin123 / canbo123 / hs123), nên đổi sau khi đăng nhập.
