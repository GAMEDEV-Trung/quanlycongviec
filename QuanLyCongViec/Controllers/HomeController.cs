using Microsoft.AspNetCore.Mvc;

namespace QuanLyCongViec.Controllers;

public class HomeController : Controller
{
    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
}
