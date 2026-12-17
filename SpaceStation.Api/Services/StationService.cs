using SpaceStation.Api.Models;

namespace SpaceStation.Api.Services;

/// <summary>
/// Хранит состояние станции, модули и журнал событий, а также выполняет симуляцию игровых циклов.
/// Регистрируется как singleton, поэтому один экземпляр используется всеми запросами в рамках приложения.
/// </summary>
public class StationService
{
    private readonly object _lock = new();
    private readonly Random _random = new();

    private readonly StationState _station;
    private readonly List<StationModule> _modules;
    private readonly List<EventLogEntry> _events = new();

    // Базовое потребление ресурсов одним членом экипажа за один цикл.
    private const double OxygenPerCrew = 4;
    private const double WaterPerCrew = 4;
    private const double FoodPerCrew = 3;

    // Базовый объём ресурса, производимый модулем при 100% исправности и 100% производительности.
    private const double OxygenBaseOutput = 45;
    private const double WaterBaseOutput = 40;
    private const double FoodBaseOutput = 35;

    // Стоимость восстановления одной единицы исправности модуля в энергии.
    private const double RepairEnergyCostPerPoint = 2;

    public StationService()
    {
        _station = new StationState
        {
            Name = "Аврора-7",
            CrewSize = 4,
            Cycle = 0,
            Energy = 120,
            EnergyCapacity = 200,
            Oxygen = 100,
            OxygenCapacity = 150,
            Water = 100,
            WaterCapacity = 150,
            Food = 100,
            FoodCapacity = 150,
            Status = MissionStatus.Running
        };

        _modules = new List<StationModule>
        {
            new StationModule
            {
                Id = 1,
                Name = "Генератор энергии",
                Kind = ModuleKind.PowerGenerator,
                Status = ModuleStatus.On,
                EnergyPerCycle = 80,
                Integrity = 100,
                Efficiency = 100,
                Description = "Вырабатывает энергию для всей станции."
            },
            new StationModule
            {
                Id = 2,
                Name = "Система производства кислорода",
                Kind = ModuleKind.OxygenSystem,
                Status = ModuleStatus.On,
                EnergyPerCycle = 20,
                Integrity = 100,
                Efficiency = 100,
                Description = "Производит кислород для экипажа станции."
            },
            new StationModule
            {
                Id = 3,
                Name = "Система очистки воды",
                Kind = ModuleKind.WaterPurifier,
                Status = ModuleStatus.On,
                EnergyPerCycle = 15,
                Integrity = 100,
                Efficiency = 100,
                Description = "Очищает и пополняет запас воды."
            },
            new StationModule
            {
                Id = 4,
                Name = "Модуль производства продовольствия",
                Kind = ModuleKind.FoodProducer,
                Status = ModuleStatus.On,
                EnergyPerCycle = 15,
                Integrity = 100,
                Efficiency = 100,
                Description = "Выращивает продовольствие для экипажа."
            },
            new StationModule
            {
                Id = 5,
                Name = "Ремонтный модуль",
                Kind = ModuleKind.RepairModule,
                Status = ModuleStatus.On,
                EnergyPerCycle = 10,
                Integrity = 100,
                Efficiency = 100,
                Description = "Позволяет восстанавливать исправность повреждённых модулей."
            }
        };

        AddEvent(0, "Миссия начата. Станция \"Аврора-7\" готова к работе.", "info");
    }

    public StationState GetStation()
    {
        lock (_lock)
        {
            return Clone(_station);
        }
    }

    public List<StationModule> GetModules()
    {
        lock (_lock)
        {
            return _modules.Select(Clone).ToList();
        }
    }

    public StationModule? GetModule(int id)
    {
        lock (_lock)
        {
            var module = _modules.FirstOrDefault(m => m.Id == id);
            return module is null ? null : Clone(module);
        }
    }

    public List<EventLogEntry> GetEvents()
    {
        lock (_lock)
        {
            return _events.ToList();
        }
    }

    public enum ModuleActionResult
    {
        Success,
        ModuleNotFound,
        MissionNotRunning,
        ModuleDamaged
    }

    public ModuleActionResult Activate(int id, out StationModule? module)
    {
        lock (_lock)
        {
            module = null;
            var target = _modules.FirstOrDefault(m => m.Id == id);
            if (target is null) return ModuleActionResult.ModuleNotFound;
            if (_station.Status != MissionStatus.Running) return ModuleActionResult.MissionNotRunning;
            if (target.Status == ModuleStatus.Damaged) return ModuleActionResult.ModuleDamaged;

            target.Status = ModuleStatus.On;
            AddEvent(_station.Cycle, $"Модуль \"{target.Name}\" включён командиром станции.", "info");
            module = Clone(target);
            return ModuleActionResult.Success;
        }
    }

    public ModuleActionResult Deactivate(int id, out StationModule? module)
    {
        lock (_lock)
        {
            module = null;
            var target = _modules.FirstOrDefault(m => m.Id == id);
            if (target is null) return ModuleActionResult.ModuleNotFound;
            if (_station.Status != MissionStatus.Running) return ModuleActionResult.MissionNotRunning;

            target.Status = ModuleStatus.Off;
            AddEvent(_station.Cycle, $"Модуль \"{target.Name}\" выключен командиром станции.", "info");
            module = Clone(target);
            return ModuleActionResult.Success;
        }
    }

