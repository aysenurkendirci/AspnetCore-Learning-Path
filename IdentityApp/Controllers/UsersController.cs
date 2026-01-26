using IdentityApp.Models;                 // AppUser, AppRole gibi modeller
using IdentityApp.ViewModels;             // EditViewModel
using Microsoft.AspNetCore.Authorization; // [Authorize] attribute'u
using Microsoft.AspNetCore.Identity;      // UserManager, RoleManager, IdentityError
using Microsoft.AspNetCore.Mvc;           // Controller, IActionResult, View(), RedirectToAction()
using Microsoft.EntityFrameworkCore;      // ToListAsync() gibi EF Core async extension'lar

namespace IdentityApp.Controllers
{
    // Bu controller'a SADECE "admin" rolündeki giriş yapmış kullanıcılar erişebilir
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        // Kullanıcı işlemleri (listeleme, bulma, güncelleme, silme, rol atama vs.)
        private UserManager<AppUser> _userManager;

        // Rol işlemleri (rolleri listeleme vb.)
        private RoleManager<AppRole> _roleManager;

        // Constructor: DI ile UserManager ve RoleManager otomatik verilir
        public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _userManager = userManager; // gelen userManager'ı private alana atar
            _roleManager = roleManager; // gelen roleManager'ı private alana atar
        }

        // Kullanıcı listesi sayfası (GET)
        public IActionResult Index()
        {
            // _userManager.Users -> IQueryable<AppUser>
            // View'e tüm kullanıcıları gönderir (View içinde listelenir)
            return View(_userManager.Users);
        }

        // Kullanıcı düzenleme sayfası (GET)
        public async Task<IActionResult> Edit(string id)
        {
            // id gelmediyse liste sayfasına dön
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            // Id ile kullanıcıyı veritabanında bul
            var user = await _userManager.FindByIdAsync(id);

            // Kullanıcı bulunduysa edit formunu hazırla
            if (user != null)
            {
                // Tüm rol isimlerini çekip ViewBag'e koyuyor (dropdown/checkbox için)
                ViewBag.Roles = await _roleManager.Roles
                    .Select(i => i.Name)       // sadece rol adını al
                    .ToListAsync();            // DB'den liste olarak çek (async)

                // Edit sayfasına gidecek model hazırlanır
                return View(new EditViewModel
                {
                    Id = user.Id,                              // kullanıcının Id'si
                    FullName = user.FullName,                  // kullanıcının adı-soyadı
                    Email = user.Email,                        // kullanıcının email'i
                    SelectedRoles = await _userManager.GetRolesAsync(user) // kullanıcının mevcut rolleri
                });
            }

            // kullanıcı bulunamazsa listeye dön
            return RedirectToAction("Index");
        }

        // Kullanıcı düzenleme formu submit (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(string id, EditViewModel model)
        {
            // URL'den gelen id ile formdan gelen model.Id uyuşmuyor ise güvenlik için listeye dön
            if (id != model.Id)
            {
                return RedirectToAction("Index");
            }

            // ViewModel validation kuralları doğru mu? (Email formatı, compare password vs.)
            if (ModelState.IsValid)
            {
                // Kullanıcıyı DB'den tekrar bul
                var user = await _userManager.FindByIdAsync(model.Id);

                if (user != null)
                {
                    // Kullanıcı alanlarını güncelle
                    user.Email = model.Email;         // email güncelle
                    user.FullName = model.FullName;   // fullname güncelle

                    // Kullanıcıyı güncelle (AspNetUsers tablosuna update)
                    var result = await _userManager.UpdateAsync(user);

                    // Eğer update başarılıysa ve kullanıcı yeni şifre girdiyse şifreyi değiştir
                    if (result.Succeeded && !string.IsNullOrEmpty(model.Password))
                    {
                        // Mevcut şifreyi kaldır
                        await _userManager.RemovePasswordAsync(user);

                        // Yeni şifreyi ekle (Identity kuralları uygulanır)
                        await _userManager.AddPasswordAsync(user, model.Password);
                    }

                    // Update işlemi başarılıysa rol güncellemesine geç
                    if (result.Succeeded)
                    {
                        // Kullanıcının tüm mevcut rollerini kaldır
                        await _userManager.RemoveFromRolesAsync(
                            user,
                            await _userManager.GetRolesAsync(user) // kullanıcının şu anki rolleri
                        );

                        // Formdan seçilen roller varsa tekrar ekle
                        if (model.SelectedRoles != null)
                        {
                            await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                        }

                        // İşlem bitti -> kullanıcı listesine dön
                        return RedirectToAction("Index");
                    }

                    // Update başarısızsa Identity hatalarını ekrana bas
                    foreach (IdentityError err in result.Errors)
                    {
                        ModelState.AddModelError("", err.Description); // genel hata olarak eklenir
                    }
                }
            }

            // ModelState hatalıysa veya update başarısızsa sayfayı tekrar göster
            return View(model);
        }

        // Kullanıcı silme (POST)
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            // Id ile kullanıcıyı bul
            var user = await _userManager.FindByIdAsync(id);

            // kullanıcı varsa sil
            if (user != null)
            {
                // AspNetUsers tablosundan kullanıcı silinir (ilişkili tablolar kurguya göre etkilenebilir)
                await _userManager.DeleteAsync(user);
            }

            // Liste sayfasına geri dön
            return RedirectToAction("Index");
        }
    }
}
