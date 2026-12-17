using Microsoft.AspNetCore.Mvc;
using SpaceStation.Api.Services;

namespace SpaceStation.Api.Controllers;

[ApiController]
[Route("events")]
public class EventsController : ControllerBase
{
    private readonly StationService _service;

    public EventsController(StationService service)
    {
        _service = service;
    }

    // GET /events — полный журнал событий станции.
    [HttpGet]
    public IActionResult GetEvents()
    {
        return Ok(_service.GetEvents());
    }
}
