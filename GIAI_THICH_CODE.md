# Ghi chú để đọc và trình bày mã nguồn

## Mục đích

Sổ công việc giúp người dùng ghi lại việc cần làm và theo dõi hạn hoàn thành. Phạm vi nhỏ để có thể giải thích được luồng xử lý từ giao diện đến cơ sở dữ liệu.

## MVC trong dự án

- **Model:** `AppUser` lưu tài khoản, `WorkTask` lưu công việc. Các ViewModel nhận dữ liệu từ form hoặc chuẩn bị dữ liệu cho trang danh sách.
- **View:** các file `.cshtml` trong `Views` tạo nội dung HTML; Tag Helper tạo liên kết, form và ô nhập.
- **Controller:** nhận yêu cầu từ trình duyệt, kiểm tra dữ liệu, gọi `AppDbContext`, sau đó trả về View hoặc chuyển hướng.

## Hai bảng dữ liệu

| Bảng | Trường chính |
| --- | --- |
| Users | Id, Username, FullName, PasswordHash |
| Tasks | Id, Title, Description, DueDate, IsCompleted, CreatedAt, UserId |

Một người dùng có nhiều công việc. `Tasks.UserId` là khóa ngoại tham chiếu `Users.Id`. Tên đăng nhập là duy nhất. Mật khẩu mẫu được băm bằng `PasswordHasher`, không lưu trực tiếp dưới dạng văn bản.

## Luồng thêm công việc

1. Người dùng bấm **Thêm công việc** → trình duyệt gọi `GET /Tasks/Create`.
2. Controller trả về View `Create.cshtml`, trong đó dùng lại phần nhập liệu `_TaskFields.cshtml`.
3. Bấm **Lưu công việc** → form gửi `POST /Tasks/Create`.
4. `TaskFormViewModel` kiểm tra tên và độ dài. Controller kiểm tra thêm điều kiện ngày.
5. Nếu có lỗi, trả lại form cùng dữ liệu đã nhập và thông báo lỗi.
6. Nếu hợp lệ, tạo `WorkTask`; lấy `UserId` từ thông tin đăng nhập, đặt trạng thái chưa hoàn thành.
7. `SaveChangesAsync()` ghi vào SQLite. Chuyển về danh sách và hiển thị thông báo.

## Các đường dẫn chính

| Yêu cầu | Chức năng |
| --- | --- |
| GET /Account/Login | Trang đăng nhập |
| POST /Account/Login | Kiểm tra tài khoản và tạo cookie |
| POST /Account/Logout | Đăng xuất |
| GET /Tasks/Index | Danh sách; nhận `keyword` và `status` từ query string |
| GET, POST /Tasks/Create | Mở form và lưu công việc mới |
| GET, POST /Tasks/Edit/{id} | Mở form và lưu thay đổi |
| POST /Tasks/ToggleStatus/{id} | Đảo trạng thái hoàn thành |
| GET /Tasks/Delete/{id} | Trang xác nhận xóa |
| POST /Tasks/Delete/{id} | Thực hiện xóa |

## Vì sao cần kiểm tra quyền?

`[Authorize]` yêu cầu đăng nhập trước khi vào `TasksController`. Hàm `FindMyTask` kiểm tra đồng thời mã công việc và mã người dùng đang đăng nhập. Vì vậy, đổi mã trên thanh địa chỉ không cho phép sửa công việc của tài khoản khác.

Các form thay đổi dữ liệu có mã chống giả mạo yêu cầu (antiforgery token). ViewModel không nhận `UserId` từ biểu mẫu. Razor mã hóa nội dung khi hiển thị để ghi chú không bị hiểu thành mã HTML thực thi.

## Những điểm có thể cải tiến

Khi số lượng công việc lớn, có thể thêm phân trang và chuyển toàn bộ việc tìm kiếm xuống cơ sở dữ liệu. Bản hiện tại lấy danh sách của một tài khoản rồi tìm tên bằng C# để hỗ trợ so khớp tiếng Việt không phân biệt chữ hoa, chữ thường.

Có thể bổ sung đăng ký tài khoản hoặc mức độ ưu tiên sau khi đã nắm được các chức năng hiện có.

## Đối chiếu với báo cáo SDLC

Đề tài và chức năng tạo công việc có thể dùng để minh họa phần yêu cầu, thiết kế, lập trình và kiểm thử. Nếu dùng bản báo cáo trước đã mô tả Node.js, cần đổi phần công nghệ thành **C# / ASP.NET Core MVC / EF Core / SQLite** và thay các API cũ bằng luồng form MVC nêu trên. Các minh chứng và kết quả thực hành cá nhân cần ghi theo việc bạn trực tiếp thực hiện.
