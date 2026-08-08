using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Interfaces.Repositories;

public interface IAmenityRepository : IRepository<Amenity>
{
    Task<IReadOnlyList<Amenity>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
