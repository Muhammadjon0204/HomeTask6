using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Infrastructure.Repositories;

public class AmenityRepository : RepositoryBase<Amenity>, IAmenityRepository
{
    public AmenityRepository(CoworkingBookingDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Amenity>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(a => ids.Contains(a.Id)).ToListAsync(cancellationToken);
    }
}
