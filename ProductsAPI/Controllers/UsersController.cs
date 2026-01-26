using System.IdentityModel.Tokens.Jwt;      // JWT üretmek/okumak için JwtSecurityTokenHandler
using System.Security.Claims;              // Token içine claim (kullanıcı bilgisi) koymak için
using System.Text;                         // Secret key'i byte[] yapmak için Encoding
using Microsoft.AspNetCore.Identity;       // UserManager, SignInManager (Identity)
using Microsoft.AspNetCore.Mvc;            // ControllerBase, IActionResult, Ok(), BadRequest()
using Microsoft.IdentityModel.Tokens;      // SecurityTokenDescriptor, SigningCredentials vb.
using ProductsAPI.DTO;                     // UserDTO, LoginDTO
using ProductsAPI.Models;                  // AppUser

namespace ProductsAPI.Controllers
{
    [ApiController]                         // API controller davranışları (model binding/validation kolaylığı)
    [Route("api/[controller]")]             // Controller adı Users -> route: api/users
    public class UsersController : ControllerBase
    {
        // Identity kullanıcı yönetimi (kayıt, bulma, şifre oluşturma, vs.)
        private readonly UserManager<AppUser> _userManager;

        // SignIn işlemleri (şifre kontrolü vb.)
        private readonly SignInManager<AppUser> _singInManager;

        // appsettings.json içinden Secret gibi ayarları okumak için
        private readonly IConfiguration _configuration;

        // DI ile servisleri alır
        public UsersController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;         // UserManager’ı kaydet
            _singInManager = signInManager;     // SignInManager’ı kaydet
            _configuration = configuration;     // Config’i kaydet
        }

        // POST: api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(UserDTO model)
        {
            // ModelState: DTO üzerindeki validation kuralları doğru mu?
            // (Required, EmailAddress vs. varsa burada kontrol edilir)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);  // 400 + validation hataları
            }

            // DTO -> AppUser (veritabanına yazılacak entity)
            var user = new AppUser
            {
                FullName = model.FullName,      // DTO’dan al
                UserName = model.UserName,      // DTO’dan al
                Email = model.Email,            // DTO’dan al
                DateAdded = DateTime.Now        // sisteme eklenme tarihi
            };

            // Identity kullanıcıyı oluşturur + şifreyi HASH’ler + DB’ye kaydeder
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                return StatusCode(201);         // 201 Created (body yok)
            }

            // Hatalar: şifre kuralları, duplicate email, duplicate username vb.
            return BadRequest(result.Errors);   // 400 + IdentityError listesi
        }

        // POST: api/users/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            // Email ile kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(model.Email);

            // Kullanıcı yoksa 400 dön
            // (Bazı projeler 401 döner, burada 400 seçilmiş)
            if (user == null)
            {
                return BadRequest(new { message = "email hatalı" });
            }

            // Şifre doğru mu kontrol et (login session açmadan sadece kontrol)
            // lockoutOnFailure = false -> başarısız denemede kullanıcıyı kilitleme
            var result = await _singInManager.CheckPasswordSignInAsync(user, model.Password, false);

            // Şifre doğruysa token üret ve dön
            if (result.Succeeded)
            {
                return Ok(new
                {
                    token = GenerateJWT(user)   // JWT string üretir
                });
            }

            // Şifre yanlışsa 401 Unauthorized
            return Unauthorized();
        }

        // JWT üretme metodu
        // DÖNEN DEĞER: token string (ör: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....")
        private object GenerateJWT(AppUser user)
        {
            // Token oluşturma işini yapan sınıf
            var tokenHandler = new JwtSecurityTokenHandler();

            // appsettings.json içindeki secret’ı byte array’e çevir
            // AppSettings:Secret -> çok gizli anahtar (JWT imzalamada kullanılır)
            var key = Encoding.ASCII.GetBytes(
                _configuration.GetSection("AppSettings:Secret").Value ?? ""
            );

            // Token içeriğini tarif eder
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Token içine koyacağın bilgiler (claims)
                // Claims = "bu token kime ait" bilgisini taşır
                Subject = new ClaimsIdentity(
                    new Claim[] {
                        // Kullanıcının benzersiz Id’si (DB'deki Id)
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

                        // Kullanıcının adı (UserName)
                        new Claim(ClaimTypes.Name, user.UserName ?? ""),
                    }
                ),

                // Token ne kadar geçerli?
                Expires = DateTime.UtcNow.AddDays(1), // 1 gün sonra token geçersiz olur

                // Token'ı imzalama bilgisi (HMAC + secret key)
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),                    // secret key
                    SecurityAlgorithms.HmacSha256Signature            // imza algoritması
                ),

                // Token'ı kim üretti (Issuer)
                Issuer = "yunusemre.com"
            };

            // Token objesini üret
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Token'ı string'e çevirip döndür
            return tokenHandler.WriteToken(token);
        }
    }
}
