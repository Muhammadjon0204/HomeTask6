using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingBooking.API.Controllers;

/// <summary>Управление филиалами коворкинга.</summary>
public class LocationsController : ApiControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    /// <summary>Получить список всех филиалов.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LocationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _locationService.GetAllAsync(cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Получить филиал по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LocationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Создать новый филиал коворкинга.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LocationDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateLocationDto dto, CancellationToken cancellationToken)
    {
        var result = await _locationService.CreateAsync(dto, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : HandleResult(result);
    }

    /// <summary>Обновить данные филиала.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LocationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLocationDto dto, CancellationToken cancellationToken)
    {
        var result = await _locationService.UpdateAsync(id, dto, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Удалить филиал.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _locationService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
