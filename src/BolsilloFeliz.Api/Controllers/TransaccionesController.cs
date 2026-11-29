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
public class TransaccionesController(TransaccionesService service, CuentasService cuentasService, CategoriasService categoriasService) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<TransaccionDto>>> Get(
        [FromQuery] int? idCuenta = null,
        [FromQuery] int? idCategoria = null)
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.GetList(x =>
            (x.IdUsuario == idUsuario)
            && (idCuenta == null || x.IdCuenta == idCuenta)
            && (idCategoria == null || x.IdCategoria == idCategoria));

        List<TransaccionDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de transacciones.")
            : Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransaccionDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe transacción con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TransaccionDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdTransaccion = 0; // siempre es un registro nuevo

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] TransaccionDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transacción con id {id}.");

        dto.IdTransaccion = id;

        return await GuardarAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe transacción con id {id}.");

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

    private async Task<TransaccionDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        TransaccionDto? dto = null;
        result.OnSuccess(d => dto = d);
        return dto is not null && dto.IdUsuario == User.ObtenerIdUsuario() ? dto : null;
    }

    private async Task<IActionResult> GuardarAsync(TransaccionDto dto, Func<IActionResult> alExito)
    {
        if (dto.IdCuenta is int cuentaResultadoId)
        {
            var cuentaResultado = await cuentasService.Buscar(cuentaResultadoId);
            if (cuentaResultado.IsFailure || cuentaResultado.Value is null || cuentaResultado.Value.IdUsuario != dto.IdUsuario)
                return BadRequest("El registro relacionado IdCuenta no pertenece al usuario.");
        }
        if (dto.IdCategoria is int categoriaResultadoId)
        {
            var categoriaResultado = await categoriasService.Buscar(categoriaResultadoId);
            if (categoriaResultado.IsFailure || categoriaResultado.Value is null || categoriaResultado.Value.IdUsuario != dto.IdUsuario)
                return BadRequest("El registro relacionado IdCategoria no pertenece al usuario.");
        }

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

        return error.Code switch
        {
            "TIENE_DATOS_RELACIONADOS" => Conflict(cuerpo),
            _ => BadRequest(cuerpo)
        };
    }
}


