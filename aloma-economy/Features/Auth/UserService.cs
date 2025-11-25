using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;

namespace aloma_economy.Features.Auth;

public interface IUserService
{
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<User> CreateUserAsync(string username, string password, string email);
    Task UpdateLastLoginAsync(string userId);
}

public class UserService(IDynamoDBContext context, IPasswordHasher passwordHasher) : IUserService
{
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        var conditions = new List<ScanCondition>
        {
            new ScanCondition("Username", ScanOperator.Equal, username)
        };
        var results = await context.ScanAsync<User>(conditions).GetRemainingAsync();
        return results.FirstOrDefault();
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        var user = await GetUserByUsernameAsync(username);
        
        if (user == null)
            return null;
            
        if (!passwordHasher.VerifyPassword(password, user.PasswordHash))
            return null;
            
        return user;
    }

    public async Task<User> CreateUserAsync(string username, string password, string email)
    {
        var user = new User
        {
            UserId = Guid.NewGuid().ToString(),
            Username = username,
            PasswordHash = passwordHasher.HashPassword(password),
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
        
        await context.SaveAsync(user);
        return user;
    }

    public async Task UpdateLastLoginAsync(string userId)
    {
        var user = await context.LoadAsync<User>(userId);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await context.SaveAsync(user);
        }
    }
}