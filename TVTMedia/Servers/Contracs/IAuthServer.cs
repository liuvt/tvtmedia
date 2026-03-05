using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;
using Microsoft.AspNetCore.Identity;

namespace TVTMedia.Servers.Contracts;

public interface IAuthServer
{
    // Cookie (web nội bộ)
    Task<AppUser> LoginCookie(AppLoginDTO login);
    Task LogoutCookie();

    // JWT (SPA/Mobile/Postman)
    Task<string> LoginJwt(AppLoginDTO login);

    // Account
    Task<IdentityResult> Register(AppRegisterDTO register);

    // Profile
    Task<AppUser> GetMe(string userId);
    Task<IdentityResult> EditMe(AppEditDTO models, string userId);
    Task<IdentityResult> DeleteMe(string userId);
    Task<IdentityResult> ChangeCurrentPassword(string userId, string currentPassword, string newPassword);


    Task<AccountProfileDto> GetProfileAsync(string userId, CancellationToken ct = default);
    Task UpdateProfileAsync(string userId, AccountProfileUpdateDto dto, CancellationToken ct = default);
    Task ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken ct = default);
}