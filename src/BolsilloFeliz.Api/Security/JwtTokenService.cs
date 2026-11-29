
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BolsilloFeliz.Application.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace BolsilloFeliz.Api.Security;

public class JwtTokenService(IConfiguration configuration)
{
    public string GenerarToken(UsuarioDto usuario)
    {
        var clave = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "No está configurada la clave JWT.");

        var emisor = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "No está configurado Jwt:Issuer.");

        var audiencia = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "No está configurado Jwt:Audience.");

        var keyBytes = Convert.FromBase64String(clave);

        var securityKey = new SymmetricSecurityKey(keyBytes);

        var credenciales = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.IdUsuario.ToString()
            ),

            new Claim(
                ClaimTypes.Name,
                $"{usuario.Nombres} {usuario.Apellidos}"
            ),

            new Claim(
                ClaimTypes.Email,
                usuario.Email
            ),

            new Claim(
                ClaimTypes.Role,
                usuario.IdRol.ToString()
            )
        };

        var token = new JwtSecurityToken(
            issuer: emisor,
            audience: audiencia,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credenciales
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

