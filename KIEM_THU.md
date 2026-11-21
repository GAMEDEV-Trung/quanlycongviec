# Kiểm tra bản bàn giao

Ngày kiểm tra: 20/11/2026. Môi trường: Windows, .NET SDK 10.0.403, ASP.NET Core MVC, EF Core SQLite 10.0.15.

## Kết quả đã thực hiện

- Build solution bằng `dotnet build`: thành công, 0 lỗi và 0 cảnh báo biên dịch.
- Khởi chạy bằng `dotnet run` theo profile `QuanLyCongViec` tại cổng 5186.
- 19 tình huống kiểm tra HTTP đạt yêu cầu.
- Trình duyệt: đăng nhập, mở danh sách, mở form thêm, lưu tên và ghi chú tiếng Việt, hiển thị thông báo thành công.
- Dừng rồi khởi động lại website: công việc vừa thêm vẫn còn trong SQLite; phiên đăng nhập còn hiệu lực.

| STT | Tình huống HTTP | Kết quả |
| --- | --- | --- |
| 1 | Chưa đăng nhập thì chuyển về trang đăng nhập | Đạt |
| 2 | Sai mật khẩu thì báo lỗi, không đăng nhập | Đạt |
| 3 | Form POST thiếu antiforgery token bị từ chối | Đạt |
| 4 | Cả hai tài khoản mẫu đều đăng nhập được | Đạt |
| 5 | Tên chỉ gồm khoảng trắng bị từ chối | Đạt |
| 6 | Tên dài hơn 100 ký tự bị từ chối | Đạt |
| 7 | Ghi chú dài hơn 1.000 ký tự bị từ chối | Đạt |
| 8 | Hạn trong quá khứ bị từ chối khi thêm mới | Đạt |
| 9 | Ngày sai định dạng không gây lỗi máy chủ | Đạt |
| 10 | Thêm hợp lệ; bỏ khoảng trắng; không nhận chủ sở hữu hoặc trạng thái ban đầu do người gửi tự gán; mã hóa nội dung HTML khi hiển thị | Đạt |
| 11 | Tài khoản khác không đọc form, sửa, đổi trạng thái hoặc xóa được công việc không thuộc mình | Đạt |
| 12 | Tìm tên tiếng Việt không phân biệt chữ hoa, chữ thường | Đạt |
| 13 | Sửa tên, ghi chú và bỏ trống ngày | Đạt |
| 14 | Đánh dấu hoàn thành và lọc theo trạng thái | Đạt |
| 15 | Chuyển công việc đã hoàn thành về chưa hoàn thành | Đạt |
| 16 | Mã công việc không tồn tại trả về 404 | Đạt |
| 17 | Mở xác nhận chưa xóa dữ liệu; gửi form mới thực hiện xóa | Đạt |
| 18 | Tên đúng 100 ký tự, không ghi chú, không hạn được chấp nhận | Đạt |
| 19 | Đăng xuất xong không truy cập được danh sách | Đạt |

Các kết quả trên là kiểm tra kỹ thuật của bản bàn giao, không phải bằng chứng về quá trình thực tập hoặc thời gian làm việc cá nhân của sinh viên.

## Tự thực hành trong Visual Studio

1. Chạy website và đăng nhập bằng `letrung` / `Demo@123`.
2. Thêm công việc “Hoàn thiện báo cáo”, chọn hạn hôm nay hoặc ngày sau hôm nay.
3. Tìm công việc vừa tạo, sửa ghi chú, đánh dấu hoàn thành rồi chọn bộ lọc “Đã hoàn thành”.
4. Chuyển về chưa hoàn thành; mở trang xóa và bấm Hủy để kiểm tra công việc còn nguyên.
5. Đăng nhập tài khoản `sinhvien2` để kiểm tra danh sách riêng.
6. Dừng chương trình và chạy lại, đăng nhập tài khoản chính để kiểm tra dữ liệu vẫn còn.

Nếu dùng cho báo cáo, hãy ghi lại kết quả và chụp màn hình những bước bạn trực tiếp thực hiện.
