using System.ComponentModel.DataAnnotations;
// Validation attribute'ları ([EmailAddress], [Compare], [DataType]) için

namespace IdentityApp.ViewModels
{
    // Kullanıcı DÜZENLEME (Edit) ekranında kullanılan ViewModel
    // Amaç: Kullanıcı bilgilerini ve rollerini güncellemek
    public class EditViewModel
    {
        // Düzenlenen kullanıcının Id'si
        // Veritabanındaki AspNetUsers.Id ile eşleşir
        public string? Id { get; set; }

        // Kullanıcının adı-soyadı
        // Zorunlu değil (istersen [Required] eklenebilir)
        public string? FullName { get; set; }

        // Kullanıcının email adresi
        // [EmailAddress] → email formatı kontrol edilir
        public string? Email { get; set; }

        // Yeni şifre (opsiyonel)
        // Boş bırakılırsa şifre değiştirilmez
        // [DataType(DataType.Password)] → View'de password input olarak render edilir
        public string? Password { get; set; } 

        // Yeni şifre tekrar alanı
        // Password ile aynı olmak zorunda
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parola eşleşmiyor.")]
        public string? ConfirmPassword { get; set; }

        // Kullanıcının sahip olacağı roller
        // Örn: ["admin", "user"]
        // UsersController Edit(POST) içinde kullanılır
        public IList<string>? SelectedRoles { get; set; }
    } 
}
