using StudyLens.Domain.Entities;

namespace StudyLens.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
