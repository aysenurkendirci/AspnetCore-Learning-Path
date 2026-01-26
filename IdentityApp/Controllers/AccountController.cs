using System.IO.Pipelines; // (Bu using aslında bu controller’da kullanılmıyor, silinebilir)
using IdentityApp.Models;   // AppUser, AppRole, IEmailSender gibi modeller
using IdentityApp.ViewModels; // LoginViewModel, CreateViewModel, ResetPasswordModel
using Microsoft.AspNetCore.Identity; // Identity (UserManager, SignInManager, RoleManager)
using Microsoft.AspNetCore.Mvc; // Controller, IActionResult

namespace IdentityApp.Controllers
{
    public class AccountController : Controller
    {
        // Identity servisleri (Dependency Injection ile gelir)
        private UserManager<AppUser> _userManager;     // Kullanıcı işlemleri
        private RoleManager<AppRole> _roleManager;     // Rol işlemleri
        private SignInManager<AppUser> _signInManager; // Login / Logout işlemleri
        private IEmailSender _emailSender;              // Mail gönderme servisi

        // Constructor: DI container bu servisleri otomatik verir
        public AccountController(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            SignInManager<AppUser> signInManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        // LOGIN SAYFASI (GET)
        public IActionResult Login()
        {
            return View(); // Views/Account/Login.cshtml açılır
        }

        // LOGIN FORM SUBMIT (POST)
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // ViewModel üzerindeki validation kuralları kontrol edilir
            if (ModelState.IsValid)
            {
                // Email ile kullanıcıyı veritabanında ara
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    // Olası eski login cookie’sini temizle
                    await _signInManager.SignOutAsync();

                    // Email onaylı mı kontrol et
                    if (!await _userManager.IsEmailConfirmedAsync(user))
                    {
                        ModelState.AddModelError("", "Hesabınızı onaylayınız.");
                        return View(model); // Login sayfasını tekrar aç
                    }

                    // Şifre ile giriş denemesi (lockoutOnFailure = true)
                    var result = await _signInManager.PasswordSignInAsync(
                        user,
                        model.Password,
                        model.RememberMe,
                        true
                    );

                    if (result.Succeeded)
                    {
                        // Yanlış giriş sayısını sıfırla
                        await _userManager.ResetAccessFailedCountAsync(user);

                        // Kilit varsa kaldır
                        await _userManager.SetLockoutEndDateAsync(user, null);

                        // Ana sayfaya yönlendir
                        return RedirectToAction("Index", "Home");
                    }
                    else if (result.IsLockedOut)
                    {
                        // Hesap kilitliyse kalan süreyi hesapla
                        var lockoutDate = await _userManager.GetLockoutEndDateAsync(user);
                        var timeLeft = lockoutDate.Value - DateTime.UtcNow;

                        ModelState.AddModelError(
                            "",
                            $"Hesabınız kitlendi, Lütfen {timeLeft.Minutes} dakika sonra deneyiniz"
                        );
                    }
                    else
                    {
                        // Şifre yanlış ama hesap kilitli değil
                        ModelState.AddModelError("", "parolanız hatalı");
                    }
                }
                else
                {
                    // Email ile eşleşen kullanıcı yok
                    ModelState.AddModelError("", "bu email adresiyle bir hesap bulunamadı");
                }
            }

            // Hata varsa login sayfasını tekrar aç
            return View(model);
        }

        // REGISTER SAYFASI (GET)
        public IActionResult Create()
        {
            return View(); // Views/Account/Create.cshtml
        }

        // REGISTER FORM SUBMIT (POST)
        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            // ViewModel validation
            if (ModelState.IsValid)
            {
                // Yeni kullanıcı nesnesi oluştur (henüz DB’ye yazılmadı)
                var user = new AppUser
                {
                    UserName = model.UserName, // Identity için zorunlu
                    Email = model.Email,       // Email
                    FullName = model.FullName  // Özel alan
                };

                // Kullanıcıyı ve şifreyi veritabanına kaydet
                IdentityResult result =
                    await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Email onayı için token üret
                    var token =
                        await _userManager.GenerateEmailConfirmationTokenAsync(user);

                    // ConfirmEmail action’ına giden URL üret
                    var url =
                        Url.Action("ConfirmEmail", "Account", new { user.Id, token });

                    // Onay maili gönder
                    await _emailSender.SendEmailAsync(
                        user.Email,
                        "Hesap Onayı",
                        $"Lütfen email hesabınızı onaylamak için linke " +
                        $"<a href='http://localhost:7151{url}'>tıklayınız.</a>"
                    );

                    // Redirect sonrası gösterilecek mesaj
                    TempData["message"] =
                        "Email hesabınızdaki onay mailini tıklayınız.";

                    // Login sayfasına yönlendir
                    return RedirectToAction("Login", "Account");
                }

