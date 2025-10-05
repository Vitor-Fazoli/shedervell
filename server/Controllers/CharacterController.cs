using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Services;
using server.Models;
using server.Models.Requests;

namespace server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CharacterController(ICharacterService characterService, IUserService userService) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCharacterAsync(int id)
    {



        return Ok(await characterService.GetCharacterByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCharacterAsync([FromBody] CharacterRequest character)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst("id")?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await userService.GetUserByIdAsync(int.Parse(userId));
        if (user is null)
            return Unauthorized();

        if (user.Characters != null && user.Characters.Count >= user.MaxCharacters)
            return BadRequest(new { message = "Limite máximo de personagens atingido." });

        var createdCharacter = await characterService.CreateCharacterAsync(character, user.Id.ToString());
        return CreatedAtAction(nameof(GetCharacterAsync), new { id = createdCharacter.Id }, createdCharacter);
    }
}