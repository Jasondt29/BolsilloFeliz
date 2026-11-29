using System.Security.Claims;

namespace BolsilloFeliz.Api.Security;

public static class UsuarioClaimsExtensions
{
    public static int ObtenerIdUsuario(this ClaimsPrincipal usuario)
    {
        var valor = usuario
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(valor, out var idUsuario) || idUsuario <= 0)
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");
        }

        return idUsuario;
    }
}