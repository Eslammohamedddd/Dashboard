using Microsoft.AspNetCore.Identity;

namespace Dashboard.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string NationalId { get; set; }
    }
}