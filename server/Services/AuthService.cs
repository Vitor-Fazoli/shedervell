using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Models.Requests;
using server.Models.Responses;

namespace server.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<User?> RegisterAsync(RegisterUserRequest request);
        Task<bool> UserExistsAsync(string email);
    }

    public class AuthService(AppDbContext context, ITokenService tokenService) : IAuthService
    {
        private readonly AppDbContext _context = context;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.UserProfiles)
                    .ThenInclude(up => up.Profile)
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.Active);

            if (user is null)
                return null;

            // Verificar senha (usando BCrypt)
            if (!BCrypt.Net.BCrypt.Verify(request.Pass, user.HashedPass))
                return null;

            var profiles = user.UserProfiles
                .Select(up => up.Profile.Name)
                .ToList();

            var token = _tokenService.GenerateToken(user, profiles);

            return new LoginResponse
            {
                Token = token,
                Email = user.Email,
                Nome = user.Name,
                Perfis = profiles,
                Expiracao = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<User?> RegisterAsync(RegisterUserRequest request)
        {

            if (await UserExistsAsync(request.Email))
                return null;

            // Hash da senha
            var hashPass = BCrypt.Net.BCrypt.HashPassword(request.Senha);

            var user = new User
            {
                Name = request.Nome,
                Email = request.Email,
                HashedPass = hashPass,
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var perfil = await _context.Profiles
                .FirstOrDefaultAsync(p => p.Name == "User");

            if (perfil is not null)
            {
                _context.UserProfiles.Add(new UserProfile
                {
                    UserId = user.Id,
                    ProfileId = perfil.Id,
                    AssignmentDate = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}