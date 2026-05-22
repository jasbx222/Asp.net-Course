namespace MyApi.Repository;

using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Interfaces;
using MyApi.Models;

public class UserRepository : IUserRepository
{
    private readonly ApplicationContextDB _context;

    public UserRepository(ApplicationContextDB context)
    {
        _context = context;
    }

    public async Task<User> RegisterUserAsync(User user)
    {
        // Implement user registration logic here
        // For example, hash the password and save the user to the database
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> AuthenticateUserAsync(string username, string password)
    {
        // Implement user authentication logic here
        // For example, verify the username and password against the database
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        if (user != null)
        {
            // Verify password (this is just a placeholder, implement proper password hashing and verification)
            if (user.PasswordHash == password) // Replace with actual password verification
            {
                return user;
            }
        }
        return null; // Authentication failed   
       
    }
}