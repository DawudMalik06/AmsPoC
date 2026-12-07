using Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;
using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;

namespace Ams.Modules.AuthenticationAndUserManagement.Application.UseCases;

internal sealed class LoginUseCase : ILoginUseCase {
    private readonly IUserRepository _repo;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;

    public LoginUseCase(IUserRepository repo, IPasswordHasher hasher, IJwtTokenGenerator jwt) {
        _repo = repo;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResultDto> ExecuteAsync(LoginRequest request) {
        if (request is null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password)) {
            throw new UnauthorizedAccessException("Invalid credentials. Please try again.");
        }

        var normalisedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _repo.GetByEmailAsync(normalisedEmail);

        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash)) {
            throw new UnauthorizedAccessException("Invalid credentials. Please try again.");
        }

        var token = _jwt.Generate(user);

        return new AuthResultDto(
            token,
            user.UserId,
            user.UniversityId,
            user.FullName,
            user.RoleName);
    }
}