using Ams.Modules.AuthenticationAndUserManagement.Domain;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

internal interface IUserRepository {
    Task<User?> GetByEmailAsync(string email);
}