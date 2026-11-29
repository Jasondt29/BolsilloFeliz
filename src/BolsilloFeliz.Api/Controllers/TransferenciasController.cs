using BolsilloFeliz.Api.Security;
using Aplicada1.Core;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BolsilloFeliz.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransferenciasController(TransferenciasService service, CuentasService cuentasService, TransaccionesService transaccionesService) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<TransferenciaDto>>> Get()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.GetList(x => x.IdUsuario == idUsuario);

        List<TransferenciaDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de transferencias.")
            : Ok(lista);
    }


    [HttpGet("detalle")]
    public async Task<ActionResult<List<TransferenciaCompletaDto>>> GetDetalle()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.ListarCompletas(idUsuario);

        List<TransferenciaCompletaDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de transferencias.")
            : Ok(lista);
    }

    [HttpPost("detalle")]
    public async Task<IActionResult> PostDetalle([FromBody] TransferenciaCompletaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdTransferencia = 0;
        dto.IdTransaccion = 0;

        return await GuardarCompletaAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("detalle/{id:int}")]
    public async Task<IActionResult> PutDetalle(int id, [FromBody] TransferenciaCompletaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transferencia con id {id}.");

        dto.IdTransferencia = id;

        return await GuardarCompletaAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("detalle/{id:int}")]
    public async Task<IActionResult> DeleteDetalle(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transferencia con id {id}.");

        var result = await service.EliminarCompleta(id);

        if (result.IsFailure)
            return Falla(result.Error);

        return NoContent();
    }

    private async Task<IActionResult> GuardarCompletaAsync(TransferenciaCompletaDto dto, Func<IActionResult> alExito)
    {
        var cuentaOrigenResultado = await cuentasService.Buscar(dto.IdCuentaOrigen);
        if (cuentaOrigenResultado.IsFailure || cuentaOrigenResultado.Value is null || cuentaOrigenResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdCuentaOrigen no pertenece al usuario.");
        var cuentaDestinoResultado = await cuentasService.Buscar(dto.IdCuentaDestino);
        if (cuentaDestinoResultado.IsFailure || cuentaDestinoResultado.Value is null || cuentaDestinoResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdCuentaDestino no pertenece al usuario.");

        try
        {
            var result = await service.GuardarCompleta(dto);

            if (result.IsFailure)
                return Falla(result.Error);

            var guardado = false;
            result.OnSuccess(() => guardado = true);

            return guardado ? alExito() : Problem("No se pudo guardar el registro.");
        }
        catch (DbUpdateException)
        {
            return BadRequest("No se pudo guardar: revise las cuentas seleccionadas.");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransferenciaDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe transferencia con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TransferenciaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdTransferencia = 0; // siempre es un registro nuevo

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] TransferenciaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transferencia con id {id}.");

        dto.IdTransferencia = id;

        return await GuardarAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transferencia con id {id}.");

        try
        {
            var result = await service.Eliminar(id);

            if (result.IsFailure)
                return Falla(result.Error);

            var eliminado = false;
            result.OnSuccess(() => eliminado = true);

            return eliminado ? NoContent() : Problem("No se pudo eliminar el registro.");
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el registro tiene datos relacionados.");
        }
    }

    private async Task<TransferenciaDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        TransferenciaDto? dto = null;
        result.OnSuccess(d => dto = d);
        return dto is not null && dto.IdUsuario == User.ObtenerIdUsuario() ? dto : null;
    }

    private async Task<IActionResult> GuardarAsync(TransferenciaDto dto, Func<IActionResult> alExito)
    {
        var cuentaOrigenResultado = await cuentasService.Buscar(dto.IdCuentaOrigen);
        if (cuentaOrigenResultado.IsFailure || cuentaOrigenResultado.Value is null || cuentaOrigenResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdCuentaOrigen no pertenece al usuario.");
        var cuentaDestinoResultado = await cuentasService.Buscar(dto.IdCuentaDestino);
        if (cuentaDestinoResultado.IsFailure || cuentaDestinoResultado.Value is null || cuentaDestinoResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdCuentaDestino no pertenece al usuario.");
        var transaccionResultado = await transaccionesService.Buscar(dto.IdTransaccion);
        if (transaccionResultado.IsFailure || transaccionResultado.Value is null || transaccionResultado.Value.IdUsuario != dto.IdUsuario)
            return BadRequest("El registro relacionado IdTransaccion no pertenece al usuario.");

        try
        {
            var result = await service.Guardar(dto);

            if (result.IsFailure)
                return Falla(result.Error);

            var guardado = false;
            result.OnSuccess(() => guardado = true);

            return guardado ? alExito() : Problem("No se pudo guardar el registro.");
        }
        catch (DbUpdateException)
        {
            return BadRequest("No se pudo guardar: revise las llaves foráneas, los valores permitidos o que no haya duplicados.");
        }
    }

    private IActionResult Falla(Error error)
    {
        var cuerpo = new { codigo = error.Code, mensaje = error.Description };

        return BadRequest(cuerpo);
    }
}

