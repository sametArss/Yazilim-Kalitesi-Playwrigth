using Microsoft.AspNetCore.Mvc;
using KampusMagaza.Web.Models;
using KampusMagaza.Web.Services;

namespace KampusMagaza.Web.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        ViewBag.CartCount = cart.Sum(x => x.Quantity);
        ViewBag.Total = cart.Sum(x => x.LineTotal);
        ViewBag.UserName = HttpContext.Session.GetString("USER_NAME");
        return View(cart);
    }

    [HttpPost]
    public IActionResult Add(int productId)
    {
        var product = ProductCatalog.FindById(productId);
        if (product != null)
        {
            var cart = SessionCart.GetCart(HttpContext.Session);
            var existing = cart.FirstOrDefault(x => x.ProductId == productId);
            if (existing != null)
                existing.Quantity++;
            else
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = 1
                });

            SessionCart.SaveCart(HttpContext.Session, cart);
            TempData["Success"] = $"{product.Name} sepete eklendi.";
        }
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int delta)
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            item.Quantity += delta;
            if (item.Quantity <= 0)
                cart.Remove(item);
            SessionCart.SaveCart(HttpContext.Session, cart);
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        cart.RemoveAll(x => x.ProductId == productId);
        SessionCart.SaveCart(HttpContext.Session, cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Checkout(string fullName, string address)
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        ViewBag.UserName = HttpContext.Session.GetString("USER_NAME");

        if (!cart.Any())
        {
            ViewBag.Error = "Sepetiniz boş, sipariş oluşturulamaz.";
            ViewBag.CartCount = 0;
            ViewBag.Total = 0m;
            return View("Index", cart);
        }

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(address))
        {
            ViewBag.Error = "Lütfen ad soyad ve teslimat adresi alanlarını doldurun!";
            ViewBag.FullName = fullName;
            ViewBag.Address = address;
            ViewBag.CartCount = cart.Sum(x => x.Quantity);
            ViewBag.Total = cart.Sum(x => x.LineTotal);
            return View("Index", cart);
        }

        var confirmation = new OrderConfirmation
        {
            OrderNumber = $"KM-2026-{Random.Shared.Next(1000, 9999)}",
            FullName = fullName.Trim(),
            Address = address.Trim(),
            TotalAmount = cart.Sum(x => x.LineTotal),
            ItemCount = cart.Sum(x => x.Quantity)
        };

        SessionCart.Clear(HttpContext.Session);
        ViewBag.CartCount = 0;
        return View("OrderSuccess", confirmation);
    }
}
