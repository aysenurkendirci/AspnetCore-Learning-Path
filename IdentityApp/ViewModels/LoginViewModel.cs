using System.ComponentModel.DataAnnotations;
// Validation ve input türleri için ([EmailAddress], [DataType])

namespace IdentityApp.ViewModels
{
    // LOGIN ekranında kullanılan ViewModel
    // Amaç: Kullanıcının giriş bilgilerini taşımak
    public class LoginViewModel
    {
        // Kullanıcının email adresi
        // [EmailAddress] → email formatında mı kontrol edilir
        // [Required] yok ama ModelState kontrolü yapılır
        public string Email { get; set; } = null!;
        
        // Kullanıcının şifresi
        // [DataType(DataType.Password)] → View'de password input olarak gösterilir
        public string Password { get; set; } = null!;

        // "Beni Hatırla" seçeneği
        // true → kalıcı cookie oluşturulur
        // false → tarayıcı kapanınca logout olur
        public bool RememberMe { get; set; } = true;
    }
}
