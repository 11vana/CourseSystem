using CourseSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CourseSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        string? userName = Request.Cookies["UserName"];
        ViewBag.UserName = userName;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveName(string userName)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(1)
        };

        Response.Cookies.Append("UserName", userName, options);

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}