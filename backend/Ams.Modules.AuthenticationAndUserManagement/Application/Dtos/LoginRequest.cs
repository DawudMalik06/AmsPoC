namespace Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;

public sealed record LoginRequest(string Email, string Password);