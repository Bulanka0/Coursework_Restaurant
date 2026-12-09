using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Models.Client;
using Restaurant.Application.Services.Abstractions;
using Restaurant.WebHost.Requests.Clients;
using Restaurant.WebHost.Responses.Clients;

namespace Restaurant.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ClientsController(
    IClientApplicationService clientApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ClientResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var clients = await clientApplicationService.GetModelsAsync(cancellationToken);
        return Ok(clients.Select(mapper.Map<ClientResponse>));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ClientResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var client = await clientApplicationService.GetModelByIdAsync(id, cancellationToken);
        if (client is null)
            return NotFound($"Клиент с id {id} не найден.");

        return Ok(mapper.Map<ClientResponse>(client));
    }

    [HttpGet("by-phone/{phone}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ClientResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPhone(string phone, CancellationToken cancellationToken)
    {
        var client = await clientApplicationService.GetModelByPhoneAsync(phone, cancellationToken);
        if (client is null)
            return NotFound($"Клиент с телефоном {phone} не найден.");

        return Ok(mapper.Map<ClientResponse>(client));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ClientResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateClientRequest request, CancellationToken cancellationToken)
    {
        var createdClient = await clientApplicationService.CreateModelAsync(
            mapper.Map<CreateClientModel>(request),
            cancellationToken);

        if (createdClient is null)
            return BadRequest("Клиент с таким телефоном уже существует.");

        var response = mapper.Map<ClientResponse>(createdClient);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateClientRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await clientApplicationService.UpdateModelAsync(
            new ClientModel(id, request.Name, request.Phone),
            cancellationToken);

        return updated ? NoContent() : NotFound($"Клиент с id {id} не найден.");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await clientApplicationService.DeleteModelAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound($"Клиент с id {id} не найден.");
    }
}
