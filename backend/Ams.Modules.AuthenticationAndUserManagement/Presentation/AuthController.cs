using Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;
using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ams.Modules.AuthenticationAndUserManagement.Presentation;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase {
    private readonly ILoginUseCase _useCase;

    public AuthController(ILoginUseCase useCase) {
        _useCase = useCase;
    }

    [AllowAnonymous] //skip jwt
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request) {
        var result = await _useCase.ExecuteAsync(request);
        return Ok(result);
    }
}