                // Identity hatalarını ekrana bas
                foreach (IdentityError err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }

            // Hata varsa Create sayfasını tekrar aç
            return View(model);
        }

        // EMAIL ONAYI
        public async Task<IActionResult> ConfirmEmail(string Id, string token)
        {
            // Link eksik veya bozuksa
            if (Id == null || token == null)
            {
                TempData["message"] = "Geçersiz token bilgisi";
                return View();
            }

            // Kullanıcıyı Id ile bul
            var user = await _userManager.FindByIdAsync(Id);

            if (user != null)
            {
                // Token ile email onaylama işlemi
                var result = await _userManager.ConfirmEmailAsync(user, token);

                if (result.Succeeded)
                {
                    TempData["message"] = "Hesabınız onaylandı";
                    return RedirectToAction("Login", "Account");
                }
            }

            // Kullanıcı bulunamazsa
            TempData["message"] = "Kullanıcı bulunamadı";
            return View();
        }

        // LOGOUT
        public async Task<IActionResult> Logout()
        {
            // Login cookie’sini sil (oturumu kapat)
            await _signInManager.SignOutAsync();

            // Login sayfasına yönlendir
            return RedirectToAction("Login");
        }

        // FORGOT PASSWORD SAYFASI (GET)
        public IActionResult ForgotPassword()
        {
            return View(); // Views/Account/ForgotPassword.cshtml
        }

        // FORGOT PASSWORD FORM SUBMIT (POST)
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string Email)
        {
            // Email boş mu?
            if (string.IsNullOrEmpty(Email))
            {
                TempData["message"] = "Eposta adresinizi giriniz.";
                return View();
            }

            // Email ile kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(Email);

            if (user == null)
            {
                TempData["message"] =
                    "Eposta adresiyle eşleşen bir kayıt yok.";
                return View();
            }

            // Şifre sıfırlama token’ı üret
            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            // ResetPassword linki üret
            var url =
                Url.Action("ResetPassword", "Account", new { user.Id, token });

            // Reset maili gönder
            await _emailSender.SendEmailAsync(
                Email,
                "Parola Sıfırlama",
                $"Parolanızı yenilemek için linke " +
                $"<a href='http://localhost:5034{url}'>tıklayınız.</a>."
            );

            TempData["message"] =
                "Eposta adresinize gönderilen link ile şifrenizi sıfırlayabilirsiniz.";

            return View();
        }

        // RESET PASSWORD SAYFASI (GET)
        public IActionResult ResetPassword(string Id, string token)
        {
            // Link eksikse login’e at
            if (Id == null || token == null)
            {
                return RedirectToAction("Login");
            }

            // Token’ı modele koy (POST’ta geri gelsin)
            var model = new ResetPasswordModel { Token = token };

            return View(model); // Views/Account/ResetPassword.cshtml
        }

        // RESET PASSWORD FORM SUBMIT (POST)
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            // Model validation
            if (ModelState.IsValid)
            {
                // Email ile kullanıcıyı bul
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    TempData["message"] =
                        "Bu mail adresiyle eşleşen kullanıcı yok.";
                    return RedirectToAction("Login");
                }

                // Token + yeni şifre ile şifreyi değiştir
                var result =
                    await _userManager.ResetPasswordAsync(
                        user,
                        model.Token,
                        model.Password
                    );

                if (result.Succeeded)
                {
                    TempData["message"] = "Şifreniz değiştirildi";
                    return RedirectToAction("Login");
                }

                // Identity hatalarını ekrana bas
                foreach (IdentityError err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }

            // Hata varsa formu tekrar göster
            return View(model);
        }
    }
}
