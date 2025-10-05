using System.ComponentModel.DataAnnotations;

namespace server.Configuration
{
    public class JwtSettings
    {
        [Required(ErrorMessage = "SecretKey é obrigatória")]
        [MinLength(32, ErrorMessage = "SecretKey deve ter no mínimo 32 caracteres")]
        public required string SecretKey { get; set; }

        [Required(ErrorMessage = "Issuer é obrigatório")]
        public required string Issuer { get; set; }

        [Required(ErrorMessage = "Audience é obrigatório")]
        public required string Audience { get; set; }

        [Range(1, 1440, ErrorMessage = "ExpirationMinutes deve estar entre 1 e 1440")]
        public int ExpirationMinutes { get; set; } = 60;
    }
}