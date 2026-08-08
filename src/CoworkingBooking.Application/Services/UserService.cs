using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        return user is null
            ? Result.Failure<UserDto>(Errors.User.NotFound(id))
            : Result.Success(ToDto(user));
    }

    public async Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return Result.Success<IReadOnlyList<UserDto>>(users.Select(ToDto).ToList());
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<UserDto>(Errors.User.EmailAlreadyExists(dto.Email));
        }

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            RegisteredAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);
        return Result.Success(ToDto(user));
    }

    public async Task<Result<UserDto>> UpdateAsync(int id, UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure<UserDto>(Errors.User.NotFound(id));
        }

        var existing = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing is not null && existing.Id != id)
        {
            return Result.Failure<UserDto>(Errors.User.EmailAlreadyExists(dto.Email));
        }

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        user.PhoneNumber = dto.PhoneNumber;

        await _userRepository.UpdateAsync(user, cancellationToken);
        return Result.Success(ToDto(user));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Errors.User.NotFound(id));
        }

        await _userRepository.DeleteAsync(user, cancellationToken);
        return Result.Success();
    }

    private static UserDto ToDto(User user) => new(
        user.Id, user.FullName, user.Email, user.PhoneNumber, user.RegisteredAt);
}
