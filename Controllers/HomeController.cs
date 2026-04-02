using Microsoft.AspNetCore.Mvc;
using OnlineDiary.Front.Models;

namespace OnlineDiary.Front.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("jwt")))
            return RedirectToAction("Login", "Account");

        var model = new DashboardViewModel
        {
            FullName = HttpContext.Session.GetString("fullName") ?? string.Empty,
            Role = HttpContext.Session.GetString("role") ?? string.Empty
        };

        return View(model);
    }
}
