using Aplicada1.Core;
using BolsilloFeliz.Application.DTOs;
using BolsilloFeliz.Application.Services;
using BolsilloFeliz.Services.Tests.Infrastructure;
using Xunit;

namespace BolsilloFeliz.Services.Tests.Services;

public sealed class DashboardServiceTests : ServiceTestBase
{
    [Fact]
    public async Task Obtener_SinDatos_DevuelveColeccionesVaciasYSemanasSolicitadas()
    {
        var service = new DashboardService(Factory);

        var result = await service.Obtener(12345, 4);

        Assert.True(result.IsSuccess);

        DashboardDto? dto = null;

        result.OnSuccess(d => dto = d);

        Assert.NotNull(dto);
        Assert.Empty(dto.Saldos);
        Assert.Empty(dto.Proximas);
        Assert.Empty(dto.Ultimas);
        Assert.Equal(4, dto.Semanas.Count);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(8, 8)]
    [InlineData(26, 26)]
    [InlineData(50, 26)]
    public async Task Obtener_Semanas_RespetaLimites(
        int semanasSolicitadas,
        int semanasEsperadas)
    {
        var service = new DashboardService(Factory);

        var result = await service.Obtener(
            12345, semanasSolicitadas);

        Assert.True(result.IsSuccess);

        DashboardDto? dto = null;

        result.OnSuccess(d => dto = d);

        Assert.NotNull(dto);
        Assert.Equal(semanasEsperadas, dto.Semanas.Count);
    }
}