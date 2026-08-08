using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Infrastructure.Persistence;

namespace CoworkingBooking.Infrastructure.Repositories;

public class LocationRepository : RepositoryBase<Location>, ILocationRepository
{
    public LocationRepository(CoworkingBookingDbContext context) : base(context)
    {
    }
}
