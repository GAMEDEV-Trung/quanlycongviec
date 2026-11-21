namespace QuanLyCongViec.Models;

public class TaskListViewModel
{
    public List<WorkTask> Tasks { get; set; } = [];
    public string? Keyword { get; set; }
    public string Status { get; set; } = "all";
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Completed { get; set; }
    public int Overdue { get; set; }
}
