using IdentityApp.Models;                 // AppUser ve AppRole modelleri
using Microsoft.AspNetCore.Identity;      // UserManager, RoleManager
using Microsoft.AspNetCore.Razor.TagHelpers; // TagHelper altyapısı

namespace IdentityApp.TagHelpers
{
    // Bu TagHelper, HTML'de <td> etiketi üzerinde çalışır
    // ve asp-role-users attribute'u varsa tetiklenir
    [HtmlTargetElement("td", Attributes = "asp-role-users")]
    public class RoleUsersTagHelper : TagHelper
    {
        // Rol bilgilerine erişmek için
        private readonly RoleManager<AppRole> _roleManager;

        // Kullanıcı bilgilerine erişmek için
        private readonly UserManager<AppUser> _userManager;

        // Constructor: DI ile RoleManager ve UserManager alınır
        public RoleUsersTagHelper(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // View'de kullanılacak attribute:
        // <td asp-role-users="ROLE_ID"></td>
        [HtmlAttributeName("asp-role-users")]
        public string RoleId { get; set; } = null!; // Rolün Id'si buraya gelir

        // TagHelper çalıştığında otomatik çağrılan metod
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            // Bu role sahip kullanıcı isimlerini tutmak için liste
            var userNames = new List<string>();

            // RoleId ile rolü veritabanından bul
            var role = await _roleManager.FindByIdAsync(RoleId);

            // Rol bulunduysa ve adı boş değilse
            if (role != null && role.Name != null)
            {
                // Sistemdeki tüm kullanıcıları dolaş
                foreach (var user in _userManager.Users)
                {
                    // Kullanıcı bu role sahip mi?
                    if (await _userManager.IsInRoleAsync(user, role.Name))
                    {
                        // Sahipse kullanıcı adını listeye ekle
                        userNames.Add(user.UserName ?? "");
                    }
                }

                // Eğer bu role sahip kullanıcı yoksa "kullanıcı yok" yaz
                // Varsa kullanıcı adlarını <ul><li>...</li></ul> şeklinde yaz
                output.Content.SetHtmlContent(
                    userNames.Count == 0
                        ? "kullanıcı yok"
                        : setHtml(userNames)
                );
            }
        }

        // Kullanıcı adlarını HTML <ul> listesine çeviren yardımcı metod
        private string setHtml(List<string> userNames)
        {
            var html = "<ul>"; // Liste başlangıcı

            foreach (var item in userNames)
            {
                html += "<li>" + item + "</li>"; // Her kullanıcı için <li>
            }

            html += "</ul>"; // Liste bitişi
            return html;     // Oluşturulan HTML geri döner
        }
    }
}
