namespace RealTimeSensorMonitoring.Api.Entities;

public class Server
{
    public int Id { get; set; }
    public required string ServerCode { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Sensor> Sensors { get; set; } = [];
}
