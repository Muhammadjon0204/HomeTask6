using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;

namespace CoworkingBooking.Application.Interfaces.Services;

public interface IAmenityService
{
    Task<Result<AmenityDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AmenityDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<AmenityDto>> CreateAsync(CreateAmenityDto dto, CancellationToken cancellationToken = default);

    Task<Result<AmenityDto>> UpdateAsync(int id, UpdateAmenityDto dto, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
