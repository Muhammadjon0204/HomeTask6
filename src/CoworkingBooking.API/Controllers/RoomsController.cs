using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingBooking.API.Controllers;

/// <summary>Управление комнатами коворкинга и поиск свободных комнат.</summary>
public class RoomsController : ApiControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    /// <summary>Получить список всех комнат.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RoomDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _roomService.GetAllAsync(cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Найти свободные комнаты на указанные дату и временной интервал.
    /// Комната считается свободной, если на неё нет пересекающихся броней со статусом Pending или Confirmed.
    /// </summary>
    /// <param name="query">
    /// Параметры поиска: date (например 2026-07-20), startTime и endTime (например 09:00 и 11:00),
    /// а также опциональные capacity и locationId.
    /// </param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    [HttpGet("available")]
    [ProducesResponseType(typeof(IReadOnlyList<RoomDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAvailable(
        [FromQuery] RoomAvailabilityQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _roomService.GetAvailableRoomsAsync(query, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Получить комнату по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RoomDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _roomService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Добавить новую комнату.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RoomDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateRoomDto dto, CancellationToken cancellationToken)
    {
        var result = await _roomService.CreateAsync(dto, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : HandleResult(result);
    }

    /// <summary>Обновить комнату.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(RoomDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto dto, CancellationToken cancellationToken)
    {
        var result = await _roomService.UpdateAsync(id, dto, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Удалить комнату.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _roomService.DeleteAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
