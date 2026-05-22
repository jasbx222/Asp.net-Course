namespace MyApi.Interfaces;

using MyApi.Models;
public interface IUserRepository
{
    Task<User> RegisterUserAsync(User user);
    Task<User> AuthenticateUserAsync(string username, string password);
    
}