namespace TravelPlanner.Application.Security;

public interface IJwtTokenService
{
    string CreateAccessToken(Guid userId, string email);
    int GetAccessTokenLifetimeSeconds();
}

