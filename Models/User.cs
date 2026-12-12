using MH.Enums;

namespace MH.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = false;
    public UserRole UserRole { get; set; } = UserRole.User;
}