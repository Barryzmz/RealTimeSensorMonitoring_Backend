namespace RealTimeSensorMonitoring.Api.Entities;

public class Measurement
{
    public long Id { get; set; }
    public int SensorId { get; set; }
    public decimal Value { get; set; }
    public DateTime RecordedAt { get; set; }
    public Sensor Sensor { get; set; } = null!;
}
