namespace MyApi.Controller.user;



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyApi.Dto.user;
using MyApi.Extantions;
using MyApi.Models;

[Authorize]
[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    public ProfileController(
        UserManager<User> userManager

    )
    {
        _userManager = userManager;


    }



[HttpGet]
[Authorize]
public async Task<IActionResult> GetProfile()
{
    var userId = User.GetUserId();
        Console.WriteLine($"User ID from claims: {userId}");
    var user = await _userManager.FindByIdAsync(userId);
    if (user == null)
        return NotFound("User not found");
    
    return Ok(new
    {
        user.UserName,
        user.Email
    });

    
}
}