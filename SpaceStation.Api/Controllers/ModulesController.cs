using Microsoft.AspNetCore.Mvc;
using SpaceStation.Api.Services;

namespace SpaceStation.Api.Controllers;

public class RepairRequest
{
    /// <summary>Количество единиц исправности, которое нужно восстановить.</summary>
    public double Amount { get; set; }
}

[ApiController]
[Route("modules")]
public class ModulesController : ControllerBase
{
    private readonly StationService _service;

    public ModulesController(StationService service)
    {
        _service = service;
    }

    // GET /modules — список всех модулей станции.
    [HttpGet]
    public IActionResult GetModules()
    {
        return Ok(_service.GetModules());
    }

    // GET /modules/{id} — информация о конкретном модуле.
    [HttpGet("{id:int}")]
    public IActionResult GetModule(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Идентификатор модуля должен быть положительным числом.", id });
        }

        var module = _service.GetModule(id);
        if (module is null)
        {
            return NotFound(new { message = "Модуль с указанным идентификатором не найден.", id });
        }

        return Ok(module);
    }

    // POST /modules/{id}/activate — включение модуля.
    [HttpPost("{id:int}/activate")]
    public IActionResult Activate(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Идентификатор модуля должен быть положительным числом.", id });
        }

        var result = _service.Activate(id, out var module);
        return result switch
        {
            StationService.ModuleActionResult.Success => Ok(module),
            StationService.ModuleActionResult.ModuleNotFound =>
                NotFound(new { message = "Модуль с указанным идентификатором не найден.", id }),
            StationService.ModuleActionResult.MissionNotRunning =>
                Conflict(new { message = "Миссия завершена, изменение состояния модулей недоступно." }),
            StationService.ModuleActionResult.ModuleDamaged =>
                BadRequest(new { message = "Повреждённый модуль нельзя включить без предварительного ремонта.", id }),
            _ => StatusCode(500)
        };
    }

    // POST /modules/{id}/deactivate — выключение модуля.
    [HttpPost("{id:int}/deactivate")]
    public IActionResult Deactivate(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Идентификатор модуля должен быть положительным числом.", id });
        }

        var result = _service.Deactivate(id, out var module);
        return result switch
        {
            StationService.ModuleActionResult.Success => Ok(module),
            StationService.ModuleActionResult.ModuleNotFound =>
                NotFound(new { message = "Модуль с указанным идентификатором не найден.", id }),
            StationService.ModuleActionResult.MissionNotRunning =>
                Conflict(new { message = "Миссия завершена, изменение состояния модулей недоступно." }),
            _ => StatusCode(500)
        };
    }

    // POST /modules/{id}/repair — ремонт модуля на указанное количество единиц исправности.
    [HttpPost("{id:int}/repair")]
    public IActionResult Repair(int id, [FromBody] RepairRequest? request)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Идентификатор модуля должен быть положительным числом.", id });
        }

        if (request is null)
        {
            return BadRequest(new { message = "Необходимо передать тело запроса с полем amount." });
        }

        var result = _service.Repair(id, request.Amount, out var module, out var energySpent);
        return result switch
        {
            StationService.RepairResult.Success => Ok(new { module, energySpent }),
            StationService.RepairResult.ModuleNotFound =>
                NotFound(new { message = "Модуль с указанным идентификатором не найден.", id }),
            StationService.RepairResult.MissionNotRunning =>
                Conflict(new { message = "Миссия завершена, ремонт модулей недоступен." }),
            StationService.RepairResult.InvalidAmount =>
                BadRequest(new { message = "Количество восстанавливаемой исправности должно быть положительным числом.", request.Amount }),
            StationService.RepairResult.RepairModuleUnavailable =>
                BadRequest(new { message = "Ремонтный модуль выключен или повреждён, ремонт невозможен." }),
            StationService.RepairResult.NotEnoughEnergy =>
                BadRequest(new { message = "Недостаточно энергии для выполнения ремонта." }),
            _ => StatusCode(500)
        };
    }
}
