using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IJwtService
{
    (string Token, DateTimeOffset ExpiresAt) GenerateToken(User user);
}
