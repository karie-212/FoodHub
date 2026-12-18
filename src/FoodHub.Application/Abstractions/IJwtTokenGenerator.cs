using FoodHub.Domain.Entities;

namespace FoodHub.Application.Abstractions;

public record GeneratedToken(string AccessToken, DateTime ExpiresAt);

public interface IJwtTokenGenerator
{
    GeneratedToken Generate(User user);
}
