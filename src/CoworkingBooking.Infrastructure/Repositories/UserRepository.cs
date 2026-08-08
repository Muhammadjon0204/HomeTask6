using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Infrastructure.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(CoworkingBookingDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
