using DigisureERP.Domain.Identity;

namespace DigisureERP.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(
        ITokenIdentity identity,
        IEnumerable<string>? permissions = null,
        TimeSpan? expiry = null,
        IEnumerable<(string Type, string Value)>? extraClaims = null);
}
