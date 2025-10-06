namespace server.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string HashedPass { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<UserProfile>? UserProfiles { get; set; }
    public ICollection<Character>? Characters { get; set; }
    public int MaxCharacters { get; set; } = 2;
    public Boolean Elite { get; set; } = false;
    public DateTime? EliteExpiration { get; set; }
}
