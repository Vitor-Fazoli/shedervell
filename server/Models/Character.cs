using server.Models.Requests;

namespace server.Models;

public class Character
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public User User { get; set; }
    public string Name { get; set; }
    public string? Origin { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int Ferocity { get; set; }
    public int Precision { get; set; }
    public int Rythm { get; set; }
    public int Vigor { get; set; }
    public int Wisdom { get; set; }

    // Stats
    public int LifeMax { get; set; }
    public float Resistence { get; set; } = 0;
    public int Armor { get; set; } = 0;
    public float DodgeChance { get; set; } = 0;
    public int Aggro { get; set; } = 0;

    // Professions
    public int Mining { get; set; } = 1;
    public int Woodcutting { get; set; } = 1;
    public int Herborism { get; set; } = 1;

    // Currency
    public int Dolores { get; set; } = 100; // Money in game
}