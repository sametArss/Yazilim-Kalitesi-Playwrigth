using System.Text.Json;
using KampusMagaza.Web.Models;

namespace KampusMagaza.Web.Services;

public static class ProductCatalog
{
    public static readonly List<Product> All = new()
    {
        new Product { Id = 1, Name = "Kablosuz Kulaklık", Category = "Elektronik", Price = 1250m, Description = "Gürültü engelleyici, 30 saat pil ömrü.", Icon = "🎧" },
        new Product { Id = 2, Name = "Mekanik Klavye", Category = "Elektronik", Price = 1850m, Description = "RGB aydınlatmalı, sessiz switch tasarım.", Icon = "⌨️" },
        new Product { Id = 3, Name = "Laptop Sırt Çantası", Category = "Aksesuar", Price = 750m, Description = "Su geçirmez, 15.6 inç uyumlu bölmeli.", Icon = "🎒" },
        new Product { Id = 4, Name = "Çelik Termos Bardak", Category = "Aksesuar", Price = 350m, Description = "12 saat sıcak/soğuk tutma özelliği.", Icon = "☕" },
        new Product { Id = 5, Name = "LED Masa Lambası", Category = "Elektronik", Price = 480m, Description = "3 kademeli ışık ayarı, USB şarjlı.", Icon = "💡" },
        new Product { Id = 6, Name = "Not Defteri Seti", Category = "Kırtasiye", Price = 180m, Description = "3'lü noktalı sert kapak defter seti.", Icon = "📓" },
    };

    public static Product? FindById(int id) => All.FirstOrDefault(p => p.Id == id);
}

public static class SessionCart
{
    private const string CartKey = "KAMPUS_CART";

    public static List<CartItem> GetCart(ISession session)
    {
        var json = session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    public static void SaveCart(ISession session, List<CartItem> items)
    {
        session.SetString(CartKey, JsonSerializer.Serialize(items));
    }

    public static void Clear(ISession session) => session.Remove(CartKey);
}
