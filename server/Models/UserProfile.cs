namespace server.Models;

public class UserProfile
{
    public string UserId { get; set; }
    public User User { get; set; }
    public int ProfileId { get; set; }
    public Profile Profile { get; set; }
    public DateTime AssignmentDate { get; set; } = DateTime.UtcNow;
}