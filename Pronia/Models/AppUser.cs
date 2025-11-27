using Microsoft.AspNetCore.Identity;

namespace Pronia.Models
{
    public class AppUser:IdentityUser
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; } 

        public bool IsReminded { get; set; }    
    }
}
