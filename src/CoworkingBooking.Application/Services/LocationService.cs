using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;

    public LocationService(ILocationRepository locationRepository)
    {
        _locationRepository = locationRepository;
    }

    public async Task<Result<LocationDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var location = await _locationRepository.GetByIdAsync(id, cancellationToken);
        return location is null
            ? Result.Failure<LocationDto>(Errors.Location.NotFound(id))
            : Result.Success(ToDto(location));
    }

    public async Task<Result<IReadOnlyList<LocationDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var locations = await _locationRepository.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<LocationDto>>(locations.Select(ToDto).ToList());
    }

    public async Task<Result<LocationDto>> CreateAsync(CreateLocationDto dto, CancellationToken cancellationToken = default)
    {
        var location = new Location
        {
            City = dto.City,
            Address = dto.Address,
            Description = dto.Description
        };

        await _locationRepository.AddAsync(location, cancellationToken);
        return Result.Success(ToDto(location));
    }

    public async Task<Result<LocationDto>> UpdateAsync(int id, UpdateLocationDto dto, CancellationToken cancellationToken = default)
    {
        var location = await _locationRepository.GetByIdAsync(id, cancellationToken);
        if (location is null)
        {
            return Result.Failure<LocationDto>(Errors.Location.NotFound(id));
        }

        location.City = dto.City;
        location.Address = dto.Address;
        location.Description = dto.Description;

        await _locationRepository.UpdateAsync(location, cancellationToken);
        return Result.Success(ToDto(location));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var location = await _locationRepository.GetByIdAsync(id, cancellationToken);
        if (location is null)
        {
            return Result.Failure(Errors.Location.NotFound(id));
        }

        await _locationRepository.DeleteAsync(location, cancellationToken);
        return Result.Success();
    }

    private static LocationDto ToDto(Location location) => new(
        location.Id, location.City, location.Address, location.Description);
}
