using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DigisureERP.Infrastructure.Services;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config) => _config = config;

    public string GenerateToken(
        ITokenIdentity identity,
        IEnumerable<string>? permissions = null,
        TimeSpan? expiry = null,
        IEnumerable<(string Type, string Value)>? extraClaims = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, identity.Id.ToString()),
            new(ClaimTypes.Name, identity.FullName),
            new(ClaimTypes.Role, identity.RoleName)
        };

        foreach (var (type, value) in identity.GetAdditionalClaims())
            claims.Add(new Claim(type, value));

        if (extraClaims != null)
            foreach (var (type, value) in extraClaims)
                claims.Add(new Claim(type, value));

        if (permissions != null)
            claims.AddRange(permissions.Select(p => new Claim(TokenClaimTypes.Permission, p)));

        var duration = expiry ?? TimeSpan.FromHours(double.Parse(_config["Jwt:ExpiryHours"] ?? "8"));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.Add(duration),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
