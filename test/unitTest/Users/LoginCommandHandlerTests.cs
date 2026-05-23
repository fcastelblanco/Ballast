using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using NSubstitute;

namespace unitTest.Users;

public class LoginTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtService _jwt = Substitute.For<IJwtService>();
    private readonly UserService _sut;

    private readonly User _user = new()
    {
        Email = "test@test.com",
        PasswordHash = "hash",
        FirstName = "Test",
        LastName = "User"
    };

    public LoginTests()
        => _sut = new UserService(_repository, _hasher, _jwt);

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var expiry = DateTimeOffset.UtcNow.AddHours(1);
        _repository.GetByEmailAsync("test@test.com", Arg.Any<CancellationToken>()).Returns(_user);
        _hasher.Verify("pass", "hash").Returns(true);
        _jwt.GenerateToken(_user).Returns(("jwt", expiry));

        var result = await _sut.LoginAsync("test@test.com", "pass");

        Assert.Equal("jwt", result.Token);
        Assert.Equal(expiry, result.ExpiresAt);
        Assert.Equal("test@test.com", result.User.Email);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsInvalidCredentials()
    {
        _repository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((User?)null);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _sut.LoginAsync("no@one.com", "pw"));
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsInvalidCredentials()
    {
        _repository.GetByEmailAsync("test@test.com", Arg.Any<CancellationToken>()).Returns(_user);
        _hasher.Verify("wrong", "hash").Returns(false);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _sut.LoginAsync("test@test.com", "wrong"));
    }
}
