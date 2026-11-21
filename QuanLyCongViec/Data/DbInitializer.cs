using Microsoft.AspNetCore.Identity;
using QuanLyCongViec.Models;

namespace QuanLyCongViec.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any())
            return;

        var hasher = new PasswordHasher<AppUser>();
        var trung = new AppUser { Username = "letrung", FullName = "Nguyễn Lê Trung" };
        var other = new AppUser { Username = "sinhvien2", FullName = "Sinh viên 2" };
        trung.PasswordHash = hasher.HashPassword(trung, "Demo@123");
        other.PasswordHash = hasher.HashPassword(other, "Demo@123");

        var today = DateTime.UtcNow.AddHours(7).Date;
        db.Users.AddRange(trung, other);
        db.Tasks.AddRange(
            new WorkTask
            {
                Title = "Đọc yêu cầu báo cáo cá nhân",
                Description = "Ghi lại các mục cần có trong báo cáo chuyên đề.",
                DueDate = today.AddDays(1),
                CreatedAt = today.AddDays(-2),
                IsCompleted = true,
                User = trung
            },
            new WorkTask
            {
                Title = "Viết phần phân tích yêu cầu",
                Description = "Mô tả chức năng thêm công việc và các điều kiện kiểm tra dữ liệu.",
                DueDate = today.AddDays(3),
                CreatedAt = today.AddDays(-1),
                User = trung
            },
            new WorkTask
            {
                Title = "Chuẩn bị nội dung thuyết trình",
                Description = "Chọn những ý chính từ báo cáo để đưa vào slide.",
                DueDate = today.AddDays(5),
                CreatedAt = today,
                User = trung
            },
            new WorkTask
            {
                Title = "Kiểm tra giao diện website",
                DueDate = today.AddDays(-1),
                CreatedAt = today.AddDays(-3),
                User = trung
            },
            new WorkTask
            {
                Title = "Ôn tập môn cơ sở dữ liệu",
                DueDate = today.AddDays(2),
                CreatedAt = today,
                User = other
            });
        db.SaveChanges();
    }
}
