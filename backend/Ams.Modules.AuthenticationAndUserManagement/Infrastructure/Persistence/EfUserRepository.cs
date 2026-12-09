using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Ams.Modules.AuthenticationAndUserManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Persistence;

internal sealed class EfUserRepository : IUserRepository {
    private readonly AuthDbContext _db;

    public EfUserRepository(AuthDbContext db) {
        _db = db;
    }

    public Task<User?> GetByEmailAsync(string email) {
        var normalisedEmail = email.Trim().ToLowerInvariant();

        return _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalisedEmail);
    }
}