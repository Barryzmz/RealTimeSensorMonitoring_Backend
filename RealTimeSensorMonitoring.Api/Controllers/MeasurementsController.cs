using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealTimeSensorMonitoring.Api.Data;
using RealTimeSensorMonitoring.Api.DTOs;
using RealTimeSensorMonitoring.Api.Services;

namespace RealTimeSensorMonitoring.Api.Controllers;

[ApiController]
[Route("api/measurements")]
public class MeasurementsController(AppDbContext dbContext, IMeasurementService measurementService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<MeasurementDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MeasurementDto>>> GetMeasurements(
        [FromQuery] string? serverId, [FromQuery] string? sensorId, [FromQuery] int limit = 30,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 1000) return BadRequest(new { message = "limit must be between 1 and 1000." });

        var query = dbContext.Measurements.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(serverId)) query = query.Where(x => x.Sensor.Server.ServerCode == serverId);
        if (!string.IsNullOrWhiteSpace(sensorId)) query = query.Where(x => x.Sensor.SensorCode == sensorId);

        var latest = await query.OrderByDescending(x => x.RecordedAt).Take(limit)
            .Select(x => new MeasurementDto(x.Sensor.Server.ServerCode, x.Sensor.SensorCode, x.Value, x.RecordedAt))
            .ToListAsync(cancellationToken);
        return latest.OrderBy(x => x.RecordedAt).ToList();
    }

    [HttpPost]
    [ProducesResponseType<MeasurementDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeasurementDto>> CreateMeasurement(CreateMeasurementRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await measurementService.CreateAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (ApiException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }
}
