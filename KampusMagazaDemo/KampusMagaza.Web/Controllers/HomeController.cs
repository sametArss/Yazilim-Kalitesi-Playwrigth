using Microsoft.AspNetCore.Mvc;
using KampusMagaza.Web.Services;

namespace KampusMagaza.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string? search, string? category)
    {
        var products = ProductCatalog.All.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category) && category != "Tümü")
        {
            products = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(p =>
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search ?? "";
        ViewBag.Category = string.IsNullOrWhiteSpace(category) ? "Tümü" : category;
        ViewBag.Categories = new[] { "Tümü", "Elektronik", "Aksesuar", "Kırtasiye" };
        ViewBag.CartCount = SessionCart.GetCart(HttpContext.Session).Sum(x => x.Quantity);
        ViewBag.UserName = HttpContext.Session.GetString("USER_NAME");

        return View(products.ToList());
    }
}
