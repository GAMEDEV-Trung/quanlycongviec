using System.ComponentModel.DataAnnotations;

namespace QuanLyCongViec.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = "";

    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public List<WorkTask> Tasks { get; set; } = [];
}
