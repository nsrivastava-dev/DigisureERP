namespace DigisureERP.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

/// <summary>
/// A permission / authorization failure. It is a DomainException (so existing
/// handling still applies) but the API middleware maps it to HTTP 403 Forbidden.
/// </summary>
public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Access Denied") : base(message) { }
}
