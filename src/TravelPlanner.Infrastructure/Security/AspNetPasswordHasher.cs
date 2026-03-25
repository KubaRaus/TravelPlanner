using Microsoft.AspNetCore.Identity;
using TravelPlanner.Application.Security;
using TravelPlanner.Application.Users;

namespace TravelPlanner.Infrastructure.Security;

public sealed class AspNetPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(new User
        {
            Id = Guid.Empty,
            Email = "placeholder@local",
            PasswordHash = string.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        }, password);
    }

    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(new User
        {
            Id = Guid.Empty,
            Email = "placeholder@local",
            PasswordHash = string.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        }, hashedPassword, providedPassword);

        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

