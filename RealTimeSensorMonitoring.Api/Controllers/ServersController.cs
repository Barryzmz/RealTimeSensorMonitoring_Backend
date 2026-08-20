using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealTimeSensorMonitoring.Api.Data;
using RealTimeSensorMonitoring.Api.DTOs;

namespace RealTimeSensorMonitoring.Api.Controllers;

[ApiController]
[Route("api/servers")]
public class ServersController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<ServerDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ServerDto>>> GetServers(CancellationToken cancellationToken) =>
        await dbContext.Servers.AsNoTracking()
            .OrderBy(x => x.ServerCode)
            .Select(x => new ServerDto(x.ServerCode, x.Name))
            .ToListAsync(cancellationToken);

    [HttpGet("{serverId}/sensors")]
    [ProducesResponseType<List<SensorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<SensorDto>>> GetSensors(string serverId, CancellationToken cancellationToken)
    {
        var serverExists = await dbContext.Servers.AnyAsync(x => x.ServerCode == serverId, cancellationToken);
        if (!serverExists) return NotFound(new { message = $"Server '{serverId}' was not found." });

        return await dbContext.Sensors.AsNoTracking()
            .Where(x => x.Server.ServerCode == serverId)
            .OrderBy(x => x.SensorCode)
            .Select(x => new SensorDto(x.SensorCode, x.Name, x.Unit))
            .ToListAsync(cancellationToken);
    }
}
