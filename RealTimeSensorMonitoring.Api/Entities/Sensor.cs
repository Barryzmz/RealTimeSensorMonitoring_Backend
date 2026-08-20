namespace RealTimeSensorMonitoring.Api.Entities;

public class Sensor
{
    public int Id { get; set; }
    public int ServerId { get; set; }
    public required string SensorCode { get; set; }
    public required string Name { get; set; }
    public required string Unit { get; set; }
    public DateTime CreatedAt { get; set; }
    public Server Server { get; set; } = null!;
    public ICollection<Measurement> Measurements { get; set; } = [];
}
