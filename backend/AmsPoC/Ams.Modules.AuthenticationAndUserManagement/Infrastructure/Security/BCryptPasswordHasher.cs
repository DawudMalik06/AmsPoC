using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

namespace Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Security;

internal sealed class BCryptPasswordHasher : IPasswordHasher {
    public bool Verify(string plain, string hash) {
        return !string.IsNullOrEmpty(plain) && !string.IsNullOrEmpty(hash) && BCrypt.Net.BCrypt.Verify(plain, hash);
    }
}