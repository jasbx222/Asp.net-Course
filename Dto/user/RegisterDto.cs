using System.ComponentModel.DataAnnotations;

namespace MyApi.Dto.user;

public class RegisterDto
{
  public string  Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}