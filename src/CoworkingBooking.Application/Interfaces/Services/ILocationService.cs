using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;

namespace CoworkingBooking.Application.Interfaces.Services;

public interface ILocationService
{
    Task<Result<LocationDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LocationDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<LocationDto>> CreateAsync(CreateLocationDto dto, CancellationToken cancellationToken = default);

    Task<Result<LocationDto>> UpdateAsync(int id, UpdateLocationDto dto, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
