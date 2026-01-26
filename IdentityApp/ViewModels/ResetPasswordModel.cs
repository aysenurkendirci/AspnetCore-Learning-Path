using System.ComponentModel.DataAnnotations;
// Validation attribute'ları için ([Required], [DataType], [Compare])

namespace IdentityApp.ViewModels
{
    // ŞİFRE SIFIRLAMA (Reset Password) ekranında kullanılan ViewModel
    // Amaç: Mailden gelen token + yeni şifre bilgilerini taşımak
    public class ResetPasswordModel
    {
        // Şifre sıfırlama token'ı
        // Mailde gelen linkten alınır
        // [Required] → mutlaka gelmeli, yoksa reset yapılamaz
        public string Token { get; set; } = string.Empty;

        // Kullanıcının email adresi
        // [Required] → boş olamaz
        // [DataType(DataType.EmailAddress)] → email formatında olmalı
        public string Email { get; set; } = string.Empty;

        // Yeni şifre
        // [Required] → boş olamaz
        // [DataType(DataType.Password)] → View'de password input olarak görünür
        public string Password { get; set; } = string.Empty;

        // Yeni şifre tekrar alanı
        // [Required] → boş olamaz
        // [DataType(DataType.Password)] → password input
        // [Compare(nameof(Password))] → Password ile birebir aynı olmalı
        // ErrorMessage → eşleşmezse kullanıcıya gösterilecek mesaj
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
