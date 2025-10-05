namespace server.Models.Requests;

public class RegisterUserRequest
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
}