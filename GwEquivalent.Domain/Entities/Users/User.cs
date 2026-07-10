
namespace GwEquivalent.Domain.Entities.Users;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } 
    public string LastName { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Avatar { get; set; }
}
