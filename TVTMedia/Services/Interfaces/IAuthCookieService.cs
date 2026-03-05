using TVTMedia.Libraries.Models;

namespace TVTMedia.Services.Interfaces;

public interface IAuthCookieService
{
    Task<AppUser?> GetMeAsync();
}