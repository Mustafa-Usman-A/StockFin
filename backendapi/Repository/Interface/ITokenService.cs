using backendapi.models;

namespace backendapi.Repository.Interface
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}