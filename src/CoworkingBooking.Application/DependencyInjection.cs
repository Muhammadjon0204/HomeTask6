using System.Reflection;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IAmenityService, AmenityService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