    public enum RepairResult
    {
        Success,
        ModuleNotFound,
        MissionNotRunning,
        InvalidAmount,
        RepairModuleUnavailable,
        NotEnoughEnergy
    }

    public RepairResult Repair(int id, double amount, out StationModule? module, out double energySpent)
    {
        lock (_lock)
        {
            module = null;
            energySpent = 0;

            if (_station.Status != MissionStatus.Running) return RepairResult.MissionNotRunning;

            var target = _modules.FirstOrDefault(m => m.Id == id);
            if (target is null) return RepairResult.ModuleNotFound;

            if (amount <= 0) return RepairResult.InvalidAmount;

            var repairModule = _modules.First(m => m.Kind == ModuleKind.RepairModule);

            // Ремонтный модуль должен сам быть в рабочем состоянии, чтобы чинить другие модули (в том числе себя).
            if (repairModule.Status != ModuleStatus.On || repairModule.Integrity <= 0)
            {
                return RepairResult.RepairModuleUnavailable;
            }

            double actualAmount = Math.Min(amount, StationModule.MaxIntegrity - target.Integrity);
            if (actualAmount <= 0)
            {
                actualAmount = 0;
            }

            double requiredEnergy = actualAmount * RepairEnergyCostPerPoint;
            if (requiredEnergy > _station.Energy)
            {
                return RepairResult.NotEnoughEnergy;
            }

            _station.Energy -= requiredEnergy;
            energySpent = requiredEnergy;

            target.Integrity = Math.Min(StationModule.MaxIntegrity, target.Integrity + actualAmount);
            if (target.Integrity > 0 && target.Status == ModuleStatus.Damaged)
            {
                target.Status = ModuleStatus.Off; // после ремонта модуль нужно включить отдельно.
            }

            AddEvent(
                _station.Cycle,
                $"Модуль \"{target.Name}\" отремонтирован на {actualAmount:0.##} ед. исправности (затрачено {requiredEnergy:0.##} энергии).",
                "info");

            module = Clone(target);
            return RepairResult.Success;
        }
    }

    public enum CycleResult
    {
        Success,
        MissionNotRunning
    }

    public CycleResult RunNextCycle(out StationState? station, out List<EventLogEntry> cycleEvents)
    {
        lock (_lock)
        {
            cycleEvents = new List<EventLogEntry>();
            station = null;

            if (_station.Status != MissionStatus.Running)
            {
                return CycleResult.MissionNotRunning;
            }

            _station.Cycle += 1;
            int cycle = _station.Cycle;
            int before = _events.Count;

            // 1. Генератор вырабатывает энергию (если исправен, включён, запитан собственной работой).
            var generator = _modules.First(m => m.Kind == ModuleKind.PowerGenerator);
            double generatedEnergy = 0;
            if (generator.Status == ModuleStatus.On && generator.Integrity > 0)
            {
                generatedEnergy = generator.EnergyPerCycle
                                  * (generator.Integrity / StationModule.MaxIntegrity)
                                  * (generator.Efficiency / 100.0);
            }

            double energyBudget = _station.Energy + generatedEnergy;

            // 2. Энергия распределяется по приоритету: кислород -> вода -> еда -> ремонтный модуль.
            var priorityOrder = new[]
            {
                ModuleKind.OxygenSystem,
                ModuleKind.WaterPurifier,
                ModuleKind.FoodProducer,
                ModuleKind.RepairModule
            };

            var poweredModules = new HashSet<int>();

            foreach (var kind in priorityOrder)
            {
                var module = _modules.First(m => m.Kind == kind);
                if (module.Status != ModuleStatus.On || module.Integrity <= 0)
                {
                    continue;
                }

                if (energyBudget >= module.EnergyPerCycle)
                {
                    energyBudget -= module.EnergyPerCycle;
                    poweredModules.Add(module.Id);
                }
                else
                {
                    AddEvent(cycle, $"Недостаточно энергии для работы модуля \"{module.Name}\".", "warning");
                }
            }

            _station.Energy = Math.Clamp(energyBudget, 0, _station.EnergyCapacity);

            // 3. Производство ресурсов работающими и запитанными модулями.
            double ProducedAmount(ModuleKind kind, double baseOutput)
            {
                var module = _modules.First(m => m.Kind == kind);
                if (!poweredModules.Contains(module.Id))
                {
                    return 0;
                }

                return baseOutput
                       * (module.Integrity / StationModule.MaxIntegrity)
                       * (module.Efficiency / 100.0);
            }

            double producedOxygen = ProducedAmount(ModuleKind.OxygenSystem, OxygenBaseOutput);
            double producedWater = ProducedAmount(ModuleKind.WaterPurifier, WaterBaseOutput);
            double producedFood = ProducedAmount(ModuleKind.FoodProducer, FoodBaseOutput);

            // 4. Экипаж потребляет ресурсы.
            double consumedOxygen = _station.CrewSize * OxygenPerCrew;
            double consumedWater = _station.CrewSize * WaterPerCrew;
            double consumedFood = _station.CrewSize * FoodPerCrew;

            _station.Oxygen = Math.Clamp(_station.Oxygen + producedOxygen - consumedOxygen, 0, _station.OxygenCapacity);
            _station.Water = Math.Clamp(_station.Water + producedWater - consumedWater, 0, _station.WaterCapacity);
            _station.Food = Math.Clamp(_station.Food + producedFood - consumedFood, 0, _station.FoodCapacity);

            AddEvent(
                cycle,
                $"Цикл {cycle}: энергия {_station.Energy:0.##}, кислород {_station.Oxygen:0.##}, вода {_station.Water:0.##}, еда {_station.Food:0.##}.",
                "info");

            // 5. Сброс временных эффектов производительности (временное снижение действует один цикл).
            foreach (var module in _modules)
            {
                if (module.Efficiency < 100 && module.Status != ModuleStatus.Damaged)
                {
                    module.Efficiency = Math.Min(100, module.Efficiency + 50);
                }
            }

            // 6. Случайные нештатные ситуации.
            TriggerRandomEvents(cycle);

            // 7. Проверка условий завершения миссии.
            if (_station.Oxygen <= 0 || _station.Water <= 0 || _station.Food <= 0)
            {
                _station.Status = MissionStatus.Failed;
                AddEvent(cycle, "Критический дефицит ресурсов. Миссия провалена.", "critical");
            }
            else if (_station.Cycle >= StationState.TotalCyclesToWin)
            {
                _station.Status = MissionStatus.Success;
                AddEvent(cycle, "Экипаж пережил 10 игровых циклов. Миссия успешно завершена.", "info");
            }

            cycleEvents = _events.Skip(before).ToList();
            station = Clone(_station);
            return CycleResult.Success;
        }
    }

