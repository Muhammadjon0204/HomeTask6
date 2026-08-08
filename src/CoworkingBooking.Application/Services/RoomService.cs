using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IAmenityRepository _amenityRepository;

    public RoomService(
        IRoomRepository roomRepository,
        ILocationRepository locationRepository,
        IAmenityRepository amenityRepository)
    {
        _roomRepository = roomRepository;
        _locationRepository = locationRepository;
        _amenityRepository = amenityRepository;
    }

    public async Task<Result<RoomDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        return room is null
            ? Result.Failure<RoomDto>(Errors.Room.NotFound(id))
            : Result.Success(ToDto(room));
    }

    public async Task<Result<IReadOnlyList<RoomDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetAllWithDetailsAsync(cancellationToken);
        return Result.Success<IReadOnlyList<RoomDto>>(rooms.Select(ToDto).ToList());
    }

    public async Task<Result<RoomDto>> CreateAsync(CreateRoomDto dto, CancellationToken cancellationToken = default)
    {
        var location = await _locationRepository.GetByIdAsync(dto.LocationId, cancellationToken);
        if (location is null)
        {
            return Result.Failure<RoomDto>(Errors.Location.NotFound(dto.LocationId));
        }

        var amenitiesResult = await ResolveAmenitiesAsync(dto.AmenityIds, cancellationToken);
        if (amenitiesResult.IsFailure)
        {
            return Result.Failure<RoomDto>(amenitiesResult.Error);
        }

        var room = new Room
        {
            LocationId = dto.LocationId,
            Name = dto.Name,
            Type = dto.Type,
            Capacity = dto.Capacity,
            PricePerHour = dto.PricePerHour,
            RoomAmenities = amenitiesResult.Value
                .Select(amenity => new RoomAmenity { AmenityId = amenity.Id })
                .ToList()
        };

        await _roomRepository.AddAsync(room, cancellationToken);

        var created = await _roomRepository.GetByIdWithDetailsAsync(room.Id, cancellationToken);
        return Result.Success(ToDto(created!));
    }

    public async Task<Result<RoomDto>> UpdateAsync(int id, UpdateRoomDto dto, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (room is null)
        {
            return Result.Failure<RoomDto>(Errors.Room.NotFound(id));
        }

        var amenitiesResult = await ResolveAmenitiesAsync(dto.AmenityIds, cancellationToken);
        if (amenitiesResult.IsFailure)
        {
            return Result.Failure<RoomDto>(amenitiesResult.Error);
        }

        room.Name = dto.Name;
        room.Type = dto.Type;
        room.Capacity = dto.Capacity;
        room.PricePerHour = dto.PricePerHour;
        room.RoomAmenities.Clear();
        foreach (var amenity in amenitiesResult.Value)
        {
            room.RoomAmenities.Add(new RoomAmenity { RoomId = room.Id, AmenityId = amenity.Id });
        }

        await _roomRepository.UpdateAsync(room, cancellationToken);

        var updated = await _roomRepository.GetByIdWithDetailsAsync(room.Id, cancellationToken);
        return Result.Success(ToDto(updated!));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken);
        if (room is null)
        {
            return Result.Failure(Errors.Room.NotFound(id));
        }

        await _roomRepository.DeleteAsync(room, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<RoomDto>>> GetAvailableRoomsAsync(
        RoomAvailabilityQuery query, CancellationToken cancellationToken = default)
    {
        var start = query.Date.ToDateTime(query.StartTime);
        var end = query.Date.ToDateTime(query.EndTime);

        if (end <= start)
        {
            return Result.Failure<IReadOnlyList<RoomDto>>(Errors.Booking.InvalidPeriod);
        }

        var rooms = await _roomRepository.GetAvailableRoomsAsync(
            start, end, query.Capacity, query.LocationId, cancellationToken);

        return Result.Success<IReadOnlyList<RoomDto>>(rooms.Select(ToDto).ToList());
    }

    private async Task<Result<IReadOnlyList<Amenity>>> ResolveAmenitiesAsync(
        IReadOnlyList<int> amenityIds, CancellationToken cancellationToken)
    {
        if (amenityIds.Count == 0)
        {
            return Result.Success<IReadOnlyList<Amenity>>(Array.Empty<Amenity>());
        }

        var distinctIds = amenityIds.Distinct().ToList();
        var amenities = await _amenityRepository.GetByIdsAsync(distinctIds, cancellationToken);

        if (amenities.Count != distinctIds.Count)
        {
            var missingId = distinctIds.First(idToCheck => amenities.All(a => a.Id != idToCheck));
            return Result.Failure<IReadOnlyList<Amenity>>(Errors.Room.InvalidAmenity(missingId));
        }

        return Result.Success<IReadOnlyList<Amenity>>(amenities);
    }

    private static RoomDto ToDto(Room room) => new(
        room.Id,
        room.LocationId,
        room.Location?.City ?? string.Empty,
        room.Name,
        room.Type,
        room.Capacity,
        room.PricePerHour,
        room.RoomAmenities
            .Where(ra => ra.Amenity is not null)
            .Select(ra => new AmenityDto(ra.Amenity.Id, ra.Amenity.Name, ra.Amenity.Icon))
            .ToList());
}
