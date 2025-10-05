namespace server.Models.Requests;

public class CharacterRequest
{
    public required string Name { get; set; }
    public required string Origin { get; set; }
    public int Ferocity { get; set; }
    public int Precision { get; set; }
    public int Rythm { get; set; }
    public int Vigor { get; set; }
    public int Wisdom { get; set; }
}