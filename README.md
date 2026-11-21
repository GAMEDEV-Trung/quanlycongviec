# Sổ công việc cá nhân

Website ASP.NET Core MVC đơn giản phục vụ việc minh họa chuyên đề thực tế. Giao diện tiếng Việt, dùng bảng danh sách và các trang nhập liệu riêng, không cần cài Node.js.

## Chạy bằng Visual Studio Community

1. Giải nén toàn bộ file ZIP vào một thư mục, ví dụ `D:\BaiTap\QuanLyCongViec`.
2. Mở file **QuanLyCongViec.sln** bằng **Visual Studio Community 2026**.
3. Chờ Visual Studio khôi phục gói NuGet. Lần đầu có thể cần Internet.
4. Ở cạnh nút chạy, chọn **QuanLyCongViec**, sau đó nhấn **Ctrl + F5** hoặc **F5**.
5. Trình duyệt mở tại `http://localhost:5186`.

Máy cần có **.NET 10 SDK** và workload **ASP.NET and web development**. Có thể kiểm tra workload trong Visual Studio Installer → Modify. Bản này dùng .NET 10, không mở bằng Visual Studio 2022 chưa hỗ trợ phiên bản này.

Nếu chưa chọn được project chạy: nhấp chuột phải vào project `QuanLyCongViec` trong Solution Explorer → **Set as Startup Project**.

## Đăng nhập

| Tên đăng nhập | Mật khẩu | Mục đích |
| --- | --- | --- |
| letrung | Demo@123 | Tài khoản chính, có bốn công việc mẫu |
| sinhvien2 | Demo@123 | Kiểm tra hai tài khoản có danh sách riêng |

## Chức năng

- Đăng nhập và đăng xuất.
- Xem danh sách và số lượng công việc theo trạng thái.
- Thêm, sửa và xóa công việc sau khi xác nhận.
- Đánh dấu hoàn thành hoặc chuyển về chưa hoàn thành.
- Tìm theo tên, lọc theo trạng thái và công việc quá hạn.
- Lưu dữ liệu vào SQLite; tắt rồi mở lại vẫn còn dữ liệu.
- Mỗi tài khoản chỉ xem và thay đổi công việc của mình.

## Quy tắc nhập liệu

- Tên công việc bắt buộc, tối đa 100 ký tự; loại bỏ khoảng trắng ở đầu và cuối khi lưu.
- Ghi chú không bắt buộc, tối đa 1.000 ký tự.
- Hạn hoàn thành không bắt buộc. Khi thêm mới, không chọn ngày trước hôm nay.
- Khi sửa một việc đã quá hạn, có thể giữ nguyên hạn cũ; không đổi sang một ngày quá khứ khác.
- Công việc mới mặc định chưa hoàn thành. Ngày hiện tại tính theo giờ Việt Nam.

## Cấu trúc chính

| Thư mục / file | Nội dung |
| --- | --- |
| Controllers/AccountController.cs | Đăng nhập, tạo cookie và đăng xuất |
| Controllers/TasksController.cs | Danh sách, tìm kiếm, thêm, sửa, xóa và đổi trạng thái |
| Models | Hai lớp dữ liệu và các lớp nhận dữ liệu từ form |
| Data/AppDbContext.cs | Kết nối SQLite và quan hệ giữa người dùng với công việc |
| Data/DbInitializer.cs | Tạo cơ sở dữ liệu và dữ liệu mẫu lần đầu |
| Views | Các trang Razor hiển thị giao diện |
| wwwroot/css/site.css | Định dạng giao diện, không dùng thư viện giao diện ngoài |
| Program.cs | Đăng ký dịch vụ và cấu hình ứng dụng |

## Dữ liệu và cách chạy lại

Cơ sở dữ liệu tự tạo tại `QuanLyCongViec/App_Data/congviec.db`. Không cần tạo database trong SSMS hay chạy lệnh migration. Thư mục `App_Data/Keys` lưu khóa phục vụ cookie đăng nhập.

Muốn quay về dữ liệu mẫu: **dừng website**, xóa thư mục `App_Data` bên trong project rồi chạy lại. Việc này xóa toàn bộ công việc đã nhập và kết thúc các phiên đăng nhập cũ.

Nếu cổng 5186 đang được dùng, dừng phiên chạy cũ hoặc đổi `applicationUrl` trong `Properties/launchSettings.json` sang một cổng trống.

Ngoài Visual Studio, có thể chạy bằng terminal tại thư mục chứa solution:

```powershell
dotnet run --project .\QuanLyCongViec\QuanLyCongViec.csproj
```

Đọc thêm `GIAI_THICH_CODE.md` để chuẩn bị trình bày và `KIEM_THU.md` để thực hành kiểm tra chức năng.

## Phạm vi

Đây là bản minh họa chạy cục bộ, có hai tài khoản mẫu cố định. Chưa có đăng ký, quên mật khẩu, gửi email hoặc chia sẻ công việc. Dữ liệu mẫu không phải lịch sử làm việc thực tế của sinh viên.
