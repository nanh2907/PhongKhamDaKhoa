# PhongKhamDaKhoa

Hệ thống quản lý phòng khám đa khoa — hỗ trợ đặt lịch khám, quản lý bác sĩ, chuyên khoa, khung giờ khám, thông báo và thống kê quản trị. Xây dựng trên **ASP.NET Core MVC** kết hợp **Web API**, sử dụng **Entity Framework Core** với **SQL Server**.

## Công nghệ sử dụng

- ASP.NET Core (MVC + Web API)
- Entity Framework Core (Code First + Migrations)
- SQL Server / LocalDB
- Swagger (API documentation)
- Session-based authentication

## Cấu trúc thư mục

```
PhongKhamDaKhoa/
├── API/              # Các endpoint Web API
├── Controllers/       # Controller cho phần MVC (giao diện web)
├── Data/              # ApplicationDbContext, DbInitializer (seed dữ liệu)
├── DTOs/              # Data Transfer Objects dùng cho API
├── Migrations/        # EF Core Migrations
├── Models/            # Các entity: TaiKhoan, BenhNhan, BacSi, LichHen, KhungGio,...
├── Services/          # Business logic: AppointmentService, DoctorService,...
├── Views/             # Razor Views cho MVC
├── wwwroot/           # Static files (css, js, images)
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

## Chức năng chính

- Đăng nhập/quản lý tài khoản theo vai trò: Bệnh nhân, Bác sĩ, Nhân sự
- Quản lý hồ sơ bệnh nhân, bác sĩ, chuyên khoa
- Quản lý khung giờ khám và đặt lịch hẹn
- Sinh thông báo khi lịch hẹn thay đổi trạng thái
- Thống kê & cấu hình hệ thống cho quản trị viên
- Web API riêng (có Swagger UI) phục vụ tích hợp/kiểm thử

## Yêu cầu môi trường

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- SQL Server hoặc SQL Server LocalDB
- Visual Studio 2022 / VS Code

## Hướng dẫn cài đặt & chạy

1. **Clone project**
```bash
   git clone https://github.com/nanh2907/PhongKhamDaKhoa.git
   cd PhongKhamDaKhoa
```

2. **Cấu hình chuỗi kết nối database**

   Mở file `appsettings.json` và sửa lại `ConnectionStrings:DefaultConnection` cho phù hợp với máy của bạn, ví dụ dùng LocalDB:
```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PhongKhamDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

3. **Khôi phục package**
```bash
   dotnet restore
```

4. **Tạo database bằng Migrations**
```bash
   dotnet ef database update
```
   > Nếu chưa cài EF Core CLI: `dotnet tool install --global dotnet-ef`

5. **Chạy project**
```bash
   dotnet run
```
   Ứng dụng sẽ tự động seed dữ liệu mẫu khi khởi động (xem `DbInitializer` trong `Program.cs`).

6. **Truy cập**
   - Giao diện web: `https://localhost:7005/`
   - Swagger UI (API): `https://localhost:7005/swagger`

   > Cổng thực tế có thể khác trên máy bạn — kiểm tra tại `Properties/launchSettings.json` (mục `applicationUrl`), hoặc để Visual Studio tự mở đúng port khi bấm Run.

## Lưu ý

- File `bin/`, `obj/`, `.vs/` đã được loại bỏ khỏi repo (xem `.gitignore`), sẽ tự sinh lại khi build.
- Database không được đính kèm trong repo — dữ liệu mẫu được seed tự động qua `DbInitializer` khi chạy lần đầu.

## Đóng góp

Pull request và issue report đều được hoan nghênh.

## License

MIT (hoặc điều chỉnh theo yêu cầu của bạn).