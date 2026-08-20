using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeSensorMonitoring.Api.Data;
using RealTimeSensorMonitoring.Api.DTOs;
using RealTimeSensorMonitoring.Api.Entities;
using RealTimeSensorMonitoring.Api.Hubs;

namespace RealTimeSensorMonitoring.Api.Services;

public interface IMeasurementService
{
    Task<MeasurementDto> CreateAsync(CreateMeasurementRequest request, CancellationToken cancellationToken);
}

public sealed class MeasurementService(AppDbContext dbContext, IHubContext<MonitorHub> hubContext) : IMeasurementService
{
    public async Task<MeasurementDto> CreateAsync(CreateMeasurementRequest request, CancellationToken cancellationToken)
    {
        var server = await dbContext.Servers
            .SingleOrDefaultAsync(x => x.ServerCode == request.ServerId, cancellationToken)
            ?? throw new ApiException(StatusCodes.Status404NotFound, $"Server '{request.ServerId}' was not found.");

        var sensor = await dbContext.Sensors
            .SingleOrDefaultAsync(x => x.SensorCode == request.SensorId, cancellationToken)
            ?? throw new ApiException(StatusCodes.Status404NotFound, $"Sensor '{request.SensorId}' was not found.");

        if (sensor.ServerId != server.Id)
            throw new ApiException(StatusCodes.Status400BadRequest, $"Sensor '{request.SensorId}' does not belong to server '{request.ServerId}'.");

        var recordedAt = DateTime.UtcNow;
        dbContext.Measurements.Add(new Measurement { SensorId = sensor.Id, Value = request.Value, RecordedAt = recordedAt });
        await dbContext.SaveChangesAsync(cancellationToken);

        var result = new MeasurementDto(server.ServerCode, sensor.SensorCode, request.Value, recordedAt);
        await hubContext.Clients.All.SendAsync("MeasurementUpdated", result, cancellationToken);
        return result;
    }
}

public sealed class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
