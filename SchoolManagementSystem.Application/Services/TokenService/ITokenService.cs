using SchoolManagementSystem.Domain.Models;

namespace SchoolManagementSystem.Application.Services.TokenService
{
    public interface ITokenService
    {
        string GenerateAccessToken(ApplicationUser user, IList<string> roles);
        string HashToken(string token);
        string GenerateRefreshToken();
    }
}
