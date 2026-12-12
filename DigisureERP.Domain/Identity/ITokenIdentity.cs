namespace DigisureERP.Domain.Identity;

public interface ITokenIdentity
{
    int Id { get; }
    string FullName { get; }
    string RoleName { get; }
    IEnumerable<(string Type, string Value)> GetAdditionalClaims();
}
