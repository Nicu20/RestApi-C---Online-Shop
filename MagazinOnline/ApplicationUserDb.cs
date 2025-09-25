using Microsoft.AspNetCore.Identity;

namespace MagazinOnline;

public class ApplicationUserDb : IdentityUser
{
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
}