using Microsoft.AspNetCore.Identity;

namespace UsedCarsApp.Models
{
    public class CustomUser : IdentityUser
    {
        public string PreferredLanguage { get; set; }
    }
}
