using IdentityApp.Models;              // AppRole ve AppUser modelleri
using Microsoft.AspNetCore.Identity;   // RoleManager, UserManager, IdentityError
using Microsoft.AspNetCore.Mvc;        // Controller, IActionResult, View(), RedirectToAction()

namespace IdentityApp.Controllers
{
    // Rol yönetimi yapan controller
    // (Rol ekleme, listeleme, düzenleme)
    public class RolesController : Controller
    {
        // Rol işlemleri (oluşturma, güncelleme, listeleme)
        private readonly RoleManager<AppRole> _roleManager;

        // Rol içindeki kullanıcıları görmek için UserManager
        private readonly UserManager<AppUser> _userManager;

        // Constructor: DI ile RoleManager ve UserManager otomatik verilir
        public RolesController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager; // roleManager private alana atanır
            _userManager = userManager; // userManager private alana atanır
        }

        // ROL LİSTESİ (GET)
        public IActionResult Index()
        {
            // _roleManager.Roles -> IQueryable<AppRole>
            // View'e tüm rolleri gönderir
            return View(_roleManager.Roles);
        }

        // YENİ ROL OLUŞTURMA SAYFASI (GET)
        public IActionResult Create()
        {
            // Views/Roles/Create.cshtml açılır
            return View();
        }

        // YENİ ROL OLUŞTURMA FORMU (POST)
        [HttpPost]
        public async Task<IActionResult> Create(AppRole model)
        {
            // ModelState: Rol adı boş mu, kurallara uygun mu?
            if (ModelState.IsValid)
            {
                // Yeni rolü veritabanına ekle (AspNetRoles tablosu)
                var result = await _roleManager.CreateAsync(model);

                if (result.Succeeded)
                {
                    // Rol başarıyla eklendiyse liste sayfasına dön
                    return RedirectToAction("Index");
                }

                // Hata varsa (aynı isimli rol vb.) ekrana yazdır
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }

            // Hata varsa Create sayfasını tekrar aç
            return View(model);
        }

        // ROL DÜZENLEME SAYFASI (GET)
        public async Task<IActionResult> Edit(string id)
        {
            // Id ile rolü veritabanında bul
            var role = await _roleManager.FindByIdAsync(id);

            // Rol bulunduysa ve Name null değilse
            if (role != null && role.Name != null)
            {
                // Bu role sahip kullanıcıları çek
                // View'de "Bu rolde kimler var?" diye göstermek için
                ViewBag.Users = await _userManager.GetUsersInRoleAsync(role.Name);

                // Views/Roles/Edit.cshtml açılır
                return View(role);
            }

            // Rol bulunamazsa listeye dön
            return RedirectToAction("Index");
        }

        // ROL DÜZENLEME FORMU (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(AppRole model)
        {
            // ModelState: rol adı boş mu vb.
            if (ModelState.IsValid)
            {
                // Güncellenecek rolü DB'den bul
                var role = await _roleManager.FindByIdAsync(model.Id);

                if (role != null)
                {
                    // Rol adını güncelle
                    role.Name = model.Name;

                    // Veritabanında update işlemi
                    var result = await _roleManager.UpdateAsync(role);

                    if (result.Succeeded)
                    {
                        // Güncelleme başarılıysa listeye dön
                        return RedirectToAction("Index");
                    }

                    // Hata varsa Identity hatalarını ekrana yazdır
                    foreach (var err in result.Errors)
                    {
                        ModelState.AddModelError("", err.Description);
                    }

                    // Rol adı varsa tekrar kullanıcı listesini doldur
                    if (role.Name != null)
                        ViewBag.Users = await _userManager.GetUsersInRoleAsync(role.Name);
                }
            }

            // Hata varsa Edit sayfasını tekrar aç
            return View(model);
        }
    }
}
