namespace Ams.Modules.AuthenticationAndUserManagement.Domain;

internal sealed class User {
    public Guid UserId { get; init; }
    public string UniversityId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public string PasswordHash { get; init; } = string.Empty;
}