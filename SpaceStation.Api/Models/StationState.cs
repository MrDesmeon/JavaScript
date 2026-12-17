namespace SpaceStation.Api.Models;

public class StationState
{
    public string Name { get; set; } = "Аврора-7";
    public int CrewSize { get; set; } = 4;
    public int Cycle { get; set; } = 0;
    public const int TotalCyclesToWin = 10;

    public double Energy { get; set; }
    public double EnergyCapacity { get; set; } = 200;

    public double Oxygen { get; set; }
    public double OxygenCapacity { get; set; } = 150;

    public double Water { get; set; }
    public double WaterCapacity { get; set; } = 150;

    public double Food { get; set; }
    public double FoodCapacity { get; set; } = 150;

    public MissionStatus Status { get; set; } = MissionStatus.Running;
}
