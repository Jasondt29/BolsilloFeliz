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
public class PrestamosController(PrestamosService service, EntidadesService entidadesService, TransaccionesService transaccionesService) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<PrestamoDto>>> Get()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.GetList(x => x.IdUsuario == idUsuario);

        List<PrestamoDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de préstamos.")
            : Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PrestamoDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe préstamo con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PrestamoDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdPrestamo = 0; // siempre es un registro nuevo

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] PrestamoDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe préstamo con id {id}.");

        dto.IdPrestamo = id;

        return await GuardarAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe préstamo con id {id}.");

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

    private async Task<PrestamoDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        PrestamoDto? dto = null;
        result.OnSuccess(d => dto = d);
        return dto is not null && dto.IdUsuario == User.ObtenerIdUsuario() ? dto : null;
    }

    private async Task<IActionResult> GuardarAsync(PrestamoDto dto, Func<IActionResult> alExito)
    {
        var entidadResultado = await entidadesService.Buscar(dto.IdEntidad);
        if (entidadResultado.IsFailure || entidadResultado.Value is null || entidadResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdEntidad no pertenece al usuario.");
        if (dto.IdTransaccionDesembolso is int transaccionDesembolsoResultadoId)
        {
            var transaccionDesembolsoResultado = await transaccionesService.Buscar(transaccionDesembolsoResultadoId);
            if (transaccionDesembolsoResultado.IsFailure || transaccionDesembolsoResultado.Value is null || transaccionDesembolsoResultado.Value.IdUsuario != dto.IdUsuario)
                return BadRequest("El registro relacionado IdTransaccionDesembolso no pertenece al usuario.");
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
