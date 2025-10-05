namespace server.Models.Responses;

public class LoginResponse
{
    public string Token { get; set; }
    public string Email { get; set; }
    public string Nome { get; set; }
    public List<string> Perfis { get; set; }
    public DateTime Expiracao { get; set; }
}