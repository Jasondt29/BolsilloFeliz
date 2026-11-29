using BolsilloFeliz.Api.Security;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BolsilloFeliz.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AportesAhorrosController(AportesAhorrosService service, MetasAhorrosService metasAhorrosService, CuentasService cuentasService) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<AporteAhorroDto>>> Get()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.GetList(x => x.IdUsuario == idUsuario);

        List<AporteAhorroDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de aporte de ahorros.")
            : Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AporteAhorroDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe aporte de ahorro con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AporteAhorroDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdAporteAhorro = 0; // siempre es un registro nuevo

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] AporteAhorroDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe aporte de ahorro con id {id}.");

        dto.IdAporteAhorro = id;

        return await GuardarAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe aporte de ahorro con id {id}.");

        try
        {
            var result = await service.Eliminar(id);

            var eliminado = false;
            result.OnSuccess(() => eliminado = true);

            return eliminado ? NoContent() : Problem("No se pudo eliminar el registro.");
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el registro tiene datos relacionados.");
        }
    }

    private async Task<AporteAhorroDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        AporteAhorroDto? dto = null;
        result.OnSuccess(d => dto = d);
        return dto is not null && dto.IdUsuario == User.ObtenerIdUsuario() ? dto : null;
    }

    private async Task<IActionResult> GuardarAsync(AporteAhorroDto dto, Func<IActionResult> alExito)
    {
        var metaAhorroResultado = await metasAhorrosService.Buscar(dto.IdMetaAhorro);
        if (metaAhorroResultado.IsFailure || metaAhorroResultado.Value is null || metaAhorroResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdMetaAhorro no pertenece al usuario.");
        if (dto.IdCuenta is int cuentaResultadoId)
        {
            var cuentaResultado = await cuentasService.Buscar(cuentaResultadoId);
            if (cuentaResultado.IsFailure || cuentaResultado.Value is null || cuentaResultado.Value.IdUsuario != dto.IdUsuario)
                return BadRequest("El registro relacionado IdCuenta no pertenece al usuario.");
        }

        try
        {
            var result = await service.Guardar(dto);

            var guardado = false;
            result.OnSuccess(() => guardado = true);

            return guardado ? alExito() : Problem("No se pudo guardar el registro.");
        }
        catch (DbUpdateException)
        {
            return BadRequest("No se pudo guardar: revise las llaves foráneas, los valores permitidos o que no haya duplicados.");
        }
    }
}




