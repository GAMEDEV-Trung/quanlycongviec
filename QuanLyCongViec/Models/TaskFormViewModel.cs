using System.ComponentModel.DataAnnotations;

namespace QuanLyCongViec.Models;

public class TaskFormViewModel
{
    [Required(ErrorMessage = "Bạn chưa nhập tên công việc.")]
    [StringLength(100, ErrorMessage = "Tên công việc tối đa 100 ký tự.")]
    [Display(Name = "Tên công việc")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1.000 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hạn hoàn thành")]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Đã hoàn thành")]
    public bool IsCompleted { get; set; }
}
