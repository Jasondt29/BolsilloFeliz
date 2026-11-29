
using Aplicada1.Core;
using BolsilloFeliz.Api.Security;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BolsilloFeliz.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CuentasController(CuentasService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CuentaDto>>> Get()
    {
        var idUsuario = User.ObtenerIdUsuario();

        var result = await service.GetList(
            x => x.IdUsuario == idUsuario);

        List<CuentaDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de cuentas.")
            : Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CuentaDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe cuenta con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CuentaDto dto)
    {
        dto.IdCuenta = 0;
        dto.IdUsuario = User.ObtenerIdUsuario();

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created,
                new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CuentaDto dto)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe cuenta con id {id}.");

        dto.IdCuenta = id;
        dto.IdUsuario = User.ObtenerIdUsuario();

        return await GuardarAsync(dto,
            () => Ok(new
            {
                mensaje = "Registro actualizado correctamente."
            }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe cuenta con id {id}.");

        try
        {
            var result = await service.Eliminar(id);

            if (result.IsFailure)
                return Falla(result.Error);

            var eliminado = false;
            result.OnSuccess(() => eliminado = true);

            return eliminado
                ? NoContent()
                : Problem("No se pudo eliminar el registro.");
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "No se puede eliminar: el registro tiene datos relacionados.");
        }
    }

    private async Task<CuentaDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        CuentaDto? dto = null;
        result.OnSuccess(d => dto = d);

        if (dto is null ||
            dto.IdUsuario != User.ObtenerIdUsuario())
        {
            return null;
        }

        return dto;
    }

    private async Task<IActionResult> GuardarAsync(
        CuentaDto dto,
        Func<IActionResult> alExito)
    {
        try
        {
            var result = await service.Guardar(dto);

            if (result.IsFailure)
                return Falla(result.Error);

            var guardado = false;
            result.OnSuccess(() => guardado = true);

            return guardado
                ? alExito()
                : Problem("No se pudo guardar el registro.");
        }
        catch (DbUpdateException)
        {
            return BadRequest(
                "No se pudo guardar: revise las llaves foráneas, los valores permitidos o que no haya duplicados.");
        }
    }

    private IActionResult Falla(Error error)
    {
        var cuerpo = new
        {
            codigo = error.Code,
            mensaje = error.Description
        };

        return error.Code switch
        {
            "TIENE_DATOS_RELACIONADOS" => Conflict(cuerpo),
            _ => BadRequest(cuerpo)
        };
    }
}





