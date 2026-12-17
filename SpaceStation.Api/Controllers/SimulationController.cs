using Microsoft.AspNetCore.Mvc;
using SpaceStation.Api.Services;

namespace SpaceStation.Api.Controllers;

[ApiController]
[Route("simulation")]
public class SimulationController : ControllerBase
{
    private readonly StationService _service;

    public SimulationController(StationService service)
    {
        _service = service;
    }

    // POST /simulation/next — выполнение следующего игрового цикла.
    [HttpPost("next")]
    public IActionResult NextCycle()
    {
        var result = _service.RunNextCycle(out var station, out var events);

        if (result == StationService.CycleResult.MissionNotRunning)
        {
            return Conflict(new
            {
                message = "Миссия уже завершена, новый цикл запустить нельзя.",
                station = _service.GetStation()
            });
        }

        return Ok(new { station, events });
    }
}
