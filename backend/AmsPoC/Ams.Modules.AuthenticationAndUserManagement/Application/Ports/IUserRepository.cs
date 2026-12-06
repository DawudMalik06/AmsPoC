using Ams.Modules.AuthenticationAndUserManagement.Domain;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

public interface IUserRepository {
    Task<User?> GetByEmailAsync(string email);
}