using Microsoft.AspNetCore.Identity;

namespace simulator_17.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; }
    }
}
