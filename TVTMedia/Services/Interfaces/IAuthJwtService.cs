using TVTMedia.Libraries.Entities;

namespace TVTMedia.Services.Interfaces
{
    public interface IAuthJwtService
    {
        Task<string> LoginTokenAsync(AppLoginDTO dto);
        Task LogoutTokenAsync();
    }
}
