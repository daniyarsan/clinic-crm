using NoShow.Identity.Domain;

namespace NoShow.Identity;

public interface IJwtTokenGenerator
{
    Task<string> GenerateAsync(ApplicationUser user);
}