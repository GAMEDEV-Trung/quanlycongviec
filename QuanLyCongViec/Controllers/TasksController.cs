using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCongViec.Data;
using QuanLyCongViec.Models;

namespace QuanLyCongViec.Controllers;

[Authorize]
public class TasksController(AppDbContext db) : Controller
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static DateTime Today => DateTime.UtcNow.AddHours(7).Date;

    public async Task<IActionResult> Index(string? keyword, string status = "all")
    {
        var tasks = await db.Tasks.AsNoTracking()
            .Where(t => t.UserId == CurrentUserId)
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        if (!new[] { "all", "pending", "completed", "overdue" }.Contains(status))
            status = "all";

        var model = new TaskListViewModel
        {
            Keyword = keyword?.Trim(),
            Status = status,
            Total = tasks.Count,
            Pending = tasks.Count(t => !t.IsCompleted),
            Completed = tasks.Count(t => t.IsCompleted),
            Overdue = tasks.Count(t => !t.IsCompleted && t.DueDate < Today)
        };

        if (!string.IsNullOrWhiteSpace(model.Keyword))
            tasks = tasks.Where(t => t.Title.Contains(model.Keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        model.Tasks = status switch
        {
            "pending" => tasks.Where(t => !t.IsCompleted).ToList(),
            "completed" => tasks.Where(t => t.IsCompleted).ToList(),
            "overdue" => tasks.Where(t => !t.IsCompleted && t.DueDate < Today).ToList(),
            _ => tasks
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => View(new TaskFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskFormViewModel model)
    {
        if (model.DueDate?.Date < Today)
            ModelState.AddModelError(nameof(model.DueDate), "Hạn hoàn thành không được trước hôm nay.");

        if (!ModelState.IsValid)
            return View(model);

        var task = new WorkTask
        {
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            DueDate = model.DueDate?.Date,
            CreatedAt = DateTime.UtcNow.AddHours(7),
            IsCompleted = false,
            UserId = CurrentUserId
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm công việc mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await FindMyTask(id);
        if (task == null)
            return NotFound();

        return View(new TaskFormViewModel
        {
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskFormViewModel model)
    {
        var task = await FindMyTask(id);
        if (task == null)
            return NotFound();

        if (model.DueDate?.Date < Today && model.DueDate?.Date != task.DueDate?.Date)
            ModelState.AddModelError(nameof(model.DueDate), "Không được đổi hạn sang một ngày đã qua.");

        if (!ModelState.IsValid)
            return View(model);

        task.Title = model.Title.Trim();
        task.Description = model.Description?.Trim();
        task.DueDate = model.DueDate?.Date;
        task.IsCompleted = model.IsCompleted;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã lưu thay đổi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var task = await FindMyTask(id);
        if (task == null)
            return NotFound();

        task.IsCompleted = !task.IsCompleted;
        await db.SaveChangesAsync();
        TempData["Success"] = task.IsCompleted ? "Đã đánh dấu hoàn thành." : "Đã chuyển về chưa hoàn thành.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await FindMyTask(id);
        return task == null ? NotFound() : View(task);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await FindMyTask(id);
        if (task == null)
            return NotFound();

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa công việc.";
        return RedirectToAction(nameof(Index));
    }

    private Task<WorkTask?> FindMyTask(int id) =>
        db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
}
