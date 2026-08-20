using Microsoft.EntityFrameworkCore;
using RealTimeSensorMonitoring.Api.Entities;

namespace RealTimeSensorMonitoring.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Server> Servers => Set<Server>();
    public DbSet<Sensor> Sensors => Set<Sensor>();
    public DbSet<Measurement> Measurements => Set<Measurement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Server>(entity =>
        {
            entity.Property(x => x.ServerCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.ServerCode).IsUnique();
            entity.HasData(new Server { Id = 1, ServerCode = "SERVER-01", Name = "Server 01", CreatedAt = new DateTime(2026, 1, 1) });
        });
        modelBuilder.Entity<Sensor>(entity =>
        {
            entity.Property(x => x.SensorCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            entity.HasIndex(x => new { x.ServerId, x.SensorCode }).IsUnique();
            entity.HasOne(x => x.Server).WithMany(x => x.Sensors).HasForeignKey(x => x.ServerId).OnDelete(DeleteBehavior.Cascade);
            entity.HasData(
                new Sensor { Id = 1, ServerId = 1, SensorCode = "SENSOR-01", Name = "CPU Usage", Unit = "%", CreatedAt = new DateTime(2026, 1, 1) },
                new Sensor { Id = 2, ServerId = 1, SensorCode = "SENSOR-02", Name = "Memory Usage", Unit = "%", CreatedAt = new DateTime(2026, 1, 1) },
                new Sensor { Id = 3, ServerId = 1, SensorCode = "SENSOR-03", Name = "Temperature", Unit = "°C", CreatedAt = new DateTime(2026, 1, 1) });
        });
        modelBuilder.Entity<Measurement>(entity =>
        {
            entity.Property(x => x.Value).HasPrecision(18, 4);
            entity.HasIndex(x => new { x.SensorId, x.RecordedAt });
            entity.HasOne(x => x.Sensor).WithMany(x => x.Measurements).HasForeignKey(x => x.SensorId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
