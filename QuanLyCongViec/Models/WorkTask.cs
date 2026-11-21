using System.ComponentModel.DataAnnotations;

namespace QuanLyCongViec.Models;

public class WorkTask
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = "";

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
}
