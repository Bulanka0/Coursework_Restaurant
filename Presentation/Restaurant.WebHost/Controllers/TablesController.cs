using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Services.Abstractions;
using Restaurant.WebHost.Responses.Tables;

namespace Restaurant.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TablesController(
    ITableApplicationService tableApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TableResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var tables = await tableApplicationService.GetModelsAsync(cancellationToken);
        return Ok(tables.Select(mapper.Map<TableResponse>));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TableResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var table = await tableApplicationService.GetModelByIdAsync(id, cancellationToken);
        if (table is null)
            return NotFound($"Столик с id {id} не найден.");

        return Ok(mapper.Map<TableResponse>(table));
    }

    [HttpGet("available")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TableResponse>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAvailable(
        [FromQuery] DateTime startTime,
        [FromQuery] DateTime endTime,
        [FromQuery] int guestsCount,
        CancellationToken cancellationToken)
    {
        if (endTime <= startTime || guestsCount <= 0)
            return BadRequest("Проверьте время и количество гостей.");

        var tables = await tableApplicationService.GetAvailableModelsAsync(
            startTime,
            endTime,
            guestsCount,
            cancellationToken);

        return Ok(tables.Select(mapper.Map<TableResponse>));
    }
}
