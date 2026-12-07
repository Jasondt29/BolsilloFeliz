using Aplicada1.Core;
using BolsilloFeliz.Api.Security;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BolsilloFeliz.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController(
    DashboardService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(
        [FromQuery] int semanas = 8)
    {
        var idUsuario = User.ObtenerIdUsuario();

        var result = await service.Obtener(
            idUsuario,
            Math.Clamp(semanas, 1, 26));

        if (result.IsFailure)
        {
            return BadRequest(new
            {
                codigo = result.Error.Code,
                mensaje = result.Error.Description
            });
        }

        DashboardDto? dto = null;

        result.OnSuccess(d => dto = d);

        return dto is null
            ? Problem("No se pudo obtener el dashboard.")
            : Ok(dto);
    }
}