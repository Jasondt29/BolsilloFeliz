using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorClient.Client.Services;

public class UsuarioActualService
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public UsuarioActualService(
        AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<int> ObtenerIdUsuarioAsync()
    {
        var estado = await _authenticationStateProvider
            .GetAuthenticationStateAsync();

        var usuario = estado.User;

        if (usuario.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException(
                "El usuario no está autenticado.");
        }

        var idUsuarioClaim = usuario
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(idUsuarioClaim, out var idUsuario)
            || idUsuario <= 0)
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");
        }

        return idUsuario;
    }
}