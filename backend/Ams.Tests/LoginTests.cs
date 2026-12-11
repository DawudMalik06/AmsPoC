using Ams.Modules.AuthenticationAndUserManagement.Application.Dtos;
using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Ams.Modules.AuthenticationAndUserManagement.Application.UseCases;
using Ams.Modules.AuthenticationAndUserManagement.Domain;

namespace Ams.Tests;

public sealed class LoginTests {
    private static User MakeTutor() => new() {
        UserId = Guid.Parse("11111111-1111-1111-1111-111111111101"),
        UniversityId = "T001",
        Email = "j.stones@uni.ac.uk",
        FullName = "Dr J. Stones",
        RoleName = "Tutor",
        PasswordHash = "hashed-password"
    };

    //Login (Happy Path), BR08
    //verifies valid credentials check the bcrypt hash, generate a JWT and return AuthResultDto
    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndUserDetails() {
        var user = MakeTutor();
        var repo = new FakeUserRepository(user);
        var hasher = new FakePasswordHasher(isValid: true);
        var jwt = new FakeJwtTokenGenerator("signed-jwt-token");

        var useCase = new LoginUseCase(repo, hasher, jwt);
        var result = await useCase.ExecuteAsync(new LoginRequest("j.stones@uni.ac.uk", "Password123!"));

        Assert.True(hasher.VerifyCalled);
        Assert.True(jwt.GenerateCalled);
        Assert.Equal("signed-jwt-token", result.Token);
        Assert.Equal(user.UserId, result.UserId);
        Assert.Equal(user.UniversityId, result.UniversityId);
        Assert.Equal(user.FullName, result.FullName);
        Assert.Equal(user.RoleName, result.RoleName);
    }

    //Login (Failed Path)
    //verifies an unknown email throws UnauthorizedAccessException (401) without calling password verification
    [Fact]
    public async Task Login_UnknownEmail_ThrowsUnauthorizedWithoutVerifyingPassword() {
        var repo = new FakeUserRepository(user: null);
        var hasher = new FakePasswordHasher(isValid: true);
        var jwt = new FakeJwtTokenGenerator("signed-jwt-token");

        var useCase = new LoginUseCase(repo, hasher, jwt);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => useCase.ExecuteAsync(new LoginRequest("nobody@uni.ac.uk", "Password123!")));

        Assert.False(hasher.VerifyCalled);
        Assert.False(jwt.GenerateCalled);
    }

    //Login (Failed Path)
    //verifies an invalid password throws the same generic UnauthorizedAccessException (401) and issues no JWT
    [Fact]
    public async Task Login_InvalidPassword_ThrowsUnauthorizedWithoutGeneratingToken() {
        var user = MakeTutor();
        var repo = new FakeUserRepository(user);
        var hasher = new FakePasswordHasher(isValid: false);
        var jwt = new FakeJwtTokenGenerator("signed-jwt-token");

        var useCase = new LoginUseCase(repo, hasher, jwt);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => useCase.ExecuteAsync(new LoginRequest("j.stones@uni.ac.uk", "WrongPassword!")));

        Assert.True(hasher.VerifyCalled);
        Assert.False(jwt.GenerateCalled);
    }

    //directly in memory implementations
    private sealed class FakeUserRepository : IUserRepository {
        private readonly User? _user;
        public FakeUserRepository(User? user) => _user = user;
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(_user);
    }

    private sealed class FakePasswordHasher : IPasswordHasher {
        private readonly bool _isValid;
        public bool VerifyCalled { get; private set; }
        public FakePasswordHasher(bool isValid) => _isValid = isValid;
        public bool Verify(string plain, string hash) {
            VerifyCalled = true;
            return _isValid;
        }
    }

    private sealed class FakeJwtTokenGenerator : IJwtTokenGenerator {
        private readonly string _token;
        public bool GenerateCalled { get; private set; }
        public FakeJwtTokenGenerator(string token) => _token = token;
        public string Generate(User user) {
            GenerateCalled = true;
            return _token;
        }
    }
}