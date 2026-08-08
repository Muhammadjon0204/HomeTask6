using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingBooking.API.Controllers;

/// <summary>Управление удобствами (Wi-Fi, проектор, кофе и т.д.), доступными в комнатах.</summary>
public class AmenitiesController : ApiControllerBase
{
    private readonly IAmenityService _amenityService;

    public AmenitiesController(IAmenityService amenityService)
    {
        _amenityService = amenityService;
    }

    /// <summary>Получить список всех удобств.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AmenityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _amenityService.GetAllAsync(cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Получить удобство по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AmenityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _amenityService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Добавить новое удобство.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AmenityDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateAmenityDto dto, CancellationToken cancellationToken)
    {
        var result = await _amenityService.CreateAsync(dto, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : HandleResult(result);
    }

    /// <summary>Обновить удобство.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AmenityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAmenityDto dto, CancellationToken cancellationToken)
    {
        var result = await _amenityService.UpdateAsync(id, dto, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Удалить удобство.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _amenityService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
