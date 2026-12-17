namespace SpaceStation.Api.Models;

public class StationModule
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ModuleKind Kind { get; set; }
    public ModuleStatus Status { get; set; } = ModuleStatus.On;

    // Для генератора — выработка энергии за цикл, для остальных — потребление энергии за цикл.
    public double EnergyPerCycle { get; set; }

    // Уровень исправности модуля, 0..100.
    public double Integrity { get; set; } = 100;
    public const double MaxIntegrity = 100;

    // Производительность модуля в процентах (0..100), применяется к объёму производимого ресурса.
    public double Efficiency { get; set; } = 100;

    public string Description { get; set; } = string.Empty;
}
