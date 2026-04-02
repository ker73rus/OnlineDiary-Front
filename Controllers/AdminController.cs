using Microsoft.AspNetCore.Mvc;
using OnlineDiary.Front.Services;

namespace OnlineDiary.Front.Controllers;

public class AdminController(ApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("role") != "Admin")
            return RedirectToAction("Index", "Home");

        ViewBag.Users = await apiClient.GetUsersAsync();
        ViewBag.Subjects = await apiClient.GetSubjectsAsync();
        return View();
    }
}
