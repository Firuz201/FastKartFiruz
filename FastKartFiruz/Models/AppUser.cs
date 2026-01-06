using Microsoft.AspNetCore.Identity;

namespace FastKartFiruz.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
