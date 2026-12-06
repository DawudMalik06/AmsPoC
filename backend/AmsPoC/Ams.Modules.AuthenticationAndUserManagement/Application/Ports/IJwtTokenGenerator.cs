using Ams.Modules.AuthenticationAndUserManagement.Domain;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

public interface IJwtTokenGenerator {
    string Generate(User user);
}