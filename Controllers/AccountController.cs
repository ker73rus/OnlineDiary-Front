using Microsoft.AspNetCore.Mvc;
using OnlineDiary.Front.Models;
using OnlineDiary.Front.Services;

namespace OnlineDiary.Front.Controllers;

public class AccountController(ApiClient apiClient) : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await apiClient.LoginAsync(model);
        if (result is null)
        {
            model.ErrorMessage = "Неверный логин или пароль.";
            return View(model);
        }

        HttpContext.Session.SetString("jwt", result.Token);
        HttpContext.Session.SetString("fullName", result.FullName);
        HttpContext.Session.SetString("role", result.Role);
        HttpContext.Session.SetString("email", result.Email);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
