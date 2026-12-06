namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

public interface IPasswordHasher {
    bool Verify(string plain, string hash);
}