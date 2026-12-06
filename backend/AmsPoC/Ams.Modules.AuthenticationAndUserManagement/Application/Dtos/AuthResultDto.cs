namespace Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;

public sealed record AuthResultDto(
    string Token,
    Guid UserId,
    string UniversityId,
    string FullName,
    string RoleName
);