namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

internal interface IPasswordHasher {
    bool Verify(string plain, string hash);
}