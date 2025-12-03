using Api.Models;

namespace Api.Interfaces
{
    public interface ITokenServices
    {
        string CreateToken(AppUser user);
    }
}
