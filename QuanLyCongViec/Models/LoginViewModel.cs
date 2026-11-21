using System.ComponentModel.DataAnnotations;

namespace QuanLyCongViec.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Bạn chưa nhập tên đăng nhập.")]
    [Display(Name = "Tên đăng nhập")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Bạn chưa nhập mật khẩu.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = "";
}
