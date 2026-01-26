using System.Diagnostics;            // Activity sınıfı için (request takip / hata ayıklama)
using Microsoft.AspNetCore.Mvc;      // Controller, IActionResult, View() gibi MVC yapıları
using IdentityApp.Models;            // ErrorViewModel bu namespace’te olduğu için

namespace IdentityApp.Controllers;   // Controller’ın bulunduğu namespace

public class HomeController : Controller
{
    // Logger: uygulama içinde log (bilgi, hata, uyarı) yazmak için kullanılır
    // Örn: _logger.LogInformation("Bir mesaj");
    private readonly ILogger<HomeController> _logger;

    // Constructor: Dependency Injection ile ILogger otomatik olarak verilir
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger; // Gelen logger nesnesini private alana atar
    }

    // Ana sayfa action'ı
    public IActionResult Index()
    {
        // Views/Home/Index.cshtml dosyasını açar
        return View();
    }

    // Privacy (Gizlilik) sayfası action'ı
    public IActionResult Privacy()
    {
        // Views/Home/Privacy.cshtml dosyasını açar
        return View();
    }

    // Hata sayfası için action
    // ResponseCache attribute'u bu sayfanın cache'lenmesini ENGELLER
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        // Error view'ine bir model gönderilir
        // RequestId:
        // - Eğer Activity varsa onun Id'si
        // - Yoksa HttpContext üzerinden otomatik üretilen TraceIdentifier
        return View(
            new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            }
        );
    }
}
