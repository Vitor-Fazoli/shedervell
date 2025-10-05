using server.Data;
using server.Models;

namespace server.Services;

public interface IUserService
{
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> InnactivateUserAsync(int id);
    Task<User?> ActivateUserAsync(int id);
}

public class UserService(AppDbContext context) : IUserService
{
    private readonly AppDbContext _context = context;

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> InnactivateUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return null;

        user.Active = false;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> ActivateUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return null;

        user.Active = true;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }
}

