using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TVTMedia.Libraries.Models;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Gender { get; set; } = string.Empty;
    public DateTime? BirthDay { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    public short Status { get; set; } = 1; // 1 Active, 2 Locked, 3 Deleted

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();

}

//Register: set default role for new User
public partial class UserRoles
{
    public string RoleId { get; set; } = "6";
    public string RoleName { get; set; } = "Buyer";
    public bool IsSelected { get; set; } = true;
}


//Login: create token 
public partial class InfomationUserSaveInToken
{
    public string id { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string userName { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public string giveName { get; set; } = string.Empty;
    public string userRole { get; set; } = string.Empty;
    public string userGuiId { get; set; } = string.Empty;
}
public sealed class ProfileVm
{
    [MaxLength(50)] public string FirstName { get; set; } = "";
    [MaxLength(50)] public string LastName { get; set; } = "";
    [MaxLength(20)] public string PhoneNumber { get; set; } = "";
}
