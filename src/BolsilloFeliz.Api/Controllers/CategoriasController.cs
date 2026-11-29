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
public class CategoriasController(CategoriasService service) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> Get()
    {
        var idUsuario = User.ObtenerIdUsuario();
        var result = await service.GetList(x => x.IdUsuario == idUsuario);

        List<CategoriaDto>? lista = null;
        result.OnSuccess(l => lista = l);

        return lista is null
            ? Problem("No se pudo obtener la lista de categorías.")
            : Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Get(int id)
    {
        var dto = await ObtenerAsync(id);

        return dto is null
            ? NotFound($"No existe categoría con id {id}.")
            : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CategoriaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        dto.IdCategoria = 0; // siempre es un registro nuevo

        return await GuardarAsync(dto,
            () => StatusCode(StatusCodes.Status201Created, new { mensaje = "Registro creado correctamente." }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CategoriaDto dto)
    {
        dto.IdUsuario = User.ObtenerIdUsuario();
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe categoría con id {id}.");

        dto.IdCategoria = id;

        return await GuardarAsync(dto,
            () => Ok(new { mensaje = "Registro actualizado correctamente." }));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await ObtenerAsync(id) is null)
            return NotFound($"No existe categoría con id {id}.");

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

    private async Task<CategoriaDto?> ObtenerAsync(int id)
    {
        var result = await service.Buscar(id);

        CategoriaDto? dto = null;
        result.OnSuccess(d => dto = d);
        return dto is not null && dto.IdUsuario == User.ObtenerIdUsuario() ? dto : null;
    }

    private async Task<IActionResult> GuardarAsync(CategoriaDto dto, Func<IActionResult> alExito)
    {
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
            "CATEGORIA_DUPLICADA" or "TIENE_DATOS_RELACIONADOS" => Conflict(cuerpo),
            _ => BadRequest(cuerpo)
        };
    }
}

