using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityApp.Models
{
    public class IdentityContext:IdentityDbContext<AppUser,AppRole,string> //kullanıcı tablosu hariç context varsa devam edilebilir.Her context farklı bir database ile çalışabilir.
    {
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {
        }
    }
}
