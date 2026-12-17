namespace SpaceStation.Api.Models;

public class EventLogEntry
{
    public int Cycle { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = "info"; // info, warning, critical
}
