using Microsoft.AspNetCore.Mvc;
using KampusMagaza.Web.Services;

namespace KampusMagaza.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewBag.CartCount = SessionCart.GetCart(HttpContext.Session).Sum(x => x.Quantity);
        ViewBag.UserName = HttpContext.Session.GetString("USER_NAME");
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        if (string.Equals(email?.Trim(), "ogrenci@kampus.edu.tr", StringComparison.OrdinalIgnoreCase)
            && password == "123456")
        {
            HttpContext.Session.SetString("USER_NAME", "Samet");
            HttpContext.Session.SetString("USER_EMAIL", email!.Trim());
            TempData["Success"] = "Hoş geldiniz, başarıyla giriş yaptınız!";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "E-posta veya şifre hatalı!";
        ViewBag.Email = email;
        ViewBag.CartCount = SessionCart.GetCart(HttpContext.Session).Sum(x => x.Quantity);
        return View();
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("USER_NAME");
        HttpContext.Session.Remove("USER_EMAIL");
        TempData["Success"] = "Çıkış yapıldı.";
        return RedirectToAction("Index", "Home");
    }
}
