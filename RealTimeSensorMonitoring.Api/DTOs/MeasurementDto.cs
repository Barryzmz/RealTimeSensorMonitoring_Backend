namespace RealTimeSensorMonitoring.Api.DTOs;
public record MeasurementDto(string ServerId, string SensorId, decimal Value, DateTime RecordedAt);
