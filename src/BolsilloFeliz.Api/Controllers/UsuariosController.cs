using Aplicada1.Core;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BolsilloFeliz.Api.Security;


namespace BolsilloFeliz.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsuariosController(
    UsuariosService service,
    JwtTokenService jwtTokenService
) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var resultado = await service.GetList(u => u.IdUsuario == idUsuario);
        return resultado.IsFailure ? Falla(resultado.Error) : Ok(resultado.Value);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        if (id != User.ObtenerIdUsuario()) return NotFound();
        var resultado = await service.Buscar(id);

        if (resultado.IsFailure) return Falla(resultado.Error);
        return resultado.Value is null ? NotFound() : Ok(resultado.Value);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Crear(UsuarioDto dto)
    {
        dto.IdUsuario = 0;
        dto.Estado = true; // siempre es un registro nuevo

        var resultado = await service.Guardar(dto);
        if (resultado.IsFailure) return Falla(resultado.Error);

        var email = dto.Email.Trim().ToLowerInvariant();
        var creado = await service.GetList(u => u.Email == email);

        var usuario = creado.Value?.FirstOrDefault();
        return usuario is null
            ? StatusCode(500, new { mensaje = "No se pudo recuperar el usuario creado." })
            : CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.IdUsuario }, usuario);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, UsuarioDto dto)
    {
        if (id != User.ObtenerIdUsuario()) return NotFound();
        var existente = await service.Buscar(id);
        if (existente.IsFailure) return Falla(existente.Error);
        if (existente.Value is null) return NotFound();

        dto.IdUsuario = id;

        var resultado = await service.Guardar(dto);
        if (resultado.IsFailure) return Falla(resultado.Error);

        return Ok((await service.Buscar(id)).Value);
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> CambiarPassword(int id, CambiarPasswordDto dto)
    {
        if (id != User.ObtenerIdUsuario()) return NotFound();
        var resultado = await service.CambiarPassword(id, dto);
        return resultado.IsFailure ? Falla(resultado.Error) : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id)
    {
        if (id != User.ObtenerIdUsuario()) return NotFound();
        var existente = await service.Buscar(id);
        if (existente.IsFailure) return Falla(existente.Error);
        if (existente.Value is null) return NotFound();

        var resultado = await service.Eliminar(id);
        return resultado.IsFailure ? Falla(resultado.Error) : NoContent();
    }

    private IActionResult Falla(Error error)
    {
        var cuerpo = new { codigo = error.Code, mensaje = error.Description };

        return error.Code switch
        {
            "EMAIL_DUPLICADO" => Conflict(cuerpo),
            "TIENE_DATOS_RELACIONADOS" => Conflict(cuerpo),
            "NO_ENCONTRADO" => NotFound(cuerpo),
            _ => BadRequest(cuerpo)
        };
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> IniciarSesion(LoginDto dto)
    {
        var resultado = await service.IniciarSesion(dto);

        if (resultado.IsFailure)
            return Falla(resultado.Error);

        if (resultado.Value is null)
        {
            return Unauthorized(new
            {
                codigo = "CREDENCIALES_INVALIDAS",
                mensaje = "Email o contraseña incorrectos."
            });
        }

        var usuario = resultado.Value;

        var token = jwtTokenService.GenerarToken(usuario);

        return Ok(new
        {
            Token = token,
            Usuario = usuario
        });
    }
}