    private void TriggerRandomEvents(int cycle)
    {
        // Каждый цикл независимо проверяем три типа нештатных ситуаций с разной вероятностью.

        // Повреждение случайного функционального модуля (не генератора).
        if (_random.NextDouble() < 0.2)
        {
            var candidates = _modules.Where(m => m.Kind != ModuleKind.PowerGenerator && m.Integrity > 0).ToList();
            if (candidates.Count > 0)
            {
                var damaged = candidates[_random.Next(candidates.Count)];
                double damageAmount = 25 + _random.NextDouble() * 25; // 25..50
                damaged.Integrity = Math.Max(0, damaged.Integrity - damageAmount);
                if (damaged.Integrity <= 0)
                {
                    damaged.Status = ModuleStatus.Damaged;
                }

                AddEvent(cycle, $"Авария: модуль \"{damaged.Name}\" повреждён (-{damageAmount:0.#} исправности).", "critical");
            }
        }

        // Утечка кислорода.
        if (_random.NextDouble() < 0.15)
        {
            double leak = 10 + _random.NextDouble() * 10; // 10..20
            _station.Oxygen = Math.Clamp(_station.Oxygen - leak, 0, _station.OxygenCapacity);
            AddEvent(cycle, $"Обнаружена утечка кислорода: потеряно {leak:0.#} ед.", "warning");
        }

        // Потеря части запасов воды (повреждение резервуара).
        if (_random.NextDouble() < 0.15)
        {
            double loss = 10 + _random.NextDouble() * 15; // 10..25
            _station.Water = Math.Clamp(_station.Water - loss, 0, _station.WaterCapacity);
            AddEvent(cycle, $"Повреждён резервуар с водой: потеряно {loss:0.#} ед.", "warning");
        }

        // Временное снижение производительности генератора.
        if (_random.NextDouble() < 0.15)
        {
            var generator = _modules.First(m => m.Kind == ModuleKind.PowerGenerator);
            generator.Efficiency = Math.Max(30, generator.Efficiency - 40);
            AddEvent(cycle, "Скачок напряжения временно снизил производительность генератора энергии.", "warning");
        }
    }

    private void AddEvent(int cycle, string message, string severity)
    {
        _events.Add(new EventLogEntry
        {
            Cycle = cycle,
            Timestamp = DateTime.UtcNow,
            Message = message,
            Severity = severity
        });
    }

    private static StationModule Clone(StationModule module) => new()
    {
        Id = module.Id,
        Name = module.Name,
        Kind = module.Kind,
        Status = module.Status,
        EnergyPerCycle = module.EnergyPerCycle,
        Integrity = module.Integrity,
        Efficiency = module.Efficiency,
        Description = module.Description
    };

    private static StationState Clone(StationState state) => new()
    {
        Name = state.Name,
        CrewSize = state.CrewSize,
        Cycle = state.Cycle,
        Energy = state.Energy,
        EnergyCapacity = state.EnergyCapacity,
        Oxygen = state.Oxygen,
        OxygenCapacity = state.OxygenCapacity,
        Water = state.Water,
        WaterCapacity = state.WaterCapacity,
        Food = state.Food,
        FoodCapacity = state.FoodCapacity,
        Status = state.Status
    };
}
