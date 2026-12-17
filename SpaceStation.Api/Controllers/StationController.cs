using Microsoft.AspNetCore.Mvc;
using SpaceStation.Api.Services;

namespace SpaceStation.Api.Controllers;

[ApiController]
[Route("station")]
public class StationController : ControllerBase
{
    private readonly StationService _service;

    public StationController(StationService service)
    {
        _service = service;
    }

    // GET /station — текущее состояние станции.
    [HttpGet]
    public IActionResult GetStation()
    {
        return Ok(_service.GetStation());
    }
}
