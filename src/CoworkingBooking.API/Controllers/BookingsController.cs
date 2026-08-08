using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingBooking.API.Controllers;

/// <summary>Бронирование рабочих мест и переговорных комнат.</summary>
public class BookingsController : ApiControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>Получить список всех броней.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _bookingService.GetAllAsync(cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Получить бронь по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _bookingService.GetByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Получить все брони конкретного пользователя.</summary>
    [HttpGet("user/{userId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByUserId(int userId, CancellationToken cancellationToken)
    {
        var result = await _bookingService.GetByUserIdAsync(userId, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Создать бронь. Проверяется, что пользователь и комната существуют, а также что на выбранное
    /// время в комнате нет пересекающейся активной брони (Pending/Confirmed).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto dto, CancellationToken cancellationToken)
    {
        var result = await _bookingService.CreateAsync(dto, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : HandleResult(result);
    }

    /// <summary>Отменить бронь. Доступно только для броней со статусом Pending или Confirmed.</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await _bookingService.CancelAsync(id, cancellationToken);
        return HandleResult(result);
    }
}
