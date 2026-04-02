using Microsoft.AspNetCore.Mvc;
using OnlineDiary.Front.Services;

namespace OnlineDiary.Front.Controllers;

public class ScheduleController(ApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("jwt")))
            return RedirectToAction("Login", "Account");

        var schedule = await apiClient.GetScheduleAsync();
        return View(schedule);
    }
}
