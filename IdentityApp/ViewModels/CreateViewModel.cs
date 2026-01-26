using System.ComponentModel.DataAnnotations; 
// Validation (doğrulama) attribute'ları için
// [Required], [EmailAddress], [Compare] gibi

namespace IdentityApp.ViewModels
{
    // Kullanıcı KAYIT (Create) ekranında kullanılan ViewModel
    // Amaç: Formdan gelen verileri taşımak ve doğrulamak
    public class CreateViewModel
    {
        // Kullanıcının adı-soyadı
        // [Required] → boş geçilemez
        public string FullName { get; set; } = string.Empty;

        // Kullanıcı adı (Identity için zorunlu alan)
        // [Required] → boş olamaz
        public string UserName { get; set; } = string.Empty;

        // Kullanıcının email adresi
        // [Required] → boş olamaz
        // [EmailAddress] → email formatında olmalı
        public string Email { get; set; } = string.Empty;

        // Kullanıcının şifresi
        // [Required] → boş olamaz
        // [DataType(DataType.Password)] → View'de password input olarak render edilir
        public string Password { get; set; } = string.Empty;

        // Şifre tekrar alanı
        // [Required] → boş olamaz
        // [DataType(DataType.Password)] → password input
        // [Compare(nameof(Password))] → Password ile aynı olmak zorunda
        // ErrorMessage → eşleşmezse kullanıcıya gösterilecek mesaj
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
