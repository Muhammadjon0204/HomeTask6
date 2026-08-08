using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Services;

public class AmenityService : IAmenityService
{
    private readonly IAmenityRepository _amenityRepository;

    public AmenityService(IAmenityRepository amenityRepository)
    {
        _amenityRepository = amenityRepository;
    }

    public async Task<Result<AmenityDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var amenity = await _amenityRepository.GetByIdAsync(id, cancellationToken);
        return amenity is null
            ? Result.Failure<AmenityDto>(Errors.Amenity.NotFound(id))
            : Result.Success(ToDto(amenity));
    }

    public async Task<Result<IReadOnlyList<AmenityDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var amenities = await _amenityRepository.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<AmenityDto>>(amenities.Select(ToDto).ToList());
    }

    public async Task<Result<AmenityDto>> CreateAsync(CreateAmenityDto dto, CancellationToken cancellationToken = default)
    {
        var amenity = new Amenity
        {
            Name = dto.Name,
            Icon = dto.Icon
        };

        await _amenityRepository.AddAsync(amenity, cancellationToken);
        return Result.Success(ToDto(amenity));
    }

    public async Task<Result<AmenityDto>> UpdateAsync(int id, UpdateAmenityDto dto, CancellationToken cancellationToken = default)
    {
        var amenity = await _amenityRepository.GetByIdAsync(id, cancellationToken);
        if (amenity is null)
        {
            return Result.Failure<AmenityDto>(Errors.Amenity.NotFound(id));
        }

        amenity.Name = dto.Name;
        amenity.Icon = dto.Icon;

        await _amenityRepository.UpdateAsync(amenity, cancellationToken);
        return Result.Success(ToDto(amenity));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var amenity = await _amenityRepository.GetByIdAsync(id, cancellationToken);
        if (amenity is null)
        {
            return Result.Failure(Errors.Amenity.NotFound(id));
        }

        await _amenityRepository.DeleteAsync(amenity, cancellationToken);
        return Result.Success();
    }

    private static AmenityDto ToDto(Amenity amenity) => new(amenity.Id, amenity.Name, amenity.Icon);
}
