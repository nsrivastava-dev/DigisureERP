using System.Net.Http.Headers;

namespace DigisureERP.UI.Services;

public class BearerTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _contextAccessor;

    public BearerTokenHandler(IHttpContextAccessor contextAccessor)
        => _contextAccessor = contextAccessor;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = _contextAccessor.HttpContext?.Session.GetString("JwtToken");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return base.SendAsync(request, cancellationToken);
    }
}
