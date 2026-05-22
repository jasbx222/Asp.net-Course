namespace MyApi.Controller.user;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyApi.Data;
using MyApi.Dto.user;
using MyApi.Interfaces;
using MyApi.Models;

[ApiController]
[Route("api")]


public class UserController : ControllerBase
{
   private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;

    public UserController(UserManager<User> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }



   [HttpPost("register")]
public async Task<IActionResult> Register(RegisterDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);
    var user = new User
    {
        UserName = dto.Username,
        Email = dto.Email
    };

    var result = await _userManager.CreateAsync(user, dto.Password);

    if (!result.Succeeded)
        return BadRequest(result.Errors);

BackgroundJob.Enqueue(() => Console.WriteLine($"User {user.UserName} registered at {DateTime.Now}"));
    return Ok("User Created");
}



[HttpPost("login")]
public async Task<IActionResult> Login(LoginDto dto)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var user = await _userManager.FindByEmailAsync(dto.Email);
    if (user == null)
        return BadRequest("Invalid email or password");

    var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
    if (!isPasswordValid)
        return BadRequest("Invalid email or password");


    // Generate JWT token here (not implemented in this snippet)
   
    
    
    var token = _tokenService.GenerateToken(user);




    return Ok(new { Token = token });  

    
}




}