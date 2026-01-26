using Microsoft.AspNetCore.Identity;     // UserManager, Identity işlemleri
using Microsoft.EntityFrameworkCore;     // Migrate(), Database işlemleri

namespace IdentityApp.Models
{
    // Bu sınıf uygulama ayağa kalkarken
    // test/admin kullanıcı oluşturmak için kullanılır
    public static class IdentitySeedData
    {
        // Oluşturulacak admin kullanıcının kullanıcı adı
        private const string adminUser = "Admin";

        // Oluşturulacak admin kullanıcının şifresi
        // (Gerçek projede burada hardcoded şifre OLMAZ)
        private const string adminPassword = "Ali5441@";

        // Uygulama başlarken çağrılan seed metodu
        public static async void IdentityTestUser(IApplicationBuilder app)
        {
            // IdentityContext'i DI container'dan al
            // (AspNetUsers, AspNetRoles vb. tablolar bu context'te)
            var context = app.ApplicationServices
                .CreateScope()                           // Yeni scope oluştur
                .ServiceProvider
                .GetRequiredService<IdentityContext>(); // IdentityContext'i al

            // Eğer migration'lar varsa (henüz uygulanmamış olabilir)
            if (context.Database.GetAppliedMigrations().Any())
            {
                // Veritabanını migration'lara göre güncelle
                context.Database.Migrate();
            }

            // UserManager<AppUser>'ı DI container'dan al
            var userManager = app.ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<UserManager<AppUser>>();

            // "Admin" kullanıcı adına sahip kullanıcı var mı kontrol et
            var user = await userManager.FindByNameAsync(adminUser);

            // Eğer admin kullanıcı yoksa
            if (user == null)
            {
                // Yeni admin kullanıcı nesnesi oluştur
                user = new AppUser
                {
                    FullName = "Yunus Emre",               // Özel alan
                    UserName = adminUser,                  // Kullanıcı adı
                    Email = "imgozluklu@gmail.com",        // Email
                    PhoneNumber = "9999999"                // Telefon
                };

                // Kullanıcıyı belirtilen şifreyle oluştur
                // Şifre Identity tarafından HASH'lenir
                await userManager.CreateAsync(user, adminPassword);
            }
        }
    }
}
