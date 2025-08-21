using AuthSystem.Domain.Entities;

namespace AuthSystem.Application.Security;

public interface IJwtTokenGenerator
{
    (string token, DateTime expiresAtUtc) Generate(User user);
}
