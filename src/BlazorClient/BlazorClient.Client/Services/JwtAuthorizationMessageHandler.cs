
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorClient.Client.Services;

public class JwtAuthorizationMessageHandler(
    AuthenticationStateProvider authenticationStateProvider
) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var estado = await authenticationStateProvider
            .GetAuthenticationStateAsync();

        var token = estado.User
            .FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
