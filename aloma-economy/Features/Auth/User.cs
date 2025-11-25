using Amazon.DynamoDBv2.DataModel;

namespace aloma_economy.Features.Auth;

[DynamoDBTable("Users")]
public class User
{
    [DynamoDBHashKey]
    public string UserId { get; set; } = string.Empty;
    
    [DynamoDBProperty]
    public string Username { get; set; } = string.Empty;
    
    [DynamoDBProperty]
    public string PasswordHash { get; set; } = string.Empty;
    
    [DynamoDBProperty]
    public string Email { get; set; } = string.Empty;
    
    [DynamoDBProperty]
    public DateTime CreatedAt { get; set; }
    
    [DynamoDBProperty]
    public DateTime? LastLoginAt { get; set; }
}

