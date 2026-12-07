namespace Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Security;

public sealed class JwtOptions {
    public const string SectionName = "Jwt";
    //populated at runtime from env
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
}