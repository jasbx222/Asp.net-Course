using MyApi.Models;

namespace MyApi.Interfaces;

public interface ITokenService
{
    public string GenerateToken(User user);
}