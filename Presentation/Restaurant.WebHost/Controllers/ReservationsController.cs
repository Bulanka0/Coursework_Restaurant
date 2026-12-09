using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Services.Abstractions;
using Restaurant.WebHost.Requests.Reservations;
using Restaurant.WebHost.Responses.Reservations;

namespace Restaurant.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ReservationsController(
    IReservationApplicationService reservationApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReservationResponse>))]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? clientId,
        CancellationToken cancellationToken)
    {
        var reservations = clientId.HasValue
            ? await reservationApplicationService.GetModelsByClientIdAsync(clientId.Value, cancellationToken)
            : await reservationApplicationService.GetModelsAsync(cancellationToken);

        return Ok(reservations.Select(mapper.Map<ReservationResponse>));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReservationResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var reservation = await reservationApplicationService.GetModelByIdAsync(id, cancellationToken);
        if (reservation is null)
            return NotFound($"Бронь с id {id} не найдена.");

        return Ok(mapper.Map<ReservationResponse>(reservation));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ReservationResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var createdReservation = await reservationApplicationService.CreateModelAsync(
            mapper.Map<CreateReservationModel>(request),
            cancellationToken);

        if (createdReservation is null)
            return BadRequest("Не удалось создать бронь: клиент или столик не найден, либо время уже занято.");

        var response = mapper.Map<ReservationResponse>(createdReservation);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var cancelled = await reservationApplicationService.CancelModelAsync(id, cancellationToken);
        return cancelled ? NoContent() : NotFound($"Бронь с id {id} не найдена.");
    }

    [HttpPost("{id:guid}/transfer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Transfer(
        Guid id,
        TransferReservationRequest request,
        CancellationToken cancellationToken)
    {
        var transferred = await reservationApplicationService.TransferModelAsync(
            new TransferReservationModel(
                id,
                request.NewTableId,
                request.NewStartTime,
                request.NewEndTime,
                request.NewGuestsCount),
            cancellationToken);

        return transferred
            ? NoContent()
            : BadRequest("Не удалось перенести бронь: новый столик не найден или время занято.");
    }

    [HttpPost("expire-no-show")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
    public async Task<IActionResult> ExpireNoShow(CancellationToken cancellationToken)
    {
        var count = await reservationApplicationService.ExpireNoShowModelsAsync(
            DateTime.UtcNow,
            cancellationToken);

        return Ok(count);
    }
}
