using Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

public interface ILoginUseCase {
    Task<AuthResultDto> ExecuteAsync(LoginRequest request);
}