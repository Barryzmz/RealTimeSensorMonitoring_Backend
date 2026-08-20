using System.ComponentModel.DataAnnotations;
namespace RealTimeSensorMonitoring.Api.DTOs;
public class CreateMeasurementRequest
{
    [Required, StringLength(50)] public string ServerId { get; init; } = string.Empty;
    [Required, StringLength(50)] public string SensorId { get; init; } = string.Empty;
    public decimal Value { get; init; }
}
