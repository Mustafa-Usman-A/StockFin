using Microsoft.AspNetCore.Identity;

namespace backendapi.models
{
    public class AppUser : IdentityUser
    {
        public string Identity{get; set;}
    }
}