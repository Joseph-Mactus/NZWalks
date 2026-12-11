using Microsoft.AspNetCore.Identity;

namespace TestApp.Repositories
{
    public interface ItokenRepository
    {
        string CreateJwtToken(IdentityUser user,List<string> roles);
    }
}
