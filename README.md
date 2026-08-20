# Real-time Sensor Monitoring Backend

ASP.NET Core 10 Web API for recording server sensor measurements and broadcasting updates through SignalR.

## Run

1. Update `RealTimeSensorMonitoring.Api/appsettings.json` if your SQL Server connection differs.
2. From the `RealTimeSensorMonitoring.Api` directory, run:

```powershell
dotnet ef database update
dotnet run
```

Swagger UI is available at `/swagger`; the SignalR hub is at `/monitorHub`.

## API

- `GET /api/servers`
- `GET /api/servers/{serverId}/sensors`
- `GET /api/measurements?serverId=SERVER-01&sensorId=SENSOR-01&limit=30`
- `POST /api/measurements`

```json
{
  "serverId": "SERVER-01",
  "sensorId": "SENSOR-01",
  "value": 65.2
}
```

Every accepted POST is persisted and then sent to all connected hub clients as `MeasurementUpdated`.
