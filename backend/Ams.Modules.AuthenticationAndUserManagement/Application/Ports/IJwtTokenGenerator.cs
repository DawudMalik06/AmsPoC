using Ams.Modules.AuthenticationAndUserManagement.Domain;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

internal interface IJwtTokenGenerator {
    string Generate(User user);
}