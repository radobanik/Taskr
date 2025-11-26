namespace Taskr.Domain.Interfaces;

public interface ITokenService
{
    string GenerateToken(string username, string role, Guid userId);
}
