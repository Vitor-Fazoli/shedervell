using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Models.Requests;

namespace server.Services;

public interface ICharacterService
{
    Task<Character?> GetCharacterByIdAsync(int id);
    Task<List<Character>> GetAllCharactersAsync();
    Task<Character> CreateCharacterAsync(CharacterRequest character, string userId);
    Task<bool> DeleteCharacterAsync(int id);
}

public class CharacterService(AppDbContext context) : ICharacterService
{
    private readonly AppDbContext _context = context;

    public async Task<Character?> GetCharacterByIdAsync(int id)
    {
        return await _context.Characters.FindAsync(id);
    }

    public async Task<List<Character>> GetAllCharactersAsync()
    {
        return await _context.Characters.ToListAsync();
    }

    public async Task<bool> DeleteCharacterAsync(int id)
    {
        var character = await _context.Characters.FindAsync(id);
        if (character is null)
            return false;

        _context.Characters.Remove(character);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<Character> CreateCharacterAsync(CharacterRequest character, string userId)
    {

        if (character.Ferocity + character.Precision + character.Rythm + character.Vigor + character.Wisdom is 15)
            throw new ArgumentException("The sum of all attributes must be less or equal to 15");

        if (character.Ferocity <= 0 || character.Precision <= 0 || character.Rythm <= 0 || character.Vigor <= 0 || character.Wisdom <= 0)
            throw new ArgumentException("Attributes must be 1 or more");

        var newChar = new Character
        {
            UserId = userId,
            Name = character.Name,
            Origin = character.Origin,
            Ferocity = character.Ferocity,
            Precision = character.Precision,
            Rythm = character.Rythm,
            Vigor = character.Vigor,
            Wisdom = character.Wisdom,
            LifeMax = 10 + (character.Vigor * 2),
            DodgeChance = character.Precision * 0.01f
        };

        _context.Characters.Add(newChar);
        _context.SaveChanges();
        return Task.FromResult(newChar);
    }
}