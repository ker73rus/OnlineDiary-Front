using Microsoft.AspNetCore.Mvc;
using OnlineDiary.Front.Services;

namespace OnlineDiary.Front.Controllers;

public class HomeworkController(ApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("jwt")))
            return RedirectToAction("Login", "Account");

        var items = await apiClient.GetHomeworkAsync();
        return View(items);
    }
}
